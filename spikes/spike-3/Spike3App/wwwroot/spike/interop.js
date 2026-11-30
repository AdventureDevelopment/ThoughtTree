// Browser adapter of spike 3: IndexedDB, Web Crypto (AES-GCM, Ed25519, ECDSA P-256) and timing, reached from .NET
// through [JSImport]. One database holds every layout, each as local blocks of 1,000 events (ADR-086):
//   L1          spike 1's format: event lines with the text inside (the baseline of spike 1 and 2).
//   L3e, L3c    spike 2's chosen layout (ADR-091): event blocks without text, content blocks apart; unsigned.
//   Ee, Ec      layout 3 signed with Ed25519: each line carries the writing device's signature.
//   Pe, Pc      layout 3 signed with ECDSA P-256.
// A signed block's plaintext is a header (u32 line count, then per line: u8 device index, u32 line length,
// 64-byte signature) followed by the same lines as the unsigned block. The signature covers the line without
// its newline: an event line holds the event's structure, a content line the blob's id and text, so a blob has a
// signature of its own and erasing it leaves the event verifiable.
// Device key pairs: generated non-extractable (as the tree key, ADR-073) and kept as CryptoKey objects in IndexedDB.
// The raw AES test key is test data; production keys are non-extractable handles unwrapped by a device key (ADR-073).
import { saveRun } from './device-store.js';

const enc = new TextEncoder();
const BUCKETS = [512, 1024, 2048, 4096, 8192, 16384];          // ADR-087, event payloads
const BLOB_BUCKETS = [256, 512, 1024, 2048, 4096, 8192, 16384]; // ADR-087, content blobs
const BLOCK_PAD = [16384];                                      // ADR-086: a block's plaintext to a multiple of 16 KiB
const LABEL = { event: 'thoughttree/event/v1', blob: 'thoughttree/content/v1', block: 'thoughttree/event-block/v1', cblock: 'thoughttree/content-block/v1',
  signEvent: 'thoughttree/event-signature/v1', signBlob: 'thoughttree/content-signature/v1' };
export const ALGORITHMS = {
  ed25519: { generate: { name: 'Ed25519' }, sign: { name: 'Ed25519' }, import: { name: 'Ed25519' } },
  p256: { generate: { name: 'ECDSA', namedCurve: 'P-256' }, sign: { name: 'ECDSA', hash: 'SHA-256' }, import: { name: 'ECDSA', namedCurve: 'P-256' } },
};
const SIGNED_STORES = { ed25519: ['Ee', 'Ec'], p256: ['Pe', 'Pc'] };
const ALGORITHM_OF_STORE = { Ee: 'ed25519', Ec: 'ed25519', Pe: 'p256', Pc: 'p256' };
const CONTENT_STORES = new Set(['L3c', 'Ec', 'Pc']);
const ENTRY = 1 + 4 + 64;
const DB_NAME = 'tt-spike3-data', DB_VERSION = 1;
const S = { key: null, keyId: '', accountId: '', treeId: '', db: null, staged: {}, bufs: [], stats: {}, publicKeys: {}, privateKeys: {}, support: null };

function stat(name, ms) { S.stats[name] = Math.round(((S.stats[name] || 0) + ms) * 1000) / 1000; }
function count(name, n) { S.stats[name] = (S.stats[name] || 0) + n; }
function aad(...parts) { return enc.encode(parts.join('\u001f')); }
function paddedSize(len, buckets) { const need = len + 1; for (const b of buckets) if (need <= b) return b; const l = buckets[buckets.length - 1]; return Math.ceil(need / l) * l; }
function pad(plain, buckets) { const p = new Uint8Array(paddedSize(plain.length, buckets)); p.set(plain); p[plain.length] = 0x80; return p; }
function unpaddedLength(u8) { let i = u8.length - 1; while (i >= 0 && u8[i] === 0) i--; if (i < 0 || u8[i] !== 0x80) throw new Error('bad padding'); return i; }
function req(r) { return new Promise((res, rej) => { r.onsuccess = () => res(r.result); r.onerror = () => rej(r.error); }); }
function done(tx) { return new Promise((res, rej) => { tx.oncomplete = () => res(); tx.onerror = () => rej(tx.error); tx.onabort = () => rej(tx.error || new Error('aborted')); }); }
function split(staged, lens) { const out = []; let o = 0; for (const n of lens) { out.push(staged.subarray(o, o + n)); o += n; } return out; }
function concat(...parts) { const b = new Uint8Array(parts.reduce((a, p) => a + p.length, 0)); let o = 0; for (const p of parts) { b.set(p, o); o += p.length; } return b; }
const nums = (csv) => csv ? csv.split(',').map(Number) : [];
const strs = (s) => s ? s.split('\n') : [];
const withoutNewline = (line) => line.subarray(0, line.length - 1);

