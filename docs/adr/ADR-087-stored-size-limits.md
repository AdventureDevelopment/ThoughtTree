# ADR-087: Stored size limits

id: ADR-087 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Domain/**`, `src/ThoughtTree.Contracts/**`, `src/ThoughtTree.Client*/**`

Sets the numbers left open by ADR-015 (padding to a size bucket) and ADR-028 (name and address maximums). Owner decision 2026-11-25 (spike 1 decision 6), accepted by the owner 2026-11-25; user name and address limits changed by the owner the same day after the independent review (largest code against the QR size, ADR-028), as was the padding scope (event payloads only). Content blob buckets and the padding scheme for both lists added by the owner 2026-11-29, folding in ADR-092 (the row "256" of spike 2 report section 8; 128 B and 64 B not taken; card A of `docs/reviews/2026-11-29-blob-buckets-docs.md`).

Supersedes ADR-092 and amends ADR-091 (content blobs are padded to buckets of their own, from 256 B, not to the event payload buckets; taken over from ADR-092); owner decision 2026-11-29.

Amended by ADR-091 (content blobs are padded); owner decisions 2026-11-27 to 2026-11-29, accepted by the owner 2026-11-29.

Why line corrected and marked by the owner 2026-12-03: QR capacity of version 15 (spike 3 report section 3; card C of `docs/reviews/2026-11-30-spike-3-docs.md`); source marks with spike, date and report section, and "spike 1's layout" (card A and finding D1 of `docs/reviews/2026-12-03-spike-3-review-fixes.md`). The two header lines of 2026-12-03 merged into this one by the owner 2026-12-04 (E2 of `docs/reviews/2026-12-03-measurement-rule-docs.md`).

- **MUST** pad every event payload of an envelope before encryption to the smallest of the buckets 512 B, 1 KiB, 2 KiB, 4 KiB, 8 KiB and 16 KiB that holds it, and a payload above 16 KiB to a multiple of 16 KiB; encrypted local-only data follows its own rules (event blocks: ADR-086) and is not padded otherwise (snapshots, drafts, search index) (amended by ADR-091: content blobs are padded too, by the next rule)
- **MUST** pad every content blob (ADR-091) before encryption to the smallest of the buckets 256 B, 512 B, 1 KiB, 2 KiB, 4 KiB, 8 KiB and 16 KiB that holds it, and a blob above 16 KiB to a multiple of 16 KiB
- **MUST** pad event payloads and content blobs the same way: the plaintext, the marker byte 0x80, then zeros up to the bucket's size; a bucket holds a plaintext when the plaintext and the marker byte fit into it; a reader removes the trailing zeros and the marker byte
- **MUST** limit a note to 50,000 characters and a title to 1,000 characters, enforced when an event is written
- **MUST** limit a user name to 32 characters and a server address to 100 ASCII characters (an international domain name in its ASCII form), and put one tree into a pairing code
- **MUST** count characters as Unicode code points after normalisation (ADR-029), the same on every device; the UI MAY show a count closer to what the user sees
- **MUST** enforce these limits in the UI as well: no input beyond a limit is accepted
- **MUST** tell the user when a limit is reached, and for a note also when it gets close; the form (counter, message, paste beyond the limit) is new UI and needs a sketch first (ADR-064)
- **MAY** raise a maximum in a later release; **MUST NOT** lower one, because stored data may already reach it

verify:

```bash
dotnet test --filter "ADR=ADR-087"
```

why: The numbers become stored formats with release 1; spike 1 measured 31.5 % padding overhead for the event payload buckets against 137.6 % for the provisional list and notes up to 50,000 characters on the phone (spike 1, 2026-11-25, report section 2.5), and a pairing code fits QR version 15 at level M even for the largest name (32 code points of 4 bytes: about 354 bytes, estimated from spike 1's layout; version 15 at level M holds 412 bytes in byte mode and 375 bytes in base32; spike 3, 2026-12-03, report section 3); content blobs mostly hold short text: padded from 256 B instead of 512 B, they add 154 % instead of 310 % to the typed text and a sync batch grows by 29 % instead of 53 % (spike 2, 2026-11-29, report section 8), while every title still pads to the same size; event payloads keep 512 B because none is shorter than 256 B, so a smaller bucket would hide nothing more; raising later is safe, lowering is not.
