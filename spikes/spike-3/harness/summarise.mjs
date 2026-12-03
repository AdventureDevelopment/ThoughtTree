// Builds the result tables of docs/spikes/spike-3-report.md from every result file in docs/spikes/spike-3/data/results
// (desktop series of harness/run.mjs and the device runner's files alike) and replaces the part between
// <!-- results:start --> and <!-- results:end -->. Usage: node harness/summarise.mjs [--print]
import fs from 'node:fs';
import path from 'node:path';

const here = path.dirname(new URL(import.meta.url).pathname);
const repoDir = path.resolve(here, '../../..');
const dir = path.join(repoDir, 'docs/spikes/spike-3/data/results');
const reportFile = path.join(repoDir, 'docs/spikes/spike-3-report.md');
const files = fs.existsSync(dir) ? fs.readdirSync(dir).filter(f => f.endsWith('.json')).sort() : [];
const results = files.map(f => ({ file: f, ...JSON.parse(fs.readFileSync(path.join(dir, f), 'utf8')) }));

const sec = (v) => v == null ? '–' : v >= 1000 ? `${(v / 1000).toFixed(2)} s` : `${Math.round(v)} ms`;
const us = (v) => v == null ? '–' : `${Math.round(v)} µs`;
const pct = (v, base) => v == null || base == null ? '–' : `${v >= base ? '+' : ''}${Math.round((v / base - 1) * 100)} %`;
const mb = (b) => `${(b / 1e6).toFixed(1)} MB`;
const kb = (b) => b == null ? '–' : `${Math.round(b / 1e3)} kB`;
const series = (r, scenario) => r.series.find(s => s.scenario === scenario);
const med = (r, scenario, key) => series(r, scenario)?.summary?.[key]?.median;
const p95 = (r, scenario, key) => series(r, scenario)?.summary?.[key]?.p95;
const runs = (r, scenario) => series(r, scenario)?.samples.length ?? 0;
const unsupported = (r, scenario) => series(r, scenario)?.samples.some(s => s.unsupported);
const spread = (r, scenario) => {
  const times = (series(r, scenario)?.samples ?? []).map(s => s.replayMs).filter(v => v != null);
  return times.length ? `${sec(Math.min(...times))} to ${sec(Math.max(...times))}` : '–';
};
const deviceName = (device) => device
  .replace(/ \(agent cloud container\)/, '')
  .replace(/desktop Chromium with CPU throttling (\d)x.*/, 'desktop, CPU throttled $1x¹')
  .replace(/ \((phone|tablet), on-device runner, no adb\)/, '')
  .replace(/\bTablet\b/, 'tablet');
const browserName = (browser) => browser.charAt(0).toUpperCase() + browser.slice(1);
const label = (r) => `${deviceName(r.device)}, ${browserName(r.browser)} ${(r.browserVersion ?? '').split('.')[0]}`;
const lines = [];

lines.push('Every run used the AOT build (the release build). The phone and tablet rows ran in the device\'s own browser through the on-device runner, without a computer (section 5).', '');

lines.push('**(1) Web Crypto support** (capability case: a key pair generated non-extractable, the private key\'s export refused as pkcs8 and jwk, a key pair kept in IndexedDB signs after a reload and its signature verifies, a changed message is rejected). Time per operation, median over the runs: 1,000 operations one after another, and 1,000 verifications started at once.', '');
lines.push('| Configuration | Algorithm | Supported | Public key | Signature | Sign, one by one | Verify, one by one | Verify, 1,000 at once |');
lines.push('| --- | --- | --- | --- | --- | --- | --- | --- |');
for (const r of results) for (const [name, title] of [['ed25519', 'Ed25519'], ['p256', 'ECDSA P-256']]) {
  const first = series(r, 'capability')?.samples[0]?.capability?.[name];
  if (!first) continue;
  const all = series(r, 'capability').samples.every(s => s.capability?.[name]?.supported);
  const why = first.error ? ` (${first.error})` : '';
  lines.push(`| ${label(r)} | ${title} | ${all ? 'yes' : 'no' + why} | ${first.publicKeyBytes ?? '–'} B | ${first.signatureBytes ?? '–'} B | ${us(med(r, 'capability', `capability.${name}.signUsPerOp`))} | ${us(med(r, 'capability', `capability.${name}.verifyUsPerOp`))} | ${us(med(r, 'capability', `capability.${name}.verifyParallelUsPerOp`))} |`);
}

lines.push('', '**(2) Replay of 100,000 events** (72,496 content blobs). Median (p95) from start of reading to the tree on screen. **Bold:** against spike 2\'s layout (3) unsigned. **After the slash**, and the only percentage in the column "Layout (3) unsigned": against spike 1\'s format.', '');
lines.push('| Configuration | Runs | Spike 1 format | Layout (3) unsigned | Ed25519, every signature checked | P-256, every signature checked | Signed, not checked (checked on arrival) |');
lines.push('| --- | --- | --- | --- | --- | --- | --- |');
for (const r of results) {
  const base = med(r, 'replay3', 'replayMs'), spike1 = med(r, 'replay1', 'replayMs');
  const cell = (s) => unsupported(r, s) ? 'not supported' : `${sec(med(r, s, 'replayMs'))} (${sec(p95(r, s, 'replayMs'))})`;
  const against = (s) => unsupported(r, s) ? '' : `, **${pct(med(r, s, 'replayMs'), base)}** / ${pct(med(r, s, 'replayMs'), spike1)}`;
  lines.push(`| ${label(r)} | ${runs(r, 'replay3')} | ${cell('replay1')} | ${cell('replay3')}, ${pct(base, spike1)} | ${cell('replay3-ed25519')}${against('replay3-ed25519')} | ${cell('replay3-p256')}${against('replay3-p256')} | ${cell('replay3-unchecked')}${against('replay3-unchecked')} |`);
}