export function now() { return performance.now(); }
export function mark(name) { performance.mark(name); }
export function stats() { return JSON.stringify(S.stats); }
export function query(name) { return new URLSearchParams(location.search).get(name) || ''; }

export async function initKey(seedLabel, keyId, accountId, treeId) {
  const raw = await crypto.subtle.digest('SHA-256', enc.encode('thoughttree-spike-1 test key|' + seedLabel));
  S.key = await crypto.subtle.importKey('raw', raw, { name: 'AES-GCM' }, false, ['encrypt', 'decrypt']);
  S.keyId = keyId; S.accountId = accountId; S.treeId = treeId;
}

// ---- Database ----
const STORES = ['meta', 'keys', 'L1', 'L3e', 'L3c', 'Ee', 'Ec', 'Pe', 'Pc', 'syncEvents', 'syncBlobs', 'syncBlocks'];
function openDb() {
  return new Promise((resolve, reject) => {
    const r = indexedDB.open(DB_NAME, DB_VERSION);
    r.onupgradeneeded = () => { for (const s of STORES) r.result.createObjectStore(s); };
    r.onsuccess = () => resolve(r.result);
    r.onerror = () => reject(r.error);
    r.onblocked = () => reject(new Error('open blocked'));
  });
}
export async function open() { const t = performance.now(); S.db ||= await openDb(); stat('openMs', performance.now() - t); }
export async function resetAll() {
  if (S.db) { S.db.close(); S.db = null; }
  await new Promise((resolve, reject) => { const r = indexedDB.deleteDatabase(DB_NAME); r.onsuccess = () => resolve(); r.onerror = () => reject(r.error); r.onblocked = () => resolve(); });
}
export async function getMeta(key) { const v = await req(S.db.transaction('meta').objectStore('meta').get(key)); return v == null ? '' : JSON.stringify(v); }
export async function putMeta(key, json) { const tx = S.db.transaction('meta', 'readwrite'); tx.objectStore('meta').put(JSON.parse(json), key); await done(tx); }

// ---- AES-GCM ----
const nonce = () => crypto.getRandomValues(new Uint8Array(12));
async function encryptEnvelope(kind, id, padded) {
  const iv = nonce();
  const ct = await crypto.subtle.encrypt({ name: 'AES-GCM', iv, additionalData: aad(LABEL[kind], '1', S.keyId, id, S.accountId) }, S.key, padded);
  return { iv, ct: new Uint8Array(ct) };
}
const blockAad = (kind, store, first, last) => aad(LABEL[kind], S.treeId, S.accountId, S.keyId, `${first}-${last}`, store + '/1');
const kindOf = (store) => CONTENT_STORES.has(store) ? 'cblock' : 'block';
async function encryptBlock(store, first, last, plain) {
  const iv = nonce();
  const ct = await crypto.subtle.encrypt({ name: 'AES-GCM', iv, additionalData: blockAad(kindOf(store), store, first, last) }, S.key, pad(plain, BLOCK_PAD));
  return { first, last, iv, ct: new Uint8Array(ct) };
}
async function decryptBlock(store, rec) {
  const p = new Uint8Array(await crypto.subtle.decrypt({ name: 'AES-GCM', iv: rec.iv, additionalData: blockAad(kindOf(store), store, rec.first, rec.last) }, S.key, rec.ct));
  return p.subarray(0, unpaddedLength(p));
}

// ---- Device keys and signatures ----
async function probeAlgorithm(name) {
  try {
    const pair = await crypto.subtle.generateKey(ALGORITHMS[name].generate, false, ['sign', 'verify']);
    const sig = await crypto.subtle.sign(ALGORITHMS[name].sign, pair.privateKey, enc.encode('probe'));
    return { supported: sig.byteLength === 64, signatureBytes: sig.byteLength };
  } catch (err) { return { supported: false, error: `${err.name}: ${err.message}` }; }
}

