namespace OrgChat.Client.Forms;

/// <summary>
/// Page HTML/JavaScript embarquée dans le contrôle WebView2 : capture du micro
/// local, négociation WebRTC et lecture du flux audio distant. Aucune ressource
/// externe n'est chargée (fonctionne hors Internet, sur LAN/VPN). L'appel est
/// audio uniquement : la caméra n'est jamais sollicitée.
/// </summary>
internal static class CallPage
{
    public const string Html = """
<!doctype html>
<html lang="fr">
<head>
<meta charset="utf-8" />
<meta name="viewport" content="width=device-width, initial-scale=1" />
<title>Appel audio</title>
<style>
  :root{
    --bg:#0b1220; --surface:#111c2e; --border:#22324a;
    --text:#e8eef8; --muted:#93a4bd; --accent:#3b82f6; --danger:#ef4444;
    --success:#22c55e;
  }
  *{box-sizing:border-box}
  html,body{height:100%;margin:0;background:var(--bg);color:var(--text);
    font-family:"Segoe UI",system-ui,sans-serif;overflow:hidden}
  #stage{position:relative;height:100%;width:100%;
    display:flex;align-items:center;justify-content:center;
    background:radial-gradient(circle at 50% 35%, #12203a 0%, var(--bg) 65%)}
  #center{display:flex;flex-direction:column;align-items:center;gap:10px;text-align:center;padding:24px}
  #avatar{width:132px;height:132px;border-radius:50%;background:var(--surface);
    border:1px solid var(--border);display:flex;align-items:center;justify-content:center;
    font-size:46px;font-weight:600;color:var(--accent);box-shadow:0 18px 50px rgba(0,0,0,.45)}
  #avatar.pulse{animation:pulse 1.8s ease-out infinite}
  @keyframes pulse{
    0%{box-shadow:0 0 0 0 rgba(59,130,246,.45), 0 18px 50px rgba(0,0,0,.45)}
    70%{box-shadow:0 0 0 26px rgba(59,130,246,0), 0 18px 50px rgba(0,0,0,.45)}
    100%{box-shadow:0 0 0 0 rgba(59,130,246,0), 0 18px 50px rgba(0,0,0,.45)}
  }
  #peer{font-size:20px;font-weight:600;margin-top:8px}
  #status{font-size:13px;color:var(--muted);min-height:18px}
  #timer{font-size:15px;font-variant-numeric:tabular-nums;color:var(--text);opacity:.9}
  #timer.hidden{display:none}
  #bar{position:absolute;left:50%;bottom:26px;transform:translateX(-50%);
    display:flex;gap:16px;padding:10px 18px;border-radius:999px;
    background:rgba(17,28,46,.92);border:1px solid var(--border);
    box-shadow:0 10px 30px rgba(0,0,0,.5)}
  button{width:54px;height:54px;border-radius:50%;border:1px solid var(--border);
    background:var(--surface);color:var(--text);font-size:21px;cursor:pointer;
    display:flex;align-items:center;justify-content:center;transition:background .15s,border-color .15s}
  button:hover{background:#1a2a42}
  button.off{background:#2a1a1a;border-color:#5a2a2a;color:#ffb4b4}
  button.end{background:var(--danger);border-color:var(--danger);color:#fff}
  button.end:hover{filter:brightness(1.08)}
  button:focus{outline:2px solid var(--accent);outline-offset:2px}
  .tag{position:absolute;left:18px;top:16px;font-size:12px;color:var(--muted);
    background:rgba(6,11,20,.6);padding:6px 10px;border-radius:8px}
</style>
</head>
<body>
<div id="stage">
  <audio id="remote" autoplay></audio>

  <div id="center">
    <div id="avatar">?</div>
    <div id="peer">Appel audio</div>
    <div id="status">Connexion…</div>
    <div id="timer" class="hidden">00:00</div>
  </div>

  <div class="tag">OrgChat · appel audio chiffré (DTLS-SRTP)</div>

  <div id="bar">
    <button id="mic" title="Couper le micro" aria-label="Couper le micro">🎤</button>
    <button id="end" class="end" title="Raccrocher" aria-label="Raccrocher">📵</button>
  </div>
</div>
<script>
(function () {
  const post = (m) => window.chrome.webview.postMessage(m);

  const remoteAudio = document.getElementById('remote');
  const avatarEl = document.getElementById('avatar');
  const peerEl = document.getElementById('peer');
  const statusEl = document.getElementById('status');
  const timerEl = document.getElementById('timer');
  const micBtn = document.getElementById('mic');

  let pc = null;
  let localStream = null;
  let pendingIce = [];
  let remoteStream = null;
  let timerId = null;
  let elapsed = 0;

  function setStatus(text) { statusEl.textContent = text || ''; }

  function formatTime(total) {
    const minutes = Math.floor(total / 60).toString().padStart(2, '0');
    const seconds = (total % 60).toString().padStart(2, '0');
    return minutes + ':' + seconds;
  }

  function startTimer() {
    if (timerId) return;
    timerEl.classList.remove('hidden');
    timerEl.textContent = '00:00';
    elapsed = 0;
    timerId = setInterval(() => {
      elapsed += 1;
      timerEl.textContent = formatTime(elapsed);
    }, 1000);
  }

  function stopTimer() {
    if (timerId) { clearInterval(timerId); timerId = null; }
  }

  function createPeer() {
    pc = new RTCPeerConnection({ iceServers: [] });

    pc.onicecandidate = (event) => {
      if (event.candidate) {
        post({ type: 'ice', data: JSON.stringify(event.candidate) });
      }
    };

    pc.ontrack = (event) => {
      if (!remoteStream) remoteStream = new MediaStream();
      event.streams[0].getTracks().forEach((track) => {
        if (track.kind === 'audio' && !remoteStream.getTracks().some((t) => t.id === track.id)) {
          remoteStream.addTrack(track);
        }
      });
      remoteAudio.srcObject = remoteStream;
      remoteAudio.play().catch(() => {});
    };

    pc.onconnectionstatechange = () => {
      if (!pc) return;
      if (pc.connectionState === 'connected') {
        avatarEl.classList.remove('pulse');
        startTimer();
        setStatus('En communication');
      } else if (pc.connectionState === 'failed') {
        stopTimer();
        setStatus('Connexion impossible (réseau).');
      } else if (pc.connectionState === 'disconnected') {
        setStatus('Connexion interrompue…');
      }
    };
  }

  async function startMedia() {
    localStream = await navigator.mediaDevices.getUserMedia({
      audio: {
        echoCancellation: true,
        noiseSuppression: true,
        autoGainControl: true
      },
      video: false
    });

    localStream.getAudioTracks().forEach((track) => pc.addTrack(track, localStream));
    post({ type: 'local-ready' });
  }

  async function init(message) {
    peerEl.textContent = message.peer || 'Appel audio';
    avatarEl.textContent = (message.peer || '?').trim().charAt(0).toUpperCase();
    avatarEl.classList.add('pulse');
    setStatus(message.role === 'caller' ? 'Appel en cours…' : 'Connexion…');

    createPeer();

    try {
      await startMedia();
    } catch (err) {
      post({ type: 'media-error', message: String((err && err.message) || err) });
      setStatus('Micro indisponible.');
      avatarEl.classList.remove('pulse');
      return;
    }

    if (message.role === 'caller') {
      setStatus('Appel en cours…');
    } else {
      setStatus('Connexion…');
    }
  }

  async function startOffer() {
    const offer = await pc.createOffer();
    await pc.setLocalDescription(offer);
    post({ type: 'signal', kind: 'offer', data: JSON.stringify(offer) });
    setStatus('Sonnerie…');
  }

  async function flushIce() {
    const queued = pendingIce.splice(0);
    for (const candidate of queued) {
      try { await pc.addIceCandidate(candidate); } catch (e) { /* candidat obsolète */ }
    }
  }

  async function onSignal(kind, data) {
    const description = JSON.parse(data);
    if (kind === 'offer') {
      await pc.setRemoteDescription(description);
      await flushIce();
      const answer = await pc.createAnswer();
      await pc.setLocalDescription(answer);
      post({ type: 'signal', kind: 'answer', data: JSON.stringify(answer) });
      setStatus('Connexion…');
    } else if (kind === 'answer') {
      await pc.setRemoteDescription(description);
      await flushIce();
      setStatus('Connexion…');
    }
  }

  async function onIce(data) {
    const candidate = JSON.parse(data);
    if (!pc.remoteDescription) { pendingIce.push(candidate); return; }
    try { await pc.addIceCandidate(candidate); } catch (e) { /* tardif */ }
  }

  function toggleMic() {
    if (!localStream) return;
    const tracks = localStream.getAudioTracks();
    if (tracks.length === 0) return;
    const enabled = !tracks[0].enabled;
    tracks.forEach((t) => { t.enabled = enabled; });
    micBtn.classList.toggle('off', !enabled);
    micBtn.textContent = enabled ? '🎤' : '🔇';
    micBtn.setAttribute('title', enabled ? 'Couper le micro' : 'Réactiver le micro');
  }

  micBtn.addEventListener('click', toggleMic);
  document.getElementById('end').addEventListener('click', () => post({ type: 'hangup' }));

  window.chrome.webview.addEventListener('message', async (event) => {
    const message = event.data;
    try {
      switch (message.type) {
        case 'init': await init(message); break;
        case 'start-offer': await startOffer(); break;
        case 'signal': await onSignal(message.kind, message.data); break;
        case 'ice-add': await onIce(message.data); break;
        case 'remote-ended':
          stopTimer();
          avatarEl.classList.remove('pulse');
          setStatus('Appel terminé');
          break;
      }
    } catch (err) {
      setStatus('Erreur: ' + ((err && err.message) || err));
    }
  });

  post({ type: 'ready' });
})();
</script>
</body>
</html>
""";
}