lines.push('', '**Spread over the rounds** of table 2: fastest to slowest replay.', '');
lines.push('| Configuration | Runs | Spike 1 format | Layout (3) unsigned | Ed25519, every signature checked | P-256, every signature checked | Signed, not checked (checked on arrival) |');
lines.push('| --- | --- | --- | --- | --- | --- | --- |');
for (const r of results) {
  const cell = (s) => unsupported(r, s) ? 'not supported' : spread(r, s);
  lines.push(`| ${label(r)} | ${runs(r, 'replay3')} | ${cell('replay1')} | ${cell('replay3')} | ${cell('replay3-ed25519')} | ${cell('replay3-p256')} | ${cell('replay3-unchecked')} |`);
}

lines.push('', '**Where the replay time goes** (medians; JavaScript: IndexedDB read, AES-GCM decryption, signature checks; .NET: JSON parsing, join and apply).', '');
lines.push('| Configuration | Case | Read | Decrypt | Signature checks | Parse | Join and apply |');
lines.push('| --- | --- | --- | --- | --- | --- | --- |');
for (const r of results) for (const s of ['replay1', 'replay3', 'replay3-ed25519', 'replay3-p256', 'replay3-unchecked']) {
  if (unsupported(r, s) || !series(r, s)) continue;
  const checks = med(r, s, 'jsPhases.signaturesChecked');
  lines.push(`| ${label(r)} | ${s} | ${sec(med(r, s, 'jsPhases.readMs'))} | ${sec(med(r, s, 'jsPhases.decryptMs'))} | ${checks ? `${sec(med(r, s, 'jsPhases.verifyMs'))} (${checks.toLocaleString('en')}, ${med(r, s, 'jsPhases.signaturesFailed')} failed)` : '–'} | ${sec(med(r, s, 'phases.parseMs'))} | ${sec(med(r, s, s === 'replay1' ? 'phases.applyMs' : 'phases.joinApplyMs'))} |`);
}

lines.push('', '**(3) Signing a sync batch of 1,000 events** (725 content blobs, signed by one device). "Saved": serialise, sign, pad, encrypt and store the envelopes in one transaction (until the write counts as saved, ADR-088). "On arrival": the receiving device checks the batch\'s 1,725 signatures. Wire: envelope bytes a sync would send, signature as 64 bytes in front of the payload.', '');
lines.push('| Configuration | Unsigned: saved | Ed25519: sign / saved / on arrival | P-256: sign / saved / on arrival | Wire unsigned / signed | Envelopes that move up a bucket |');
lines.push('| --- | --- | --- | --- | --- | --- |');
for (const r of results) {
  const signed = (v) => med(r, 'sync', `sync.${v}.savedMs`) == null ? 'not supported' : `${sec(med(r, 'sync', `sync.${v}.signMs`))} / ${sec(med(r, 'sync', `sync.${v}.savedMs`))} (${pct(med(r, 'sync', `sync.${v}.savedMs`), med(r, 'sync', 'sync.none.savedMs'))}) / ${sec(med(r, 'sync', `sync.${v}.receiveVerifyMs`))}`;
  const wire = med(r, 'sync', 'sync.none.wireBytes'), wireSigned = med(r, 'sync', 'sync.ed25519.wireBytes') ?? med(r, 'sync', 'sync.p256.wireBytes');
  lines.push(`| ${label(r)} | ${sec(med(r, 'sync', 'sync.none.savedMs'))} | ${signed('ed25519')} | ${signed('p256')} | ${kb(wire)} / ${kb(wireSigned)} (${pct(wireSigned, wire)}) | ${med(r, 'sync', 'sync.ed25519.crossedBucket') ?? med(r, 'sync', 'sync.p256.crossedBucket') ?? '–'} of 1,725 |`);
}

const setup = results.find(r => r.setup?.sizes)?.setup;
if (setup) {
  const z = setup.sizes;
  const sum = (keys) => keys.reduce((a, k) => a + z[k].storedBytes, 0);
  lines.push('', '**Local blocks** (computed by the setup run: ciphertext and nonce, IndexedDB\'s own overhead not included). A signed block carries 69 bytes per line: device index, line length, signature.', '');
  lines.push('| Layout | Event blocks | Content blocks | Total | Against layout (3) unsigned |');
  lines.push('| --- | --- | --- | --- | --- |');
  const base = sum(['L3e', 'L3c']);
  lines.push(`| Spike 1 format | ${mb(z.L1.storedBytes)} | – | ${mb(z.L1.storedBytes)} | ${pct(z.L1.storedBytes, base)} |`);
  for (const [name, e, c] of [['Layout (3) unsigned', 'L3e', 'L3c'], ['Layout (3), Ed25519', 'Ee', 'Ec'], ['Layout (3), P-256', 'Pe', 'Pc']]) {
    if (!z[e]) continue;
    lines.push(`| ${name} | ${mb(z[e].storedBytes)} | ${mb(z[c].storedBytes)} | ${mb(sum([e, c]))} | ${pct(sum([e, c]), base)} |`);
  }
}
lines.push('', `Result files: ${files.map(f => `\`${f}\``).join(', ') || 'none'}.`);

const table = lines.join('\n');
if (process.argv.includes('--print') || !fs.existsSync(reportFile)) { console.log(table); process.exit(0); }
const report = fs.readFileSync(reportFile, 'utf8');
const updated = report.replace(/<!-- results:start -->[\s\S]*<!-- results:end -->/, `<!-- results:start -->\n${table}\n<!-- results:end -->`);
fs.writeFileSync(reportFile, updated);
console.log('updated', path.relative(repoDir, reportFile));
