# ADR-015: Minimal plaintext in the envelope

id: ADR-015 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Contracts/**`, `src/ThoughtTree.Client*/**`, `src/ThoughtTree.Server*/**`

Amended by ADR-091 (the content blob has its own plaintext fields); owner decisions 2026-11-27 to 2026-11-29, accepted by the owner 2026-11-29.

- **MUST** keep only `EventId`, envelope version, `KeyId` (a short random id assigned when the key is created), nonce and `ServerSequence` in plaintext (amended by ADR-091: a content blob keeps in plaintext only its blob id, `KeyId` and nonce)
- **MUST** encrypt the payload wrapper that holds the event (ADR-073) with AES-GCM (256-bit key, fresh random nonce per envelope), binding every plaintext field except the nonce and `ServerSequence`, plus the account id and a fixed context label, as additional authenticated data (amended by ADR-073; the account id is authenticated but not stored in the envelope)
- **MUST** pad the payload to a size bucket before encryption
- **MUST NOT** add a plaintext field without a new ADR

verify:

```bash
dotnet test --filter "ADR=ADR-015"
```

why: The server only stores, deduplicates and relays; anything more would reveal structure or activity.
