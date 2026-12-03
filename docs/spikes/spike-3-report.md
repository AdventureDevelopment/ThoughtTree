# Spike 3 report: signed events

Brief: next-work item "Spike 3: signed events" (owner, 2026-11-28), for the open decision "Identity and signed events" in `docs/architecture.md` section 9: measure (1) Web Crypto support for Ed25519 and ECDSA P-256 with a non-extractable private key, (2) replay of 100,000 events with a signature check per event and per content blob against spike 1's baseline, (3) signing a sync batch of 1,000 events, (4) the pairing code with a single-use, expiring vouching token against the QR size of ADR-087. Code: `spikes/spike-3/` (disposable, outside `src/` and the gate). Raw results: `docs/spikes/spike-3/data/results/`.

**Status, 2026-12-02.** Desktop measured by the agent in headless Chromium 158, AOT (the release build), 10 rounds, plus CPU throttling 4x as phone fallback, 5 rounds (2026-11-30). Phone and tablet measured by the owner through the on-device runner, AOT, 3 rounds each (2026-12-02): the Fairphone 5 (Android 15) in Chrome 158 and Firefox 159, and a Samsung tablet in Chrome 158 and Firefox 160. Chrome reports Android 10 in its reduced user agent, and Firefox on the tablet sent a desktop user agent, so its result file records the operating system as "unknown". Safari (a borrowed iPhone or iPad, section 5) is not measured yet. This report recommends; the owner decides.

## 1. Results against the four questions

