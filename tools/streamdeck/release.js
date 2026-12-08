#!/usr/bin/env node
/**
 * release.js — baut die freigabefähige Datei <uuid>.streamDeckPlugin.
 *
 *   node release.js                      nur validieren und packen
 *   node release.js --version 1.0.1.0    Version setzen, dann validieren und packen
 *
 * Voraussetzung: die offizielle CLI von Elgato
 *   npm i -g @elgato/cli
 *
 * Die erzeugte Datei ist der Installer: ein Doppelklick installiert das Plugin in
 * Stream Deck. Sie wird an ein GitHub-Release gehängt, nicht ins Repo committet.
 */
const { spawnSync } = require('child_process');
const crypto = require('crypto');
const fs = require('fs');
const path = require('path');

const ROOT = __dirname;
const UUID = 'com.lunabridge.control';
const PLUGIN = path.join(ROOT, `${UUID}.sdPlugin`);
const DIST = path.join(ROOT, 'dist');
const MANIFEST = path.join(PLUGIN, 'manifest.json');

function die(msg) { console.error('FEHLER: ' + msg); process.exit(1); }

// ------------------------------------------------------------------ Argumente
const args = process.argv.slice(2);
const vi = args.indexOf('--version');
const wanted = vi >= 0 ? args[vi + 1] : null;

if (!fs.existsSync(MANIFEST)) die(`Plugin-Ordner nicht gefunden: ${PLUGIN}`);

// ------------------------------------------------------------------ Version
if (wanted) {
  if (!/^\d+\.\d+\.\d+(\.\d+)?$/.test(wanted)) {
    die('Version muss die Form major.minor.patch[.build] haben, z. B. 1.0.1.0');
  }
  const four = wanted.split('.').length === 4 ? wanted : `${wanted}.0`;
  const manifest = JSON.parse(fs.readFileSync(MANIFEST, 'utf8'));
  if (manifest.Version === four) {
    console.log(`Version bleibt ${four}`);
  } else {
    manifest.Version = four;
    fs.writeFileSync(MANIFEST, JSON.stringify(manifest, null, 2) + '\n', 'utf8');
    // package.json braucht drei Teile, der Build-Teil der Plugin-Version faellt weg
    const pkgPath = path.join(PLUGIN, 'package.json');
    const pkg = JSON.parse(fs.readFileSync(pkgPath, 'utf8'));
    pkg.version = four.split('.').slice(0, 3).join('.');
    fs.writeFileSync(pkgPath, JSON.stringify(pkg, null, 2) + '\n', 'utf8');
    console.log(`Version gesetzt: ${four}`);
  }
}

// ------------------------------------------------------------------ CLI da?
const probe = spawnSync('streamdeck', ['-v'], { shell: true, encoding: 'utf8' });
if (probe.status !== 0) {
  die('Elgato-CLI "streamdeck" nicht gefunden. Installation: npm i -g @elgato/cli');
}

// ------------------------------------------------------------------ Validieren
console.log('\n== Validierung ==');
const val = spawnSync('streamdeck', ['validate', `"${PLUGIN}"`], { shell: true, stdio: 'inherit' });
if (val.status !== 0) die('Validierung fehlgeschlagen - Paket wurde NICHT gebaut.');

// ------------------------------------------------------------------ Packen
console.log('\n== Packen ==');
fs.rmSync(DIST, { recursive: true, force: true });
const pack = spawnSync('streamdeck', ['pack', `"${PLUGIN}"`, '--output', `"${DIST}"`],
  { shell: true, stdio: 'inherit' });
if (pack.status !== 0) die('Packen fehlgeschlagen.');

// ------------------------------------------------------------------ Ergebnis
const artifact = path.join(DIST, `${UUID}.streamDeckPlugin`);
if (!fs.existsSync(artifact)) die(`Paket nicht gefunden: ${artifact}`);

const buf = fs.readFileSync(artifact);
const sha = crypto.createHash('sha256').update(buf).digest('hex');
const manifest = JSON.parse(fs.readFileSync(MANIFEST, 'utf8'));

console.log('\n== Freigabe ==');
console.log(`  ${manifest.Name} ${manifest.Version}  (${manifest.UUID})`);
console.log(`  Datei  : ${artifact}`);
console.log(`  Größe  : ${(buf.length / 1024).toFixed(0)} KB`);
console.log(`  SHA256 : ${sha}`);
console.log('\nDiese Datei an das GitHub-Release hängen - ein Doppelklick installiert sie.');