// Generates `deviceCount` non-extractable key pairs per supported algorithm and keeps them in IndexedDB; the raw
// public key is what a device would publish in the tree (device.joined).
export async function setupKeys(deviceCount) {
  const support = {};
  const t = performance.now();
  for (const name of Object.keys(ALGORITHMS)) {
    support[name] = await probeAlgorithm(name);
    if (!support[name].supported) continue;
    const pairs = [];
    for (let i = 0; i < deviceCount; i++) {
      const pair = await crypto.subtle.generateKey(ALGORITHMS[name].generate, false, ['sign', 'verify']);
      pairs.push({ privateKey: pair.privateKey, publicRaw: new Uint8Array(await crypto.subtle.exportKey('raw', pair.publicKey)) });
    }
    support[name].publicKeyBytes = pairs[0].publicRaw.length;
    const tx = S.db.transaction('keys', 'readwrite');
    pairs.forEach((p, i) => tx.objectStore('keys').put(p, `${name}/${i}`));
    await done(tx);
    S.privateKeys[name] = pairs.map(p => p.privateKey);
  }
  stat('setupKeysMs', performance.now() - t);
  S.support = support;
  const tx = S.db.transaction('meta', 'readwrite'); tx.objectStore('meta').put(support, 'support'); await done(tx);
  return JSON.stringify(support);
}
async function support() { return S.support ||= await req(S.db.transaction('meta').objectStore('meta').get('support')); }
export async function supportJson() { return JSON.stringify(await support()); }

async function storedPairs(name) {
  const os = S.db.transaction('keys').objectStore('keys');
  const range = IDBKeyRange.bound(`${name}/`, `${name}/￿`);
  return req(os.getAll(range));
}
// Imports the published raw public keys, as a device does from the tree's device.joined events.
function publicKeys(name) {
  return S.publicKeys[name] ||= (async () => {
    const t = performance.now();
    const pairs = await storedPairs(name);
    const keys = await Promise.all(pairs.map(p => crypto.subtle.importKey('raw', p.publicRaw, ALGORITHMS[name].import, false, ['verify'])));
    stat('importPublicKeysMs', performance.now() - t);
    return keys;
  })();
}
async function privateKeys(name) { return S.privateKeys[name] ||= (await storedPairs(name)).map(p => p.privateKey); }
const sign = (name, key, message) => crypto.subtle.sign(ALGORITHMS[name].sign, key, message).then(s => new Uint8Array(s));

async function signedBlock(name, lines, lens, devices) {
  const keys = await privateKeys(name);
  const parts = split(lines, lens);
  const sigs = await Promise.all(parts.map((line, i) => sign(name, keys[devices[i]], withoutNewline(line))));
  const header = new Uint8Array(4 + parts.length * ENTRY);
  const view = new DataView(header.buffer);
  view.setUint32(0, parts.length, true);
  parts.forEach((line, i) => { const o = 4 + i * ENTRY; view.setUint8(o, devices[i]); view.setUint32(o + 1, line.length, true); header.set(sigs[i], o + 5); });
  return concat(header, lines);
}

// Checks every line of a signed block against its device's public key; returns the lines (the unsigned block's
// bytes, a view, no copy) and the number of lines whose signature failed.
async function verifyBlock(name, plain, check) {
  const view = new DataView(plain.buffer, plain.byteOffset, plain.byteLength);
  const n = view.getUint32(0, true);
  const linesStart = 4 + n * ENTRY;
  const lines = plain.subarray(linesStart);
  if (!check) return { lines, failed: 0, checked: 0 };
  const keys = await publicKeys(name);
  const checks = new Array(n);
  let offset = linesStart;
  for (let i = 0; i < n; i++) {
    const o = 4 + i * ENTRY;
    const len = view.getUint32(o + 1, true);
    checks[i] = crypto.subtle.verify(ALGORITHMS[name].sign, keys[view.getUint8(o)], plain.subarray(o + 5, o + 69), plain.subarray(offset, offset + len - 1));
    offset += len;
  }
  const results = await Promise.all(checks);
  return { lines, failed: results.filter(ok => !ok).length, checked: n };
}

// ---- Staging: .NET hands over byte buffers by slot name ----
export function stage(slot, span) { S.staged[slot] = span.slice(); }
export function bufferLength(i) { return S.bufs[i] ? S.bufs[i].length : 0; }
export function takeBuffer(i, span) { span.set(S.bufs[i]); S.bufs[i] = null; }

