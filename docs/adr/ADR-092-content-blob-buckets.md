# ADR-092: Smaller first buckets for content blobs

id: ADR-092 · status: Proposed · kind: constraint

applies_to: `src/ThoughtTree.Contracts/**`, `src/ThoughtTree.Client*/**`

Amends ADR-087 (content blobs get two buckets below 512 B; event payloads keep its buckets) and ADR-091 (content blobs are no longer padded to the event payload buckets); proposed 2026-11-29 for the owner's decision (spike 2 report section 8, `docs/plan/next-work.md`).

- **MUST** pad every content blob before encryption to the smallest of the buckets 128 B, 256 B, 512 B, 1 KiB, 2 KiB, 4 KiB, 8 KiB and 16 KiB that holds it, and a blob above 16 KiB to a multiple of 16 KiB, with the padding rule of event payloads
- **MUST** keep padding event payloads to the buckets of ADR-087, starting at 512 B

verify:

```bash
dotnet test --filter "ADR=ADR-092"
```

why: With spike 2's dataset, padding to 512 B made the typed text 310 % larger, the stored total of layout (3) 33 % and a sync batch 53 % larger than today's format; 128 and 256 B bring that down to +79 %, +13 % and +18 %, while a blob's size class tells the server on average 0.89 bits instead of 0.38: whether the text is title-sized, never what it says; no event payload is shorter than 256 B.
