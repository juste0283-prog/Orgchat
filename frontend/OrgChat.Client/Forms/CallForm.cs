using System.Text;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using OrgChat.Client.Models;
using OrgChat.Client.Services;
using OrgChat.Client.UI;

namespace OrgChat.Client.Forms;

/// <summary>
/// Fenêtre d'appel audio 1:1. Le média est négocié en WebRTC pair à pair dans
/// un WebView2 embarqué ; le serveur ne relaie que la signalisation (SDP/ICE)
/// et n'a jamais accès aux flux.
/// </summary>
public sealed class CallForm : Form
{
    private const string VirtualHost = "orgchat.call";
    private const string BrowserArguments =
        "--use-fake-ui-for-media-stream " +
        "--disable-features=WebRtcHideLocalIpsWithMdns " +
        "--autoplay-policy=no-user-gesture-required";

    private readonly RealtimeChatService _realtime;
    private readonly CallDto _call;
    private readonly bool _isCaller;
    private readonly string _peerName;
    private readonly Queue<object> _pending = new();

    private WebView2? _web;
    private bool _pageReady;
    private bool _localReady;
    private bool _offerRequested;
    private bool _offerSent;
    private bool _closed;
    private System.Windows.Forms.Timer? _closeTimer;
    private System.Windows.Forms.Timer? _ringTimer;

    public CallForm(RealtimeChatService realtime, CallDto call, bool isCaller, string peerName)
    {
        _realtime = realtime;
        _call = call;
        _isCaller = isCaller;
        _peerName = peerName;

        Text = $"Appel audio — {peerName}";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(460, 620);
        MinimumSize = new Size(380, 520);
        BackColor = Palette.Background;
        KeyPreview = true;
        ShowInTaskbar = true;

        _web = new WebView2 { Dock = DockStyle.Fill };
        Controls.Add(_web);

        _realtime.CallAccepted += OnCallAccepted;
        _realtime.CallRejected += OnCallRejected;
        _realtime.CallEnded += OnCallEnded;
        _realtime.CallSignalReceived += OnCallSignal;

        KeyDown += OnKeyDown;

        // L'appelant abandonne automatiquement si personne ne répond (60 s).
        if (_isCaller)
        {
            _ringTimer = new System.Windows.Forms.Timer { Interval = 60_000 };
            _ringTimer.Tick += (_, _) =>
            {
                _ringTimer?.Stop();
                _ = EndAndCloseAsync();
            };
            _ringTimer.Start();
        }
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);

