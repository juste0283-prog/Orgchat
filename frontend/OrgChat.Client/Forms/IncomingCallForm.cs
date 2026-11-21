using System.Media;
using OrgChat.Client.UI;

namespace OrgChat.Client.Forms;

/// <summary>Boîte de dialogue d'appel entrant : accepter ou refuser.</summary>
public sealed class IncomingCallForm : Form
{
    public IncomingCallForm(string callerName, int callId)
    {
        CallId = callId;

        Text = "Appel audio entrant";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(420, 220);
        BackColor = Palette.Background;
        ShowInTaskbar = false;
        TopMost = true;
        KeyPreview = true;

        var title = Ui.Label("Appel audio entrant", new Font("Segoe UI", 12f, FontStyle.Bold),
            Palette.Text, autoSize: false);
        title.Location = new Point(24, 20);
        title.Size = new Size(372, 26);
        Controls.Add(title);

        var avatar = new AvatarControl
        {
            Location = new Point(24, 62),
            Size = new Size(56, 56),
            DisplayName = callerName,
            Seed = callId.ToString(),
            ShowStatus = false,
            BackColor = Palette.Background
        };
        Controls.Add(avatar);

        var name = Ui.Label(callerName, new Font("Segoe UI", 11f, FontStyle.Bold),
            Palette.Text, autoSize: false);
        name.Location = new Point(94, 64);
        name.Size = new Size(300, 24);
        Controls.Add(name);

        var hint = Ui.Muted("vous appelle.", Palette.Body);
        hint.Location = new Point(94, 88);
        hint.Size = new Size(300, 22);
        Controls.Add(hint);

        var reject = Ui.Danger("Refuser", 130, 42);
        reject.Location = new Point(150, 158);
        reject.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        Controls.Add(reject);

        var accept = Ui.Primary("Accepter", 130, 42);
        accept.Location = new Point(24, 158);
        accept.Click += (_, _) =>
        {
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.Add(accept);

        AcceptButton = accept;
        CancelButton = reject;

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        };

        Shown += (_, _) => SystemSounds.Asterisk.Play();
    }

    public int CallId { get; }
}
