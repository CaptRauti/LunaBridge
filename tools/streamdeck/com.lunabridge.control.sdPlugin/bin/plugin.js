'use strict';
/*
 * LunaBridge – Stream Deck Plugin
 * Steuert LunaBridge über den lokalen Steuer-Endpoint (Vorgabe 127.0.0.1:17823).
 *
 * Aufrufe laut Handbuch §19:
 *   POST /api/preset/1 .. /6   POST /api/recording/start|stop|toggle
 *   POST /api/tracking/toggle  POST /api/patrol/start|stop|toggle
 *   POST /api/replay/save      GET  /api/status
 */

const WebSocket = require('ws');
const http = require('http');
const net = require('node:net');
const fs = require('fs');
const path = require('path');
const { spawn } = require('child_process');

// ------------------------------------------------------------------ Argumente
const argv = process.argv.slice(2);
function arg(name) {
  const i = argv.indexOf('-' + name);
  return i >= 0 ? argv[i + 1] : undefined;
}
const wsPort = arg('port');
const pluginUUID = arg('pluginUUID');
const registerEvent = arg('registerEvent');

// ------------------------------------------------------------------ Konfiguration
const DEFAULT_BASE = 'http://127.0.0.1:17823';

// Wo der Client liegen kann, in dieser Reihenfolge. Ein im Eigenschaftsfenster
// eingetragener Pfad hat Vorrang vor dieser Liste.
//   %ProgramData%\LunaBridge\client  = Ziel des LunaBridge-Installers (Default-InstallDir)
//   %LOCALAPPDATA%\LunaBridge        = Variante fuer eine Installation pro Benutzer
const APP_CANDIDATES = [
  path.join(process.env.ProgramData || 'C:/ProgramData',
    'LunaBridge', 'client', 'LunaBridge.Client.exe'),
  path.join(process.env.LOCALAPPDATA || process.env.USERPROFILE || 'C:/',
    'LunaBridge', 'LunaBridge.Client.exe')
].map((p) => p.replace(/\\/g, '/'));

const POLL_MS = 1000;

let baseUrl = DEFAULT_BASE;
let appPath = '';   // leer = automatisch aus APP_CANDIDATES

const A = {
  DIRECTOR: 'com.lunabridge.control.director',
  RECORD: 'com.lunabridge.control.record',
  TRACKING: 'com.lunabridge.control.tracking',
  PATROL: 'com.lunabridge.control.patrol',
  REPLAY: 'com.lunabridge.control.replay',
  PRESET: 'com.lunabridge.control.preset',
  SAVE: 'com.lunabridge.control.scenesave',
  RECALL: 'com.lunabridge.control.scenerecall',
  STATUS: 'com.lunabridge.control.status',
  OPEN: 'com.lunabridge.control.open'
};

// ------------------------------------------------------------------ WebSocket
let ws = null;
const contexts = new Map(); // context -> { action, settings }

function send(msg) {
  if (ws && ws.readyState === WebSocket.OPEN) ws.send(JSON.stringify(msg));
}

function connect() {
  ws = new WebSocket('ws://127.0.0.1:' + wsPort);
  ws.on('open', () => send({ event: registerEvent, uuid: pluginUUID }));
  ws.on('message', (data) => {
    let msg;
    try { msg = JSON.parse(data.toString()); } catch (e) { return; }
    handle(msg);
  });
  ws.on('close', () => setTimeout(connect, 1000));
  ws.on('error', () => { /* close handler reconnects */ });
}

// ------------------------------------------------------------------ HTTP
function api(method, path) {
  return new Promise((resolve) => {
    const req = http.request(baseUrl + path, { method, timeout: path.startsWith('/api/scene/') ? 15000 : 3000 }, (res) => {
      let body = '';
      res.on('data', (c) => (body += c));
      res.on('end', () => {
        let json = null;
        try { json = JSON.parse(body); } catch (e) { /* non-JSON */ }
        resolve({ status: res.statusCode, json, raw: body });
      });
    });
    req.on('error', () => resolve(null));
    req.on('timeout', () => { req.destroy(); resolve(null); });
    req.end();
  });
}

function post(path) { return api('POST', path); }
function getStatus() { return api('GET', '/api/status'); }

// ------------------------------------------------------------------ Nachrichten
function handle(msg) {
  switch (msg.event) {
    case 'willAppear':
      contexts.set(msg.context, { action: msg.action, settings: msg.payload.settings || {} });
      applyPresetTitle(msg.context);
      tick();
      break;
    case 'willDisappear':
      contexts.delete(msg.context);
      break;
    case 'didReceiveSettings':
      if (contexts.has(msg.context)) {
        contexts.get(msg.context).settings = msg.payload.settings || {};
        applyPresetTitle(msg.context);
      }
      break;
    case 'didReceiveGlobalSettings': {
      const s = (msg.payload && msg.payload.settings) || {};
      baseUrl = (s.baseUrl && String(s.baseUrl).replace(/\/+$/, '')) || DEFAULT_BASE;
      appPath = s.appPath ? String(s.appPath).trim() : '';
      tick();
      break;
    }
    case 'keyDown':
      onKeyDown(msg);
      break;
    case 'systemDidWakeUp':
    case 'applicationDidLaunch':
    case 'applicationDidTerminate':
      tick();
      break;
  }
}