        try
        {
            await InitializeWebViewAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                "Impossible de démarrer l'appel audio (WebView2 indisponible) :" +
                Environment.NewLine + ex.Message,
                "Appel audio",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            Close();
        }
    }

    private async Task InitializeWebViewAsync()
    {
        if (_web is null)
            return;

        var dataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OrgChat",
            "WebView2");
        Directory.CreateDirectory(dataFolder);

        var pageFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OrgChat",
            "Call");
        Directory.CreateDirectory(pageFolder);

        var pagePath = Path.Combine(pageFolder, "call.html");
        await File.WriteAllTextAsync(pagePath, CallPage.Html, new UTF8Encoding(false));

        var environment = await CoreWebView2Environment.CreateAsync(
            browserExecutableFolder: null,
            userDataFolder: dataFolder,
            options: new CoreWebView2EnvironmentOptions(BrowserArguments));

        await _web.EnsureCoreWebView2Async(environment);

        var core = _web.CoreWebView2;
        core.Settings.AreDefaultContextMenusEnabled = false;
        core.Settings.AreDevToolsEnabled = false;
        core.Settings.IsStatusBarEnabled = false;

        core.SetVirtualHostNameToFolderMapping(
            VirtualHost,
            pageFolder,
            CoreWebView2HostResourceAccessKind.Allow);

        // Verrouille la navigation sur la page locale : aucune ressource distante
        // ne peut être chargée pendant un appel.
        core.NavigationStarting += (_, args) =>
        {
            if (!args.Uri.StartsWith($"https://{VirtualHost}/", StringComparison.OrdinalIgnoreCase))
                args.Cancel = true;
        };
        core.NewWindowRequested += (_, args) => args.Handled = true;

        core.WebMessageReceived += OnWebMessage;
        core.Navigate($"https://{VirtualHost}/call.html");
    }

    private void OnWebMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(e.WebMessageAsJson);
        }
        catch (JsonException)
        {
            return;
        }

        using (document)
        {
            var root = document.RootElement;
            if (!root.TryGetProperty("type", out var typeElement))
                return;

            switch (typeElement.GetString())
            {
                case "ready":
                    _pageReady = true;
                    SendToPage(new
                    {
                        type = "init",
                        role = _isCaller ? "caller" : "callee",
                        peer = _peerName
                    });
                    FlushPending();
                    MaybeStartOffer();
                    break;

                case "local-ready":
                    _localReady = true;
                    MaybeStartOffer();
                    break;

                case "media-error":
                    var reason = root.TryGetProperty("message", out var message)
                        ? message.GetString()
                        : "inconnue";
                    MessageBox.Show(
                        this,
                        "Le micro n'est pas accessible :" + Environment.NewLine + reason,
                        "Appel audio",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    break;

                case "signal":
                    if (root.TryGetProperty("kind", out var kind) &&
                        root.TryGetProperty("data", out var data))
                    {
                        _ = SafeSendSignalAsync(kind.GetString() ?? "offer", data.GetString() ?? string.Empty);
                    }
                    break;

                case "ice":
                    if (root.TryGetProperty("data", out var candidate))
                        _ = SafeSendSignalAsync("ice", candidate.GetString() ?? string.Empty);
                    break;

                case "hangup":
                    _ = EndAndCloseAsync();
                    break;
            }
        }
    }

    private async Task SafeSendSignalAsync(string type, string payload)
    {
        try
        {
            await _realtime.SendCallSignalAsync(_call.Id, type, payload);
        }
        catch
        {
            // La connexion temps réel a pu se rompre : la fin d'appel suivra.
        }
    }

    private void MaybeStartOffer()
    {
        if (!_isCaller || _offerSent || !_pageReady || !_localReady || !_offerRequested)
            return;

        _offerSent = true;
        SendToPage(new { type = "start-offer" });
    }

    private void OnCallAccepted(CallDto call)
    {
        if (call.Id != _call.Id)
            return;

        RunOnUi(() =>
        {
            _ringTimer?.Stop();
            _offerRequested = true;
            MaybeStartOffer();
        });
    }

    private void OnCallRejected(CallDto call)
    {
        if (call.Id != _call.Id)
            return;

        RunOnUi(() =>
        {
            SendToPage(new { type = "remote-ended" });
            ScheduleClose();
        });
    }

    private void OnCallEnded(CallDto call)
    {
        if (call.Id != _call.Id)
            return;

        RunOnUi(() =>
        {
            SendToPage(new { type = "remote-ended" });
            ScheduleClose();
        });
    }

    private void OnCallSignal(CallSignalDto signal)
    {
        if (signal.CallId != _call.Id)
            return;

        RunOnUi(() =>
        {
            if (string.Equals(signal.Type, "ice", StringComparison.OrdinalIgnoreCase))
            {
                SendToPage(new { type = "ice-add", data = signal.Payload });
            }
            else
            {
                SendToPage(new { type = "signal", kind = signal.Type, data = signal.Payload });
            }
        });
    }

    private void SendToPage(object payload)
    {
        if (!_pageReady || _web?.CoreWebView2 is null)
        {
            _pending.Enqueue(payload);
            return;
        }

        _web.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(payload));
    }

    private void FlushPending()
    {
        while (_pending.Count > 0)
            SendToPage(_pending.Dequeue());
    }

    private void ScheduleClose()
    {
        if (_closeTimer is not null)
            return;

        _closeTimer = new System.Windows.Forms.Timer { Interval = 1500 };
        _closeTimer.Tick += (_, _) =>
        {
            _closeTimer?.Stop();
            Close();
        };
        _closeTimer.Start();
    }

    private async Task EndAndCloseAsync()
    {
        if (_closed)
            return;

        _closed = true;
        await _realtime.EndCallAsync(_call.Id);
        Close();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Escape)
            return;

        e.Handled = true;
        _ = EndAndCloseAsync();
    }

    private void RunOnUi(Action action)
    {
        if (IsDisposed)
            return;

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(action);
            }
            catch (InvalidOperationException)
            {
                // La fenêtre s'est fermée entre-temps.
            }
            return;
        }

        action();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _realtime.CallAccepted -= OnCallAccepted;
        _realtime.CallRejected -= OnCallRejected;
        _realtime.CallEnded -= OnCallEnded;
        _realtime.CallSignalReceived -= OnCallSignal;

        _closeTimer?.Stop();
        _closeTimer?.Dispose();
        _closeTimer = null;

        _ringTimer?.Stop();
        _ringTimer?.Dispose();
        _ringTimer = null;

        if (!_closed)
        {
            _closed = true;
            _ = _realtime.EndCallAsync(_call.Id);
        }

        if (_web is not null)
        {
            try
            {
                _web.CoreWebView2?.WebMessageReceived -= OnWebMessage;
                _web.Dispose();
            }
            catch
            {
                // Déjà libéré.
            }
            _web = null;
        }

        base.OnFormClosed(e);
    }
}
