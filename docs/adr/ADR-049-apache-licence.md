# ADR-049: Apache 2.0, public repository

id: ADR-049 · status: Accepted · kind: constraint

applies_to: `**`

Corrected by the owner 2026-12-30: the repository is public already, not only from the first release.

- **MUST** license the whole repository under Apache 2.0 (`LICENSE` in the root, unchanged text)
- **MUST** keep a `NOTICE` file in the root with "Copyright 2026 The ThoughtTree authors" and the note that the name is not licensed; the release pipeline adds the notices of distributed third-party components
- The repository is public: **MUST** treat everything pushed as published
- **MUST** check the whole git history for secrets before the first release; no such check is recorded as of 2026-12-30
- **MUST NOT** commit secrets, credentials or personal data to the repository
- **MUST NOT** add code under a licence incompatible with Apache 2.0

verify:

```bash
sha256sum LICENSE   # expect cfc7749b96f63bd31c3c42b5c471bf756814053e847c10f3eb003417bc523d30
```

why: Readable source makes the privacy promise checkable; others may use and offer it, but not under the name.