// ---- Setup: one block of 1,000 events into every layout ----
// Slots: l1 (spike 1 lines), e (event lines without text), c (content lines). Lengths include the newline;
// devices name the writing device of each line by index.
const sizes = {};
function addSize(name, plain, stored, lines) { const s = sizes[name] ||= { blocks: 0, lines: 0, plainBytes: 0, storedBytes: 0 }; s.blocks++; s.lines += lines; s.plainBytes += plain; s.storedBytes += stored; }
export function setupSizes() { return JSON.stringify(sizes); }

export async function setupBlock(block, firstSeq, lastSeq, eventLens, contentLens, eventDevices, contentDevices) {
  const sup = await support();
  const eLens = nums(eventLens), cLens = nums(contentLens), eDev = nums(eventDevices), cDev = nums(contentDevices);
  const plains = { L1: [S.staged.l1, eLens.length], L3e: [S.staged.e, eLens.length], L3c: [S.staged.c, cLens.length] };
  let t = performance.now();
  for (const name of Object.keys(ALGORITHMS)) {
    if (!sup[name].supported) continue;
    const [es, cs] = SIGNED_STORES[name];
    plains[es] = [await signedBlock(name, S.staged.e, eLens, eDev), eLens.length];
    plains[cs] = [await signedBlock(name, S.staged.c, cLens, cDev), cLens.length];
    count(`setupSigned.${name}`, eLens.length + cLens.length);
  }
  stat('setupSignMs', performance.now() - t);
  t = performance.now();
  const recs = Object.fromEntries(await Promise.all(Object.entries(plains).map(async ([store, [plain]]) => [store, await encryptBlock(store, firstSeq, lastSeq, plain)])));
  stat('setupEncryptMs', performance.now() - t);
  for (const [store, [plain, lines]] of Object.entries(plains)) addSize(store, plain.length, recs[store].ct.length + 12, lines);
  t = performance.now();
  const tx = S.db.transaction(Object.keys(recs), 'readwrite');
  for (const [store, rec] of Object.entries(recs)) tx.objectStore(store).put(rec, block);
  await done(tx);
  stat('setupWriteMs', performance.now() - t);
  S.staged = {};
}

// ---- Replay from blocks ----
// Reads `count` blocks from `from` of each named store in one transaction, decrypts them (one Web Crypto call per
// block, in parallel), checks the signatures of signed stores when `check` is set (one call per line, in parallel),
// and joins each store's lines into one buffer (buffer i = store i).
export async function readBlocks(storesCsv, from, blockCount, check) {
  const stores = storesCsv.split(',');
  let t = performance.now();
  const tx = S.db.transaction(stores);
  const range = IDBKeyRange.bound(from, from + blockCount - 1);
  const recs = await Promise.all(stores.map(s => req(tx.objectStore(s).getAll(range))));
  stat('readMs', performance.now() - t);
  if (recs[0].length === 0) { S.bufs = stores.map(() => new Uint8Array(0)); return 0; }
  t = performance.now();
  const plains = await Promise.all(stores.map((s, i) => Promise.all(recs[i].map(r => decryptBlock(s, r)))));
  stat('decryptMs', performance.now() - t);
  t = performance.now();
  const lineLists = await Promise.all(stores.map((s, i) => {
    const name = ALGORITHM_OF_STORE[s];
    if (!name) return plains[i];
    return Promise.all(plains[i].map(p => verifyBlock(name, p, check))).then(list => {
      for (const v of list) { count('signaturesChecked', v.checked); count('signaturesFailed', v.failed); }
      return list.map(v => v.lines);
    });
  }));
  stat(check ? 'verifyMs' : 'headerMs', performance.now() - t);
  t = performance.now();
  S.bufs = lineLists.map(list => concat(...list));
  stat('joinMs', performance.now() - t);
  return recs[0].length;
}

