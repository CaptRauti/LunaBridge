'use strict';
/*
 * Integrationstest für bin/plugin.js
 *
 * Startet einen Mock von LunaBridge (/api/status, POST /api/*) und einen
 * WebSocket-Server, der die Stream-Deck-App spielt. Dann werden willAppear-
 * und keyDown-Ereignisse geschickt und geprüft, dass das Plugin die richtigen
 * HTTP-Aufrufe macht und Zustände/Titel setzt. Es wird KEINE echte Kamera
 * angesprochen.
 *
 *   node test/plugin.test.js
 */

const http = require('http');
const path = require('path');
const { spawn } = require('child_process');
const WebSocket = require('ws');

const received = [];           // {method, path}
let status = { Ok: true, Connected: true, Recording: false, Tracking: false, BatteryPercent: 86 };

const mock = http.createServer((req, res) => {
  let body = '';
  req.on('data', (c) => (body += c));
  req.on('end', () => {
    received.push({ method: req.method, path: req.url });
    res.setHeader('Content-Type', 'application/json');
    if (req.method === 'GET' && req.url === '/api/status') {
      res.end(JSON.stringify(status));
      return;
    }
    if (req.method === 'POST') {
      if (req.url === '/api/recording/toggle') status.Recording = !status.Recording;
      if (req.url === '/api/tracking/toggle') status.Tracking = !status.Tracking;
      res.end(JSON.stringify({ Ok: true }));
      return;
    }
    res.statusCode = 404;
    res.end(JSON.stringify({ Ok: false }));
  });
});

const sent = [];               // Nachrichten, die das Plugin an "Stream Deck" schickt

function wait(ms) { return new Promise((r) => setTimeout(r, ms)); }
function fail(msg) { console.error('FEHLGESCHLAGEN:', msg); process.exitCode = 1; }

mock.listen(0, '127.0.0.1', async () => {
  const apiPort = mock.address().port;

  const wss = new WebSocket.Server({ port: 0, host: '127.0.0.1' }, async () => {
    const wsPort = wss.address().port;

    const child = spawn(process.execPath, [
      path.join(__dirname, '..', 'bin', 'plugin.js'),
      '-port', String(wsPort),
      '-pluginUUID', 'com.lunabridge.control',
      '-registerEvent', 'registerPlugin',
      '-info', JSON.stringify({ application: { platform: 'windows' } })
    ], { stdio: ['ignore', 'inherit', 'inherit'] });

    let socket = null;
    wss.on('connection', (s) => { socket = s; s.on('message', (d) => sent.push(JSON.parse(d.toString()))); });

    await wait(700);
    if (!socket) { fail('Plugin hat keine WebSocket-Verbindung aufgebaut'); child.kill(); return; }

    const reg = sent.find((m) => m.event === 'registerPlugin');
    if (reg && reg.uuid === 'com.lunabridge.control') console.log('OK  registerPlugin empfangen');
    else fail('registerPlugin fehlt');

    // Plugin auf den Mock-Endpoint umbiegen
    socket.send(JSON.stringify({ event: 'didReceiveGlobalSettings', payload: { settings: { baseUrl: 'http://127.0.0.1:' + apiPort } } }));
    await wait(400);

    // Aktionen "erscheinen"
    const actions = [
      ['ctx-rec', 'com.lunabridge.control.record', {}],
      ['ctx-trk', 'com.lunabridge.control.tracking', {}],
      ['ctx-pat', 'com.lunabridge.control.patrol', {}],
      ['ctx-rep', 'com.lunabridge.control.replay', {}],
      ['ctx-sta', 'com.lunabridge.control.status', {}],
      ['ctx-save', 'com.lunabridge.control.scenesave', { preset: 6 }],
      ['ctx-recall', 'com.lunabridge.control.scenerecall', { preset: 6 }],
      ['ctx-pre3', 'com.lunabridge.control.preset', { preset: 3 }]
    ];
    for (const [context, action, settings] of actions) {
      socket.send(JSON.stringify({ event: 'willAppear', action, context, device: 'test', payload: { settings, coordinates: { column: 0, row: 0 }, controller: 'Keypad', isInMultiAction: false } }));
    }
    await wait(1500); // Polling laufen lassen

    if (received.some((r) => r.method === 'GET' && r.path === '/api/status')) console.log('OK  GET /api/status (Polling)');
    else fail('kein Statusabruf');

    // Tastendrücke
    for (const [context, action] of actions) {
      socket.send(JSON.stringify({ event: 'keyDown', action, context, device: 'test', payload: { settings: {}, coordinates: { column: 0, row: 0 }, isInMultiAction: false } }));
      await wait(350);
    }
    await wait(600);

    const has = (m, p) => received.some((r) => r.method === m && r.path === p);
    const checks = [
      ['POST', '/api/recording/toggle'],
      ['POST', '/api/tracking/toggle'],
      ['POST', '/api/patrol/toggle'],
      ['POST', '/api/replay/save'],
      ['POST', '/api/scene/6/save'],
      ['POST', '/api/scene/6/recall'],
      ['POST', '/api/preset/3']
    ];
    for (const [m, p] of checks) {
      if (has(m, p)) console.log('OK  ' + m + ' ' + p);
      else fail('fehlt: ' + m + ' ' + p);
    }

    const setStates = sent.filter((m) => m.event === 'setState');
    if (setStates.length) console.log('OK  setState-Nachrichten:', setStates.length);
    else fail('keine setState-Nachrichten');

    const statusTitle = sent.filter((m) => m.event === 'setTitle').map((m) => m.payload.title);
    console.log('    Titel-Updates:', JSON.stringify(statusTitle.slice(-4)));

    child.kill();
    wss.close();
    mock.close();
    await wait(200);
    console.log(process.exitCode ? '\nERGEBNIS: FEHLER' : '\nERGEBNIS: ALLE PRÜFUNGEN BESTANDEN');
    process.exit(process.exitCode || 0);
  });
});
