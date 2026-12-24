# ADR-027: Domain and Contracts projects

id: ADR-027 · status: Accepted · kind: constraint

applies_to: `src/**`

Bracket of the Contracts rule changed by the owner 2026-12-24: "export format" reads "format of the encrypted export file", because the readable formats live in Client.App (card B of `docs/reviews/2026-12-24-readable-export-and-import.md`).

- **MUST** keep domain logic (events, projection, conflicts, clock, and the command logic that decides which events a user action writes) in ThoughtTree.Domain, used by the client side only (Client.App, Client, simulation, later native app)
- **MUST** share only ThoughtTree.Contracts (envelope, format of the encrypted export file, API data) between client and server
- **MUST NOT** reference ThoughtTree.Domain from the server projects (ThoughtTree.Server, ThoughtTree.Server.Core)
- **MUST NOT** use browser, JavaScript interop, storage, network or async I/O in ThoughtTree.Domain; these APIs are listed in Domain's banned API file

verify:

```bash
dotnet build -warnaserror   # banned APIs in Domain are compile errors
dotnet test --filter "ADR=ADR-027"   # architecture rules (ArchUnitNET)
```

why: The server cannot decrypt events; domain logic stays pure and testable.