// ---- Capability check (1): Web Crypto support with a non-extractable private key ----
// Runs on a page load after the setup, so the key pairs read back from IndexedDB have survived a reload.
export async function capability() {
  const out = {};
  const message = enc.encode('{"id":"080b131c-0001-4000-8000-000000000001","event":{"type":"item.moved"}}');
  for (const name of Object.keys(ALGORITHMS)) {
    const r = out[name] = {};
    const alg = ALGORITHMS[name];
    try {
      let t = performance.now();
      const fresh = await crypto.subtle.generateKey(alg.generate, false, ['sign', 'verify']);
      r.generateMs = performance.now() - t;
      r.privateExtractable = fresh.privateKey.extractable;
      r.publicExtractable = fresh.publicKey.extractable;
      r.privateExportRefused = {};
      for (const format of ['pkcs8', 'jwk']) {
        try { await crypto.subtle.exportKey(format, fresh.privateKey); r.privateExportRefused[format] = false; } catch (err) { r.privateExportRefused[format] = err.name; }
      }
      r.publicKeyBytes = (await crypto.subtle.exportKey('raw', fresh.publicKey)).byteLength;
      const stored = await storedPairs(name);
      r.storedPairs = stored.length;
      if (stored.length) {
        const pub = await crypto.subtle.importKey('raw', stored[0].publicRaw, alg.import, false, ['verify']);
        const sig = await crypto.subtle.sign(alg.sign, stored[0].privateKey, message);
        r.storedKeyExtractable = stored[0].privateKey.extractable;
        r.signatureBytes = sig.byteLength;
        r.storedKeySignsAfterReload = await crypto.subtle.verify(alg.sign, pub, sig, message);
        const tampered = message.slice(); tampered[10] ^= 1;
        r.tamperedRejected = !(await crypto.subtle.verify(alg.sign, pub, sig, tampered));
        const messages = Array.from({ length: 1000 }, (_, i) => enc.encode(`{"id":"${i}","event":{"type":"item.moved","data":{"itemId":"${'x'.repeat(300)}"}}}`));
        t = performance.now();
        const sigs = [];
        for (const m of messages) sigs.push(await crypto.subtle.sign(alg.sign, stored[0].privateKey, m));
        r.signUsPerOp = (performance.now() - t) * 1000 / messages.length;
        t = performance.now();
        for (let i = 0; i < messages.length; i++) await crypto.subtle.verify(alg.sign, pub, sigs[i], messages[i]);
        r.verifyUsPerOp = (performance.now() - t) * 1000 / messages.length;
        t = performance.now();
        const all = await Promise.all(messages.map((m, i) => crypto.subtle.verify(alg.sign, pub, sigs[i], m)));
        r.verifyParallelUsPerOp = (performance.now() - t) * 1000 / messages.length;
        r.allVerified = all.every(Boolean);
      }
      r.supported = r.privateExtractable === false && r.storedKeySignsAfterReload === true && r.tamperedRejected === true;
    } catch (err) { r.supported = false; r.error = `${err.name}: ${err.message}`; }
  }
  return JSON.stringify(out);
}

