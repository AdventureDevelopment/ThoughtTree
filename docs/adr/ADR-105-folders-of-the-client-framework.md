# ADR-105: Folders of the client framework

id: ADR-105 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Client*/**`

Amends ADR-054 (folders by feature: the client also has folders for the framework, with its contracts and its parts, and for the core); owner decision 2026-12-30, accepted by the owner 2026-12-30; relies on ADR-027 (client and server share only `ThoughtTree.Contracts`), ADR-053 (dependencies point inwards) and ADR-054 (no "Shared" or "Common" projects). Numbers 103 and 104 are taken by proposals that are not on `main`.

- **MUST** put every file of Client.App and Client into the folder of one feature, or into `Framework.Contracts`, `Framework.Parts` or `Core`; the start of the app, the browser adapters and what the platform wants at the top (`Program`, `Root`, `wwwroot`) stay where they are
- **MUST** put into `Framework.Contracts` only interfaces, messages and small values that a feature and the framework need of each other; **MUST NOT** put a feature's name or code that does something there
- **MUST NOT** let a feature use `Framework.Parts`; it knows only `Framework.Contracts` and `Core`
- **MUST NOT** put a contract of the framework into the project `ThoughtTree.Contracts`, which client and server share (ADR-027), nor what they share into `Framework.Contracts`; "Contracts" alone names the project
- **MUST** put into `Core` only what features use directly, and into `Framework.Parts` what asks the features what they bring and calls them; **MUST NOT** let either know a feature
- **MUST** name the features in one place only, the list of features
- **MUST NOT** put something into these three folders because several features could use it; **MUST NOT** add a folder that takes everything, such as "General", "Shared" or "Common"
- **MUST** leave a file that lies elsewhere when this ADR is accepted where it is until a slice changes it; a new file follows this ADR

verify:

```bash
dotnet test --filter "ADR=ADR-105"
```

why: A feature can only be added beside the others if what connects them has a place of its own that knows none of them; without stated limits that place becomes a folder for everything, as in the rebuilt Export (owner, 2026-12-29 and 2026-12-30).
