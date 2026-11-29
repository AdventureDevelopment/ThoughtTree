# ADR-092: A first bucket of 256 B for content blobs

id: ADR-092 · status: Superseded by ADR-087 · kind: constraint

applies_to: `src/ThoughtTree.Contracts/**`, `src/ThoughtTree.Client*/**`

Amends ADR-087 (content blobs get a first bucket of 256 B; event payloads keep its buckets) and ADR-091 (content blobs are no longer padded to the event payload buckets); owner decision 2026-11-29 (the row "256" of spike 2 report section 8; 128 B and 64 B not taken), accepted by the owner 2026-11-29. Folded into ADR-087 by the owner 2026-11-29 (card A of `docs/reviews/2026-11-29-blob-buckets-docs.md`): ADR-087 now holds both bucket lists and the padding scheme.

- **MUST** pad every content blob before encryption to the smallest of the buckets 256 B, 512 B, 1 KiB, 2 KiB, 4 KiB, 8 KiB and 16 KiB that holds it, and a blob above 16 KiB to a multiple of 16 KiB, padded as event payloads are: the plaintext, the marker byte 0x80, then zeros
- **MUST** keep padding event payloads to the buckets of ADR-087, starting at 512 B

verify:

```bash
dotnet test --filter "ADR=ADR-092"
```

why: With spike 2's dataset, padding blobs to 512 B made the typed text 310 % larger, the stored total of layout (3) 33 % and a sync batch 53 % larger than layout (1), the format without content blobs; 256 B brings that down to +154 %, +20 % and +29 %, while every title and most short notes still look alike (a blob's size tells the server on average 0.66 bits instead of 0.38); no event payload is shorter than 256 B.
