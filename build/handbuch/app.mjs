// StudyScope in einer Sandbox starten und über das DevTools-Protokoll bedienen (Node ≥ 22, ohne Zusatzpakete, nur Windows).
// Die App sieht nie echte Benutzerdaten: eigener Datenordner, eigener WebView2-Ordner, STUDYSCOPE_REQUIRE_SANDBOX=1.
import { spawn } from 'node:child_process';
import path from 'node:path';

export const wait = ms => new Promise(r => setTimeout(r, ms));

export async function startApp({ exe, box, lang, port, args = [], env = {} }) {
  const child = spawn(exe, args, {
    stdio: 'ignore',
    env: {
      ...process.env,
      STUDYSCOPE_USER_DATA_DIR: path.join(box, 'data'), STUDYSCOPE_REQUIRE_SANDBOX: '1', STUDYSCOPE_UI_CULTURE: lang,
      WEBVIEW2_USER_DATA_FOLDER: path.join(box, 'webview2'),
      WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS: `--remote-debugging-port=${port}`, ...env,
    },
  });
  try {
    let page;
    for (let i = 0; i < 75 && !page; i++) {
      await wait(400);
      try { page = (await (await fetch(`http://127.0.0.1:${port}/json`)).json()).find(p => p.type === 'page'); } catch { /* startet noch */ }
    }
    if (!page) throw new Error('App meldet sich nicht (DevTools-Port)');
    const socket = new WebSocket(page.webSocketDebuggerUrl);
    await new Promise((resolve, reject) => { socket.onopen = resolve; socket.onerror = reject; });
    const open = new Map(), errors = [];
    let id = 0;
    socket.onmessage = m => {
      const d = JSON.parse(m.data);
      if (d.method === 'Runtime.exceptionThrown') errors.push(d.params.exceptionDetails.exception?.description ?? d.params.exceptionDetails.text);
      if (d.method === 'Log.entryAdded' && d.params.entry.level === 'error') errors.push(d.params.entry.text + ' ' + (d.params.entry.url ?? ''));
      const done = open.get(d.id);
      if (typeof done === 'function') { open.delete(d.id); done(d); }
    };
    const cdp = (method, params = {}) => new Promise((resolve, reject) => {
      const n = ++id;
      open.set(n, d => d.error ? reject(new Error(`${method}: ${d.error.message}`)) : resolve(d.result));
      socket.send(JSON.stringify({ id: n, method, params }));
    });
    const js = async expression => {
      const r = await cdp('Runtime.evaluate', { expression, awaitPromise: true, returnByValue: true });
      if (r.exceptionDetails) throw new Error(r.exceptionDetails.exception?.description ?? r.exceptionDetails.text);
      return r.result.value;
    };
    const until = async (expression, what = expression, ms = 15000) => {
      for (const end = Date.now() + ms; Date.now() < end;) { if (await js(expression)) return; await wait(100); }
      throw new Error('Zeit abgelaufen: ' + what);
    };
    const key = async (name, code = name, vk = 0, modifiers = 0) => {
      for (const type of ['rawKeyDown', 'keyUp']) await cdp('Input.dispatchKeyEvent', { type, key: name, code, windowsVirtualKeyCode: vk, modifiers });
    };
    const size = (width, height, deviceScaleFactor = 1) => cdp('Emulation.setDeviceMetricsOverride', { width, height, deviceScaleFactor, mobile: false });
    await cdp('Runtime.enable'); await cdp('Log.enable');
    return { cdp, js, until, key, size, errors, close: () => { try { socket.close(); } catch { /* egal */ } child.kill(); } };
  } catch (e) { child.kill(); throw e; }
}