function applyPresetTitle(context) {
  const s = contexts.get(context).settings || {};
  const n = clampPreset(s.preset);
  const action = contexts.get(context).action;
  if (action === A.DIRECTOR) setTitle(context, (directorCommand(s) || 'Fehler').replace(' ', '\n'));
  if (action === A.PRESET) setTitle(context, 'Preset ' + n);
  if (action === A.SAVE || action === A.RECALL) setTitle(context, (action === A.SAVE ? 'Save ' : 'Scene ') + n);
}

function clampPreset(v) {
  const n = parseInt(v, 10);
  if (!n || n < 1 || n > 6) return 1;
  return n;
}

function directorCommand(s) {
  const layout = s.layout ?? 'A', ms = s.ms ?? 500;
  const x = s.x ?? 936, y = s.y ?? 516, auto = s.auto ?? 'on';
  switch (s.operation ?? 'preview') {
    case 'preview': return ['A', 'B', 'Split', 'Pip', 'ReversePip'].includes(layout) && `preview ${layout}`;
    case 'cut': return 'cut';
    case 'fade': return Number.isInteger(ms) && ms >= 100 && ms <= 5000 && `fade ${ms}`;
    case 'position': return Number.isInteger(x) && Number.isInteger(y) && x >= 0 && x <= 960 &&
      y >= 0 && y <= 540 && !(x % 2 || y % 2) && `position ${x} ${y}`;
    case 'auto': return ['on', 'off'].includes(auto) && `auto ${auto}`;
  }
}

// DirectorHost accepts one connection at a time. Never replay a sent cut.
let directorQueue = Promise.resolve();
function directorRequest(command) {
  return new Promise(resolve => {
    const socket = net.createConnection(String.raw`\\.\pipe\lunabridge-director`);
    const timer = setTimeout(() => finish(false), 1500);
    function finish(ok) {
      clearTimeout(timer);
      socket.destroy();
      resolve(ok);
    }
    let reply = '';
    socket.once('connect', () => socket.write(command + '\n'));
    socket.setEncoding('utf8');
    socket.on('data', chunk => {
      reply += chunk;
      if (reply.length > 4096) finish(false);
      else if (reply.includes('\n')) finish(reply.startsWith('OK '));
    });
    socket.once('error', () => finish(false));
    socket.once('close', () => finish(false));
  });
}

async function onKeyDown(msg) {
  const action = msg.action;
  const settings = (contexts.get(msg.context) && contexts.get(msg.context).settings) || {};

  if (action === A.DIRECTOR) {
    const command = directorCommand(msg.payload?.settings ?? settings);
    const expires = Date.now() + 1500;
    directorQueue = directorQueue.then(() => command && Date.now() < expires && directorRequest(command)).catch(() => false);
    send({ event: await directorQueue ? 'showOk' : 'showAlert', context: msg.context });
  }
  else if (action === A.RECORD) { await post('/api/recording/toggle'); setTimeout(tick, 150); }
  else if (action === A.TRACKING) { await post('/api/tracking/toggle'); setTimeout(tick, 150); }
  else if (action === A.PATROL) { await post('/api/patrol/toggle'); setTimeout(tick, 150); }
  else if (action === A.REPLAY) {
    const r = await post('/api/replay/save');
    const ok = r && r.status >= 200 && r.status < 300;
    // kurze Rückmeldung im Titel
    showTemp(msg.context, ok ? 'gespeichert' : (r && r.status === 409 ? 'kein Puffer' : 'Fehler'));
  }
  else if (action === A.SAVE || action === A.RECALL) {
    const n = settings.preset ?? 1;
    if (!/^[1-6]$/.test(String(n))) return send({ event: 'showAlert', context: msg.context });
    const r = await post(`/api/scene/${n}/${action === A.SAVE ? 'save' : 'recall'}`);
    send({ event: r && r.status === 200 ? 'showOk' : 'showAlert', context: msg.context });
    setTimeout(tick, 150);
  }
  else if (action === A.PRESET) {
    const n = clampPreset(settings.preset);
    await post('/api/preset/' + n);
    showTemp(msg.context, 'Preset ' + n);
    setTimeout(tick, 150);
  }
  else if (action === A.STATUS) { await tick(true); }
  else if (action === A.OPEN) { openApp(msg.context); }
}

