# Kindred Arena: instructions for Claude Code

Monster-collector mobile game with server-authoritative async PvP. Unity client + ASP.NET Core (.NET 10) + PostgreSQL. The battle is a deterministic function `(teamA, teamB, seed) -> log` shared by server and client.

Read first: `docs/architecture.md` (ADRs), `docs/backlog.md` (stories K-01..K-16) and `docs/workflow.md` (who does what).

## Language
- Talk to Juan in Spanish. Code, comments, commit messages, PR text and docs in this repo are in English.

## Layout
- `server/`: ASP.NET Core API (Minimal APIs). `Api -> Application -> Domain`; `Infrastructure` implements `Application` interfaces.
- `shared/Kindred.Simulation/`: `netstandard2.1`, no `System.Random`, no `float`, no clock. Own PRNG, integers only. Golden tests with fixed seeds.
- `unity-client/`: Unity 6.6 line (6000.6.x, currently 6000.6.11f1), URP mobile, IL2CPP/ARM64. Code under `Assets/_Project/`.
- `docs/`: architecture, ADRs, backlog.

## Conventions
- Unity: stay inside the 6.6 line (`6000.6.x`). Patch updates (for example 10f1 to 11f1) are fine and are done in a PR that updates `ProjectSettings/ProjectVersion.txt` and these docs; never move to another minor (6.3, 6.7...).
- .NET SDK is pinned by `global.json` (10.0.404). Do not bump it without a PR that says why.
- No static singletons. Compose dependencies in a `Bootstrap` (Unity) or DI (server).
- Unity features depend on `IGameApi`, never on `UnityWebRequest` directly. Calls are `async` and take a `CancellationToken`.
- Prefer ScriptableObjects for data, composition over inheritance, guard clauses.
- Unity code: keep it simple and avoid over-engineering. Use common game patterns (composition root, ScriptableObject data, events, state machines, object pooling) and SOLID. Use the official Unity API (UnityEvent, Addressables, Input System, Test Framework, `Awaitable`) before writing our own. Short English comments only where they explain what a class does or why a method exists.
- Keep README and `docs/` up to date in the same PR as the change.
- Devlog: every session adds or updates one entry in `docs/devlog/` in the same PR (what, why, what was learned, deferred, next step). Use `docs/devlog/_template.md`.
- Every acceptance criterion in `docs/backlog.md` becomes a test (Arrange-Act-Assert). Unity: EditMode and PlayMode. Server: xUnit.
- Never commit secrets. `.env` is local only (`.env.example` is the template).
- Binary art and audio go through Git LFS (see `.gitattributes`).

## Git and PRs
- Never push to `main`. One branch per story, named like `feat/k-01-unity-base`.
- Small PRs (under 300 lines), squash-merged by Juan. PR description: what, how to test, notes.
- Commit only what the story needs. Do not commit `Library/`, `Temp/`, `Logs/` or generated `.csproj` files from Unity.

## When running locally (Remote Control or Claude Code on Juan's PC)
- You are here for work that needs the Unity editor, Unity CLI, Docker or .NET: creating the Unity project, running EditMode/PlayMode tests, checking the console, validating end-to-end integration.
- Do not invent Unity CLI flags: run `unity --help` and read the output first.
- Report exactly what you ran and what it printed. If a test or build fails, say so with the output; never skip or disable tests to get green.
- Do not start long-running builds without saying so first.