// ---- Case (3): signing a sync batch of 1,000 events ----
// Slots: events (payload wrappers), blobs (content payloads), e and c (block lines). Each envelope payload is
// signed by device 0 (message: label, event or blob id and payload), the signature put in front of the payload
// inside the encryption, then padded (ADR-087) and encrypted; envelopes are stored in one transaction (the
// acknowledgement), the blocks follow in their own. Afterwards, untimed for "saved", the receiving side's check:
// every signature of the batch verified against the device's public key.
export async function syncWrite(variant, firstSeq, eventIdsJoined, blobIdsJoined, eventLens, blobLens, eventLineLens, contentLineLens) {
  const ids = strs(eventIdsJoined), blobIds = strs(blobIdsJoined);
  const events = split(S.staged.events, nums(eventLens)), blobs = split(S.staged.blobs, nums(blobLens));
  const signed = variant !== 'none';
  const r = { events: ids.length, blobs: blobIds.length, wireBytes: 0, paddedBytes: 0, crossedBucket: 0 };
  const messageOf = (kind, id, payload) => concat(enc.encode(LABEL[kind === 'event' ? 'signEvent' : 'signBlob'] + '\u001f' + S.treeId + '\u001f' + id + '\u001f'), payload);
  let t = performance.now();
  let eventSigs = [], blobSigs = [];
  if (signed) {
    const key = (await privateKeys(variant))[0];
    [eventSigs, blobSigs] = await Promise.all([
      Promise.all(events.map((p, i) => sign(variant, key, messageOf('event', ids[i], p)))),
      Promise.all(blobs.map((p, i) => sign(variant, key, messageOf('blob', blobIds[i], p))))]);
  }
  r.signMs = performance.now() - t;
  t = performance.now();
  const encAll = (kind, idList, parts, sigs, buckets) => Promise.all(parts.map(async (p, i) => {
    const plain = signed ? concat(sigs[i], p) : p;
    const padded = pad(plain, buckets); r.paddedBytes += padded.length;
    if (padded.length > paddedSize(p.length, buckets)) r.crossedBucket++;
    const { iv, ct } = await encryptEnvelope(kind, idList[i], padded);
    r.wireBytes += ct.length + iv.length + idList[i].length + S.keyId.length + 1;
    return { id: idList[i], rec: { v: 1, keyId: S.keyId, nonce: iv, payload: ct } };
  }));
  const [eventRecs, blobRecs] = await Promise.all([encAll('event', ids, events, eventSigs, BUCKETS), encAll('blob', blobIds, blobs, blobSigs, BLOB_BUCKETS)]);
  r.encryptMs = performance.now() - t;
  t = performance.now();
  const tx = S.db.transaction(['syncEvents', 'syncBlobs'], 'readwrite');
  for (const e of eventRecs) tx.objectStore('syncEvents').put(e.rec, e.id);
  for (const b of blobRecs) tx.objectStore('syncBlobs').put(b.rec, b.id);
  await done(tx);
  r.storeMs = performance.now() - t;
  t = performance.now();
  const lastSeq = firstSeq + ids.length - 1;
  // A signed block keeps the envelopes' signatures in its header; they are not re-checked here.
  const header = (lens, sigs) => {
    if (!signed) return new Uint8Array(0);
    const h = new Uint8Array(4 + lens.length * ENTRY); const v = new DataView(h.buffer); v.setUint32(0, lens.length, true);
    lens.forEach((len, i) => { const o = 4 + i * ENTRY; v.setUint32(o + 1, len, true); h.set(sigs[i], o + 5); });
    return h;
  };
  const [eb, cb] = await Promise.all([
    encryptBlock(signed ? 'Ee' : 'L3e', firstSeq, lastSeq, concat(header(nums(eventLineLens), eventSigs), S.staged.e)),
    encryptBlock(signed ? 'Ec' : 'L3c', firstSeq, lastSeq, concat(header(nums(contentLineLens), blobSigs), S.staged.c))]);
  const btx = S.db.transaction('syncBlocks', 'readwrite');
  btx.objectStore('syncBlocks').put(eb, 'e'); btx.objectStore('syncBlocks').put(cb, 'c');
  await done(btx);
  r.blockMs = performance.now() - t;
  if (signed) {
    const key = (await publicKeys(variant))[0];
    t = performance.now();
    const checks = await Promise.all([
      ...events.map((p, i) => crypto.subtle.verify(ALGORITHMS[variant].sign, key, eventSigs[i], messageOf('event', ids[i], p))),
      ...blobs.map((p, i) => crypto.subtle.verify(ALGORITHMS[variant].sign, key, blobSigs[i], messageOf('blob', blobIds[i], p)))]);
    r.receiveVerifyMs = performance.now() - t;
    r.receiveVerified = checks.every(Boolean);
  }
  S.staged = {};
  const ctx = S.db.transaction(['syncEvents', 'syncBlobs', 'syncBlocks'], 'readwrite');
  for (const s of ['syncEvents', 'syncBlobs', 'syncBlocks']) ctx.objectStore(s).clear();
  await done(ctx);
  return JSON.stringify(r);
}

// ---- Environment and results ----
export async function storageEstimate() {
  const e = navigator.storage && navigator.storage.estimate ? await navigator.storage.estimate() : {};
  return JSON.stringify({ usage: e.usage ?? null, quota: e.quota ?? null, usageDetails: e.usageDetails ?? null });
}
export function environment() {
  return JSON.stringify({ userAgent: navigator.userAgent, deviceMemory: navigator.deviceMemory ?? null, hardwareConcurrency: navigator.hardwareConcurrency ?? null, serviceWorkerAvailable: 'serviceWorker' in navigator });
}
export function memory() {
  const m = performance.memory ? { jsHeapUsed: performance.memory.usedJSHeapSize } : {};
  try { const rt = globalThis.getDotnetRuntime && globalThis.getDotnetRuntime(0); if (rt && rt.Module && rt.Module.HEAPU8) m.wasmMemory = rt.Module.HEAPU8.length; } catch { }
  return JSON.stringify(m);
}
export function report(json) { window.spikeResult = JSON.parse(json); window.spikeDone = true; }
export async function deviceHandOff(json) {
  const p = new URLSearchParams(location.search);
  await saveRun(p.get('run'), JSON.parse(json));
  const back = p.get('back');
  if (back && new URL(back, location.href).origin === location.origin) setTimeout(() => location.replace(back), 300);
}
export function download(json, name) {
  const a = document.createElement('a');
  a.href = URL.createObjectURL(new Blob([json], { type: 'application/json' }));
  a.download = name; a.click();
}