// ------------------------------------------------------------------ Anzeige
function setState(context, state) { send({ event: 'setState', context, payload: { state } }); }
function setTitle(context, title) { send({ event: 'setTitle', context, payload: { title, target: 0 } }); }

const tempTimers = new Map();
function showTemp(context, text) {
  setTitle(context, text);
  clearTimeout(tempTimers.get(context));
  tempTimers.set(context, setTimeout(() => {
    const c = contexts.get(context);
    if (!c) return;
    if (c.action === A.PRESET) applyPresetTitle(context);
    else setTitle(context, defaultTitle(c.action));
  }, 1500));
}

function defaultTitle(action) {
  switch (action) {
    case A.RECORD: return 'REC';
    case A.TRACKING: return 'Tracking';
    case A.PATROL: return 'Pendel';
    case A.REPLAY: return 'Replay';
    case A.STATUS: return 'Status';
    case A.OPEN: return 'LunaBridge';
    default: return '';
  }
}

function patrolOn(st) {
  if (!st) return null;
  const v = st.Patrol;
  if (v === undefined || v === null) return null;
  if (typeof v === 'boolean') return v;
  const s = String(v).trim().toLowerCase();
  if (s === '' || s === 'aus' || s === 'off' || s === 'false' || s === '0') return false;
  return true;
}

// ------------------------------------------------------------------ Statusabgleich
let polling = false;
async function tick(forceTitle) {
  if (polling || ![...contexts.values()].some(c => c.action !== A.DIRECTOR)) return;
  polling = true;
  try {
    const r = await getStatus();
    const st = r && r.json;
    const reachable = !!st && st.Ok === true;

    for (const [context, c] of contexts.entries()) {
      if (c.action === A.RECORD) setState(context, st && st.Recording ? 1 : 0);
      else if (c.action === A.TRACKING) setState(context, st && st.Tracking ? 1 : 0);
      else if (c.action === A.PATROL) {
        const p = patrolOn(st);
        if (p !== null) setState(context, p ? 1 : 0);
      }
      else if (c.action === A.STATUS) updateStatusButton(context, st, reachable, forceTitle);
    }
  } finally {
    polling = false;
  }
}

function updateStatusButton(context, st, reachable, forceTitle) {
  if (!reachable) {
    setState(context, 2); // off
    if (forceTitle) setTitle(context, 'offline');
    else setTitle(context, 'offline');
    return;
  }
  const batt = (typeof st.BatteryPercent === 'number') ? st.BatteryPercent : null;
  const rec = !!st.Recording;
  const warn = (batt !== null && batt < 15) || (st.Connected === false);
  setState(context, warn ? 1 : 0);
  const bits = [];
  if (batt !== null) bits.push(batt + '%');
  if (rec) bits.push('REC');
  if (st.Tracking) bits.push('TRK');
  setTitle(context, bits.length ? bits.join(' ') : (st.Connected ? 'ok' : 'offline'));
}

// ------------------------------------------------------------------ App öffnen
// Läuft der Client schon, wird sein Fenster nach vorn geholt; nur wenn er nicht
// läuft, wird er neu gestartet. Die Prüfung macht bin/focus.ps1 (Exitcode 3 = läuft nicht).
const FOCUS_PS = path.join(__dirname, 'focus.ps1');

function startApp() {
  const target = resolveAppPath();
  if (!target) return false;
  try {
    spawn(target, [], { detached: true, stdio: 'ignore' }).unref();
    return true;
  } catch (e) { return false; }
}

// Liefert den Client-Pfad oder null. Ein im Eigenschaftsfenster eingetragener Pfad zählt
// nur, wenn die Datei wirklich da ist - sonst würde die Taste still ins Leere starten.
function resolveAppPath() {
  if (appPath && fs.existsSync(appPath)) return appPath;
  return APP_CANDIDATES.find((p) => fs.existsSync(p)) || null;
}

function openApp(context) {
  let ps;
  try {
    ps = spawn('powershell.exe',
      ['-NoProfile', '-NonInteractive', '-ExecutionPolicy', 'Bypass', '-File', FOCUS_PS],
      { stdio: 'ignore', windowsHide: true });
  } catch (e) {
    if (!startApp() && context) showTemp(context, 'Pfad fehlt');
    return;
  }
  // Nur Code 3 ("läuft nicht") startet die App. Bei jedem anderen Ausgang - auch
  // wenn PowerShell selbst scheitert - passiert nichts, damit keine zweite Instanz entsteht.
  ps.on('error', () => { });
  ps.on('exit', (code) => {
    if (code !== 3) return;
    if (!startApp() && context) showTemp(context, 'Pfad fehlt');
  });
}

// ------------------------------------------------------------------ Start
connect();
setInterval(tick, POLL_MS);