- **(1) Support (desktop Chromium 158):** Ed25519 and ECDSA P-256 both work with a non-extractable private key: export as pkcs8 and jwk is refused (`InvalidAccessError`), a key pair kept in IndexedDB signs after a reload, a changed message is rejected. Public key 32 B (Ed25519) against 65 B (P-256, raw uncompressed, the only raw form Web Crypto exports); signature 64 B for both. Ed25519 is faster: signing 34 against 48 µs, checking 65 against 87 µs (medians of 10 runs; 4x throttled 157 against 236 µs and 270 against 419 µs). **On the phone and the tablet**, in Chrome and Firefox, both algorithms pass every step of the capability case, with the same key and signature sizes. In Chrome, Ed25519 checks a signature in 82 to 91 µs against 177 to 200 µs for P-256 and signs in 73 to 74 against 105 to 112 µs. Firefox is slower one by one (checking 162 to 319 µs against 347 to 372 µs, signing 195 to 326 µs against 221 to 308 µs) but gains from starting checks at once (60 to 93 µs against 142 to 178 µs), which Chrome does not. Safari is unmeasured, so whether Ed25519 is usable on every owner device is still open.
- **(2) Replay with a check per event and per blob:** 172,496 checks (100,000 events, 72,496 blobs) make the replay on the desktop 8 to 11 times as long as layout (3) unsigned (ADR-091) and 9.5 to 12 times as long as spike 1's format: Ed25519 12.8 s, P-256 16.5 s, against 1.56 s and 1.34 s. The checks alone take 11.2 s and 15.0 s, one Web Crypto call each; starting them all at once is barely faster than one after another (section 2, table 1). At 4x throttling: 57 s and 75 s against 6.85 s unsigned. On the phone and the tablet, Ed25519 takes 12.6 to 17.8 s (4 to 7 times as long as layout (3) unsigned) and P-256 26.8 to 36.7 s (8.5 to 14.5 times), against 2.53 to 3.64 s unsigned; the checks alone take 9.3 to 15.1 s and 23.4 to 33.8 s, less in Firefox than in Chrome. **Checking every signature at each start misses the replay target of 10 s (row "Local storage engine", `docs/architecture.md` section 9) on every device measured, the desktop included.** Unlike decryption, the checks cannot be batched into blocks (ADR-073 asks to batch Web Crypto calls during replay): each signature costs one Web Crypto call. Checked once on arrival, the signatures stay in the envelopes and the blocks stay as without signatures (owner, 2026-11-30, card A of `docs/reviews/2026-11-30-spike-3-docs.md`), so the replay costs what layout (3) unsigned costs. The spike measured blocks that carry the signatures, unchecked: 1.47 s, within the spread of the unsigned replay (−6 %, at 4x −2 %: noise); on the phone and the tablet +1 to +3 %, and +10 % in Firefox on the tablet, whose unsigned rounds spread from 3.5 to 4.3 s. Two rounds of Firefox on the tablet are outliers: one Ed25519 replay of 38.1 s (the other two 15.7 and 16.5 s) and one replay of spike 1's format of 6.7 s (the other two 3.4 and 3.7 s); the medians in section 2 leave them out, the p95 shows them.
- **(3) Signing a sync batch of 1,000 events (725 blobs):** saving the batch takes 247 ms with Ed25519 and 264 ms with P-256, against 174 ms unsigned (+42 %, +51 %); the signing itself 65 and 88 ms. The receiving device checks the batch's 1,725 signatures in 118 ms (Ed25519) and 153 ms (P-256). At 4x throttling: saved 605 and 725 ms against 356 ms (+70 %, +104 %), checked on arrival in 0.50 and 0.69 s. On the phone and the tablet the receiving device checks the batch in 106 to 185 ms (Ed25519) and 247 to 374 ms (P-256); the signing itself takes 135 to 148 ms and 165 to 211 ms. Saving grows by +32 to +38 % (Ed25519) and +48 to +59 % (P-256) in Chrome and by +21 and +24 % in Firefox on the phone; Firefox on the tablet saved the unsigned batch slower than the signed ones (1.12 s against 1.02 and 1.11 s), so its run shows no cost of signing beyond its own spread. The batch grows by 3 % on the wire, because 52 of 1,725 envelopes move up a padding bucket.
- **(4) Pairing code with a vouching token:** the largest code of ADR-087 (354 B) fits QR version 15 at level M in base32. A token of 20 B (16 B id, 4 B expiry) keeps version 15; a token that proves itself (id, expiry and the vouching device's signature, 84 to 100 B) needs version 16 to 17 (section 3). With option C of the key handover (no tree key in the code), the self-proving token without a device id fits version 16 in base32 and version 15 in byte mode.

## 2. Measured (generated)

Generated by `node spikes/spike-3/harness/summarise.mjs` from the result files. Replay times run from the start of reading the blocks to the tree on screen, with the app already started; checksums of every replay matched spike 1's reference projection, and no signature check failed.

<!-- results:start -->
**(1) Web Crypto support** (capability case: a key pair generated non-extractable, the private key's export refused as pkcs8 and jwk, a key pair kept in IndexedDB signs after a reload and its signature verifies, a changed message is rejected). Time per operation, median over the runs: 1,000 operations one after another, and 1,000 verifications started at once.

| Configuration | Algorithm | Supported | Public key | Signature | Sign, one by one | Verify, one by one | Verify, 1,000 at once |
| --- | --- | --- | --- | --- | --- | --- | --- |
| desktop, chromium 158, aot | Ed25519 | yes | 32 B | 64 B | 34 µs | 65 µs | 61 µs |
| desktop, chromium 158, aot | ECDSA P-256 | yes | 65 B | 64 B | 48 µs | 87 µs | 81 µs |
| Fairphone 5 (phone, on-device runner, no adb), chrome 158, aot | Ed25519 | yes | 32 B | 64 B | 74 µs | 82 µs | 76 µs |
| Fairphone 5 (phone, on-device runner, no adb), chrome 158, aot | ECDSA P-256 | yes | 65 B | 64 B | 105 µs | 177 µs | 172 µs |
| Fairphone 5 (phone, on-device runner, no adb), firefox 159, aot | Ed25519 | yes | 32 B | 64 B | 326 µs | 162 µs | 60 µs |
| Fairphone 5 (phone, on-device runner, no adb), firefox 159, aot | ECDSA P-256 | yes | 65 B | 64 B | 308 µs | 372 µs | 142 µs |
| Samsung tablet (tablet, on-device runner, no adb), chrome 158, aot | Ed25519 | yes | 32 B | 64 B | 73 µs | 91 µs | 85 µs |
| Samsung tablet (tablet, on-device runner, no adb), chrome 158, aot | ECDSA P-256 | yes | 65 B | 64 B | 112 µs | 200 µs | 194 µs |
| Samsung Tablet (tablet, on-device runner, no adb), firefox 160, aot | Ed25519 | yes | 32 B | 64 B | 195 µs | 319 µs | 93 µs |
| Samsung Tablet (tablet, on-device runner, no adb), firefox 160, aot | ECDSA P-256 | yes | 65 B | 64 B | 221 µs | 347 µs | 178 µs |
| desktop, CPU throttled 4x¹, chromium 158, aot | Ed25519 | yes | 32 B | 64 B | 157 µs | 270 µs | 263 µs |
| desktop, CPU throttled 4x¹, chromium 158, aot | ECDSA P-256 | yes | 65 B | 64 B | 236 µs | 419 µs | 386 µs |

**(2) Replay of 100,000 events** (72,496 content blobs). Median (p95) from start of reading to the tree on screen. Change in bold: against spike 2's layout (3) unsigned; after the slash, and in the column of layout (3) unsigned: against spike 1's format.

| Configuration | Runs | Spike 1 format | Layout (3) unsigned | Ed25519, every signature checked | P-256, every signature checked | Signed, not checked (checked on arrival) |
| --- | --- | --- | --- | --- | --- | --- |
| desktop, chromium 158, aot | 10 | 1.34 s (1.53 s) | 1.56 s (1.64 s), +16 % | 12.78 s (14.35 s), **+719 %** / +850 % | 16.47 s (17.68 s), **+956 %** / +1125 % | 1.47 s (1.72 s), **-6 %** / +10 % |
| Fairphone 5 (phone, on-device runner, no adb), chrome 158, aot | 3 | 2.38 s (2.41 s) | 2.53 s (2.56 s), +6 % | 17.76 s (17.82 s), **+603 %** / +645 % | 36.73 s (36.77 s), **+1353 %** / +1441 % | 2.56 s (2.59 s), **+1 %** / +7 % |
| Fairphone 5 (phone, on-device runner, no adb), firefox 159, aot | 3 | 3.11 s (3.73 s) | 3.15 s (3.16 s), +2 % | 12.60 s (12.63 s), **+299 %** / +306 % | 26.80 s (26.97 s), **+750 %** / +763 % | 3.25 s (3.28 s), **+3 %** / +5 % |
| Samsung tablet (tablet, on-device runner, no adb), chrome 158, aot | 3 | 2.35 s (2.51 s) | 2.61 s (2.78 s), +11 % | 17.82 s (17.85 s), **+583 %** / +659 % | 36.49 s (36.63 s), **+1299 %** / +1454 % | 2.64 s (2.66 s), **+1 %** / +13 % |
| Samsung Tablet (tablet, on-device runner, no adb), firefox 160, aot | 3 | 3.73 s (6.74 s) | 3.64 s (4.34 s), -3 % | 16.54 s (38.10 s), **+355 %** / +343 % | 33.38 s (33.86 s), **+817 %** / +794 % | 4.01 s (4.18 s), **+10 %** / +7 % |
| desktop, CPU throttled 4x¹, chromium 158, aot | 5 | 6.34 s (6.74 s) | 6.85 s (7.01 s), +8 % | 57.29 s (58.72 s), **+736 %** / +803 % | 74.82 s (79.70 s), **+992 %** / +1079 % | 6.71 s (7.19 s), **-2 %** / +6 % |

**Where the replay time goes** (medians; JavaScript: IndexedDB read, AES-GCM decryption, signature checks; .NET: JSON parsing, join and apply).

| Configuration | Case | Read | Decrypt | Signature checks | Parse | Join and apply |
| --- | --- | --- | --- | --- | --- | --- |
| desktop, chromium 158, aot | replay1 | 157 ms | 53 ms | – | 923 ms | 125 ms |
| desktop, chromium 158, aot | replay3 | 168 ms | 56 ms | – | 1.03 s | 180 ms |
| desktop, chromium 158, aot | replay3-ed25519 | 225 ms | 74 ms | 11.20 s (172,496, 0 failed) | 938 ms | 167 ms |
| desktop, chromium 158, aot | replay3-p256 | 217 ms | 70 ms | 14.99 s (172,496, 0 failed) | 939 ms | 172 ms |
| desktop, chromium 158, aot | replay3-unchecked | 180 ms | 64 ms | – | 968 ms | 167 ms |
| Fairphone 5 (phone, on-device runner, no adb), chrome 158, aot | replay1 | 320 ms | 91 ms | – | 1.70 s | 160 ms |
| Fairphone 5 (phone, on-device runner, no adb), chrome 158, aot | replay3 | 344 ms | 83 ms | – | 1.73 s | 244 ms |
| Fairphone 5 (phone, on-device runner, no adb), chrome 158, aot | replay3-ed25519 | 477 ms | 103 ms | 14.79 s (172,496, 0 failed) | 1.92 s | 270 ms |
| Fairphone 5 (phone, on-device runner, no adb), chrome 158, aot | replay3-p256 | 510 ms | 111 ms | 33.79 s (172,496, 0 failed) | 1.91 s | 272 ms |
| Fairphone 5 (phone, on-device runner, no adb), chrome 158, aot | replay3-unchecked | 377 ms | 100 ms | – | 1.73 s | 241 ms |
| Fairphone 5 (phone, on-device runner, no adb), firefox 159, aot | replay1 | 393 ms | 78 ms | – | 2.32 s | 219 ms |
| Fairphone 5 (phone, on-device runner, no adb), firefox 159, aot | replay3 | 325 ms | 75 ms | – | 2.32 s | 305 ms |
| Fairphone 5 (phone, on-device runner, no adb), firefox 159, aot | replay3-ed25519 | 513 ms | 107 ms | 9.34 s (172,496, 0 failed) | 2.18 s | 290 ms |
| Fairphone 5 (phone, on-device runner, no adb), firefox 159, aot | replay3-p256 | 536 ms | 114 ms | 23.42 s (172,496, 0 failed) | 2.25 s | 296 ms |
| Fairphone 5 (phone, on-device runner, no adb), firefox 159, aot | replay3-unchecked | 410 ms | 99 ms | – | 2.32 s | 298 ms |
| Samsung tablet (tablet, on-device runner, no adb), chrome 158, aot | replay1 | 319 ms | 76 ms | – | 1.69 s | 176 ms |
| Samsung tablet (tablet, on-device runner, no adb), chrome 158, aot | replay3 | 401 ms | 86 ms | – | 1.76 s | 251 ms |
| Samsung tablet (tablet, on-device runner, no adb), chrome 158, aot | replay3-ed25519 | 426 ms | 107 ms | 15.08 s (172,496, 0 failed) | 1.76 s | 259 ms |
| Samsung tablet (tablet, on-device runner, no adb), chrome 158, aot | replay3-p256 | 447 ms | 107 ms | 33.78 s (172,496, 0 failed) | 1.77 s | 258 ms |
| Samsung tablet (tablet, on-device runner, no adb), chrome 158, aot | replay3-unchecked | 411 ms | 103 ms | – | 1.76 s | 260 ms |
| Samsung Tablet (tablet, on-device runner, no adb), firefox 160, aot | replay1 | 767 ms | 98 ms | – | 2.48 s | 271 ms |
| Samsung Tablet (tablet, on-device runner, no adb), firefox 160, aot | replay3 | 603 ms | 103 ms | – | 2.42 s | 374 ms |
| Samsung Tablet (tablet, on-device runner, no adb), firefox 160, aot | replay3-ed25519 | 685 ms | 117 ms | 12.15 s (172,496, 0 failed) | 3.09 s | 347 ms |
| Samsung Tablet (tablet, on-device runner, no adb), firefox 160, aot | replay3-p256 | 662 ms | 104 ms | 29.62 s (172,496, 0 failed) | 2.46 s | 355 ms |
| Samsung Tablet (tablet, on-device runner, no adb), firefox 160, aot | replay3-unchecked | 745 ms | 152 ms | – | 2.51 s | 384 ms |
| desktop, CPU throttled 4x¹, chromium 158, aot | replay1 | 565 ms | 260 ms | – | 4.43 s | 631 ms |
| desktop, CPU throttled 4x¹, chromium 158, aot | replay3 | 605 ms | 284 ms | – | 4.51 s | 903 ms |
| desktop, CPU throttled 4x¹, chromium 158, aot | replay3-ed25519 | 759 ms | 332 ms | 50.20 s (172,496, 0 failed) | 4.56 s | 915 ms |
| desktop, CPU throttled 4x¹, chromium 158, aot | replay3-p256 | 682 ms | 358 ms | 67.80 s (172,496, 0 failed) | 4.54 s | 860 ms |
| desktop, CPU throttled 4x¹, chromium 158, aot | replay3-unchecked | 674 ms | 334 ms | – | 4.30 s | 864 ms |

**(3) Signing a sync batch of 1,000 events** (725 content blobs, signed by one device). "Saved": serialise, sign, pad, encrypt and store the envelopes in one transaction (until the write counts as saved, ADR-088). "On arrival": the receiving device checks the batch's 1,725 signatures. Wire: envelope bytes a sync would send, signature as 64 bytes in front of the payload.

| Configuration | Unsigned: saved | Ed25519: sign / saved / on arrival | P-256: sign / saved / on arrival | Wire unsigned / signed | Envelopes that move up a bucket |
| --- | --- | --- | --- | --- | --- |
| desktop, chromium 158, aot | 174 ms | 65 ms / 247 ms (+42 %) / 118 ms | 88 ms / 264 ms (+51 %) / 153 ms | 931 kB / 958 kB (+3 %) | 52 of 1,725 |
| Fairphone 5 (phone, on-device runner, no adb), chrome 158, aot | 360 ms | 136 ms / 496 ms (+38 %) / 185 ms | 211 ms / 573 ms (+59 %) / 374 ms | 931 kB / 958 kB (+3 %) | 52 of 1,725 |
| Fairphone 5 (phone, on-device runner, no adb), firefox 159, aot | 638 ms | 136 ms / 775 ms (+21 %) / 106 ms | 165 ms / 791 ms (+24 %) / 247 ms | 931 kB / 958 kB (+3 %) | 52 of 1,725 |
| Samsung tablet (tablet, on-device runner, no adb), chrome 158, aot | 434 ms | 135 ms / 572 ms (+32 %) / 171 ms | 206 ms / 644 ms (+48 %) / 362 ms | 931 kB / 958 kB (+3 %) | 52 of 1,725 |
| Samsung Tablet (tablet, on-device runner, no adb), firefox 160, aot | 1.12 s | 148 ms / 1.02 s (-9 %) / 121 ms | 172 ms / 1.11 s (-1 %) / 285 ms | 931 kB / 958 kB (+3 %) | 52 of 1,725 |
| desktop, CPU throttled 4x¹, chromium 158, aot | 356 ms | 275 ms / 605 ms (+70 %) / 499 ms | 398 ms / 725 ms (+104 %) / 692 ms | 931 kB / 958 kB (+3 %) | 52 of 1,725 |

**Local blocks** (computed by the setup run: ciphertext and nonce, IndexedDB's own overhead not included). A signed block carries 69 bytes per line: device index, line length, signature.

| Layout | Event blocks | Content blocks | Total | Against layout (3) unsigned |
| --- | --- | --- | --- | --- |
| Spike 1 format | 53.6 MB | – | 53.6 MB | -7 % |
| Layout (3) unsigned | 42.6 MB | 14.7 MB | 57.3 MB | +0 % |
| Layout (3), Ed25519 | 49.3 MB | 19.7 MB | 68.9 MB | +20 % |
| Layout (3), P-256 | 49.3 MB | 19.7 MB | 68.9 MB | +20 % |

Result files: `desktop-chromium-aot.json`, `phone-fairphone5-chrome-aot.json`, `phone-fairphone5-firefox-aot.json`, `tablet-samsung-chrome-aot.json`, `tablet-samsung-firefox-aot.json`, `throttled4x-chromium-aot.json`.
<!-- results:end -->

¹ CPU throttling of desktop Chromium as phone fallback; spike 1 estimated its error at about a factor of two, without a direction. The phone and the tablet replay layout (3) unsigned 1.9 to 2.7 times as fast as the 4x run (2.53 to 3.64 s against 6.85 s, section 2, table 2). The throttling slows Web Crypto as well: a check takes about 4 times as long (section 2, table 1).

## 3. Stored size, wire bytes and the pairing code (computed)

Computed by `dotnet run --project spikes/spike-3/Sizes -c Release` (no browser) with spike 1's dataset (checksum checked) in layout (3) of spike 2, ADR-087's buckets (event payloads from 512 B, content blobs from 256 B). The signature lies inside the encryption (open decision "Identity and signed events"), so it is padded with the payload.

**Signature in each event payload and each content blob.** Event payloads without text are 372 B in the median and at most 525 B; 2.5 % of the 100,000 event payloads already need the 1 KiB bucket, 5.5 % with 64 B more; with the blobs, 4,701 of 172,496 move up (table).

| Signature inside the padded payload | Envelopes and blobs stored | Against unsigned | Payloads that move up a bucket | Sync batch on the wire | Against unsigned |
| --- | --- | --- | --- | --- | --- |
| none (unsigned) | 92.2 MB | +0.0 % | 0 of 172,496 | 931 kB | +0.0 % |
| binary, 64 B in front of the payload | 94.5 MB | +2.5 % | 4,701 of 172,496 | 958 kB | +2.9 % |
| JSON field, `,"sig":"…"` base64 (97 B) | 98.1 MB | +6.4 % | 11,927 of 172,496 | 998 kB | +7.2 % |

Blocks that carry the signatures grow by 20 % with a 69-byte entry per line (section 2, last table), envelopes and blocks together by 9 %. The blocks stay as without signatures (card A, section 4), so the check on arrival costs only the 2.5 % of the envelopes.

**Pairing code with a vouching token.** Spike 1's layout (spike 1 report, table T9; a spike assumption: version, kind, tree count, tree id, key, `KeyId`, account id, account secret, address, user id, name), largest code of ADR-087: a name of 32 code points of 4 bytes and an address of 100 ASCII characters.

| Key handover | Vouching token | Token bytes | Code bytes | Base32 characters | QR, byte mode, level M | QR, base32 alphanumeric, level M | Who can check single use |
| --- | --- | --- | --- | --- | --- | --- | --- |
| tree key in the code (today; also option D: a one-time key of 32 B instead) | none (as ADR-087) | 0 | 354 | 567 | v14 | v15 | - |
| tree key in the code (today; also option D: a one-time key of 32 B instead) | token id 16 + expiry 4, announced in a signed event by the vouching device | 20 | 374 | 599 | v15 | v15 | every device, once the announcing event has arrived |
| tree key in the code (today; also option D: a one-time key of 32 B instead) | token id 16 + expiry 4 + vouching device id 16 + its signature 64 | 100 | 454 | 727 | v17 | v17 | every device, from the code's bytes in device.joined |
| tree key in the code (today; also option D: a one-time key of 32 B instead) | token id 16 + expiry 4 + signature 64, the vouching device found by trying each device key of the tree | 84 | 438 | 701 | v16 | v17 | every device, from the code's bytes in device.joined |
| option C: no key in the code, the answer comes in a second code | none (as ADR-087) | 0 | 322 | 516 | v13 | v14 | - |
| option C: no key in the code, the answer comes in a second code | token id 16 + expiry 4, announced in a signed event by the vouching device | 20 | 342 | 548 | v14 | v15 | every device, once the announcing event has arrived |
| option C: no key in the code, the answer comes in a second code | token id 16 + expiry 4 + vouching device id 16 + its signature 64 | 100 | 422 | 676 | v16 | v17 | every device, from the code's bytes in device.joined |
| option C: no key in the code, the answer comes in a second code | token id 16 + expiry 4 + signature 64, the vouching device found by trying each device key of the tree | 84 | 406 | 650 | v15 | v16 | every device, from the code's bytes in device.joined |

QR capacities: ISO/IEC 18004, level M, versions 10 to 25, checked against the segno library. At level M, version 15 holds 412 bytes in byte mode and 600 alphanumeric characters, which carry 375 bytes in base32, so the announced token's code (599 characters) keeps version 15. The 363 bytes "at version 15" in ADR-087's why line are not a capacity: they are a code size from spike 1's table T9 (a 30-character name and a 200-character address), which fits version 15 in both modes. Whether a phone reads version 16 or 17 as reliably as version 15 is not measured; ADR-028 asks for "a QR code that phones read reliably".

**The two kinds of token.**
- **Announced (20 B):** the vouching device writes a signed event with the token's hash and expiry when it shows the code. The code stays at version 15. A device can tell a vouched join only once that event has arrived; in one-way pairing with the vouching device offline, the new device's `device.joined` waits as unvouched until then.
- **Self-proving (84 to 100 B):** the token carries the vouching device's signature over id and expiry. Every device can check it from the new device's `device.joined` alone, in any order of arrival. It costs one to two QR versions.
- Both: single use by the first `device.joined` with the token in the agreed order (open decision); expiry checked by the joining app only.

## 4. What the numbers say

- **Check on arrival, not on replay.** A device checks each event and blob when it arrives (sync, import, pairing) and pays 118 to 153 ms per 1,000 events once (0.5 to 0.7 s at 4x, 106 to 374 ms on the phone and the tablet), and nothing at start. The signatures stay in the envelopes, inside the payload (ADR-073); the blocks stay as without signatures (owner, 2026-11-30, card A). Envelopes and blocks are both encrypted under the tree key (ADR-073, ADR-086); whoever can change them can also read the tree, so a check at every start protects against nothing the arrival check misses, apart from a device's own storage being changed, which the draft threat model leaves unprotected ("a device under the attacker's control", open decision "Threat model for members and devices").
- **A block rebuild trusts the envelopes.** A block is rebuilt only when it is missing or broken, or after a layout migration (ADR-086); it then trusts the stored envelopes, which were checked on arrival, and checks nothing again. The identity ADR states this trust and settles what the store keeps for an envelope whose signature failed or whose signer's public key is not known yet, since the rebuild may trust only checked envelopes (condition of card A). A device passes events on from its envelopes; blocks are never sent (ADR-086). A later check, for example after a key is revoked, reads and decrypts every envelope one by one (spike 1: 11.6 s in Chrome on the phone, before any signature check); if that becomes too slow, rebuilding the blocks with the signatures stays possible (ADR-086).
- **Checking in the background** after the tree is shown would take 11 to 15 s of CPU on the desktop at each start, 50 to 68 s at 4x, 9 to 34 s on the phone and the tablet; it would only move the cost.
- **Ed25519 against P-256:** Ed25519 is faster (on the desktop sign 1.4 to 1.5 times, check 1.3 to 1.6 times; on the phone and the tablet the 172,496 checks of a replay take 2.2 to 2.5 times as long with P-256, in Chrome and Firefox alike) and its public key is half the size (32 B against 65 B, relevant for `device.joined` and for a public key in a second pairing code, option C). Both are available in Chrome and Firefox on the owner's phone and tablet; the Safari run decides whether Ed25519 is available on every device.
- **Where the signature goes:** as 64 bytes in front of the payload it adds 2.5 % stored and 2.9 % on the wire; as a base64 JSON field 6.4 % and 7.2 %. The signed bytes must be exactly the bytes the writer signed, so the payload is kept as received (no re-serialisation); the binary form makes that plain.
- **Sync batch:** signing adds 73 to 90 ms to saving 1,000 events on the desktop (+42 to +51 %; the signing itself 65 to 88 ms), at 4x 250 to 370 ms (+70 to +104 %); for a single edit it is one call of about 34 to 48 µs on the desktop. On the phone and the tablet the signing takes 135 to 211 ms per 1,000 events, and one call 73 to 326 µs.

## 5. Owner runs on the devices

Needed: the phone and the tablet, each in Chrome, Firefox and, on a borrowed iPhone or iPad, Safari (every iOS browser runs on WebKit). The spike runs in the device's own browser, without a computer, a cable or an account; the steps are the same in every browser.

**Getting the site.** The device site is published by a pull request that changes only `spikes/spike-3/` and `docs/spikes/` (for spike 3: pull request #27; owner, 2026-11-30, card B of `docs/reviews/2026-11-30-spike-3-docs.md`); its address is in the log of the `preview-deploy` run, step "Upload the preview and check its headers". `.github/workflows/preview-build.yml` builds it with `spikes/spike-3/preview-site.sh`; a pull request that changes other files too publishes the app instead. To try it on a computer: `spikes/spike-3/harness/publish-device.sh`, then `node spikes/spike-1/harness/server.mjs --port 5380 --root spikes/spike-3/publish/device-site --headers spikes/spike-3/publish/device-site/staticwebapp.config.json`.

**Before you start.** As for spikes 1 and 2:
- Battery above 50 % or charging, and power saving off.
- Screen timeout at its longest value, other apps closed.
- A normal tab, not a private one.
- About 400 MB of free storage (the data takes about 250 MB).

**Steps:**
1. Open the preview address. It opens the spike 3 device runner.
2. Enter the device model (model only, no names), choose phone or tablet, and tap **Keep test data**.
3. Tap **Prepare test data** and leave the page in front. It generates spike 1's dataset, checks its checksum, creates three key pairs per algorithm, signs every event and blob, and stores the data four times. On the desktop this takes about 20 s; on a phone expect a few minutes. When it is done, the page shows "Test data ready". If a browser does not support an algorithm, the page still prepares the rest; the result file records it.
4. Choose **3 rounds** and tap **Start**. The page reloads once per case and comes back by itself. The two cases that check every signature take the longest (on the desktop 13 and 16 s each; on a phone possibly a minute), so the run takes about 15 to 25 minutes. If the browser closed, open the address again and tap **Continue**.
5. Tap **Share the result file** or **Save the result file**. The file is called `spike3-<phone|tablet>-<browser>-aot.json`. Attach it in the chat, or upload it to `docs/spikes/spike-3/data/results/` on the pull request's branch (rename it to `<phone|tablet>-<model>-<browser>-aot.json` so runs do not overwrite each other).
6. Repeat for each browser. The agent then runs `node spikes/spike-3/harness/summarise.mjs`, which adds the device rows to section 2, and updates section 1.

What is lost without a computer is the same as in spike 1: no forced browser restart and no CPU control. Only the replay part is compared, which does not depend on the app's start.

## 6. What was built, and simplifications

- **One setup page load** generates spike 1's 100,000-event dataset with spike 1's generator (by reference, unchanged), three device key pairs per algorithm (generated non-extractable, kept as `CryptoKey` objects in IndexedDB; the raw public key stands for the one published in `device.joined`), and writes four layouts as local blocks of 1,000 events: spike 1's format, spike 2's layout (3) (event blocks and content blocks apart, ADR-091), and layout (3) signed with Ed25519 and with P-256.
- **Signed blocks** hold a header (line count; per line: device index, line length, signature) and the lines of the unsigned block. Each line is signed by the device that wrote the event: an event line (its structure) and a content line (the blob's id and text) separately, so a blob has its own signature.
- **Scenarios:**
  - Capability: a fresh key pair per algorithm (extractable flags, export refused), the stored key pair after a reload (signs, verifies, rejects a changed message), and 1,000 signs and checks one after another and at once.
  - Replays: spike 1's format, layout (3) unsigned, signed with every signature checked (Ed25519, P-256), and signed but not checked. In chunks of 10 blocks, one Web Crypto call per block for decryption and one per line for each check, all of a chunk started at once.
  - Sync: the last 1,000 events of the dataset as new envelopes (725 blobs), unsigned, Ed25519 and P-256 interleaved over 5 rounds within each run, whatever the number of runs, median taken. Each payload is signed by one device (message: a label, the tree id, the event or blob id, the payload), the signature put in front of the payload, then padded (ADR-087), encrypted and stored in one transaction; the blocks follow in their own. Afterwards, untimed for "saved", the batch's signatures are checked as a receiving device would.
- **Simplifications:**
  - The replay is spike 1's throwaway projection, not the Domain, as in spike 2.
  - Block lines are signed as stored, not the payload as received; a real block would keep the received payload bytes and their signature. The cost per check is the same.
  - The device index in the block header stands for the device id inside the event.
  - In the sync case, the blocks carry the envelopes' signatures without checking them again.
  - The vouching token and the key handover are computed only (section 3); no pairing flow was built.

## 7. Reproduce (desktop)

Run from `spikes/spike-3`. Toolchain: .NET SDK 11.0.100 with `dotnet workload install wasm-tools`, Node.js 20 or later, Playwright with Chromium.

| Step | Command |
| --- | --- |
| Publish (AOT) | `harness/publish.sh` |
| Desktop series (writes the setup into a persistent profile on first use) | `node harness/run.mjs --build aot --runs 10`, `node harness/run.mjs --build aot --runs 5 --throttle 4` |
| Device site and its flow in emulated Chromium under the site's CSP | `harness/publish-device.sh`, then `node harness/device-e2e.mjs` |
| Tables of section 2 | `node harness/summarise.mjs` |
| Sizes and pairing code of section 3 (no browser) | `dotnet run --project Sizes -c Release` |
