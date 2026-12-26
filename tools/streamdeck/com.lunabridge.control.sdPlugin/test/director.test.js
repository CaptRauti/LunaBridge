'use strict';
const net = require('node:net');
const assert = require('node:assert/strict');
const { once } = require('node:events');
const { fork } = require('node:child_process');
const { WebSocketServer } = require('ws');

// Redirect only the plugin child to a private Windows pipe, never the live mixer.
if (process.argv[2] === 'plugin') {
  const connect = net.createConnection;
  net.createConnection = (path, ...args) => connect(path === String.raw`\\.\pipe\lunabridge-director` ? process.argv[3] : path, ...args);
  require('../bin/plugin');
} else require('node:test')('Director keys via WebSocket and named pipe', { timeout: 8000 }, async t => {
  const pipe = String.raw`\\.\pipe\lb-test-${process.pid}`;
  const commands = [];
  const server = net.createServer(socket => {
    let line = '';
    socket.on('data', chunk => {
      line += chunk;
      if (!line.includes('\n')) return;
      commands.push(line);
      if (line === 'preview B\n') return socket.end('ERR invalid command or fade busy\n');
      if (line === 'preview Split\n') return socket.end('OK truncated');
      socket.write('O');
      setTimeout(() => socket.end('K Preview=Pip@0,0 Program=A@936,516 Fade=False Auto=True\n'), 10);
    });
  }).listen(pipe);
  t.after(() => server.close());
  await once(server, 'listening');
  const deck = new WebSocketServer({host:'127.0.0.1', port:0});
  t.after(() => deck.close());
  await once(deck, 'listening');
  const plugin = fork(__filename, ['plugin', pipe, '-port', String(deck.address().port), '-registerEvent', 'registerPlugin', '-pluginUUID', 'test']);
  t.after(() => plugin.kill());
  const [ws] = await once(deck, 'connection');
  const action = require('../manifest.json').Actions.find(a => a.UUID.endsWith('.director')).UUID;
  const key = (context, settings) => {
    for (const event of ['willAppear','keyDown']) ws.send(JSON.stringify({event, context, action, payload:{settings}}));
  };
  const results = [];
  const wait = n => new Promise(resolve => {
    function receive(data) {
      const m = JSON.parse(data);
      if (m.event.startsWith('show')) results.push([m.context,m.event]);
      if (results.length === n) { ws.off('message', receive); resolve(); }
    }
    ws.on('message', receive);
  });
  const done = wait(10);
  key('p',{layout:'ReversePip'});
  key('xy',{operation:'position',x:0,y:540});
  key('c',{operation:'cut'});
  key('f',{operation:'fade',ms:1200});
  key('a',{operation:'auto',auto:'off'});
  key('busy',{layout:'B'});
  key('short',{layout:'Split'});
  key('odd',{operation:'position',x:3});
  key('range',{operation:'fade',ms:5001});
  key('inject',{layout:'A\ncut'});
  await done;
  assert.deepEqual(commands,['preview ReversePip\n','position 0 540\n','cut\n','fade 1200\n','auto off\n','preview B\n','preview Split\n']);
  assert.deepEqual(results,['p','xy','c','f','a','busy','short','odd','range','inject'].map((id,i)=>[id,i<5?'showOk':'showAlert']));
  server.close();
  const offline = wait(11);
  key('offline',{operation:'cut'});
  await offline;
  assert.deepEqual(results.at(-1),['offline','showAlert']);
});
