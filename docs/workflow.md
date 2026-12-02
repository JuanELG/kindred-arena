# Workflow: who does what

Code always reaches `main` through a small PR (under 300 lines, with tests) that Juan reviews and squash-merges.

## Roles
| Role | Where | Does | Does not |
| --- | --- | --- | --- |
| **Coordinator** | Project chat (cloud) | Project management: keeps threads aligned with the plan and calendar, coordinates work between threads, splits work into threads, keeps project memory and instructions, sets reminders (for example the Monday .NET review), summarizes results for Juan | Write product code or open PRs |
| **Thread** | Cloud, one per goal | Deep work: server, simulator, docs, PRs, reviews. Works while Juan is away | Anything that needs Unity, Docker or .NET installed |
| **Juan** | His PC and GitHub | Approves each session and each local-session permission, writes the code of the R learning tasks, reviews and squash-merges every PR, runs the PR test steps | Open local sessions or relay requests by hand (threads do it) |
| **Unity CLI + local Claude Code session** | Juan's PC (Remote Control), started by the thread that needs it | Only what needs Unity: create or open the project, EditMode/PlayMode tests, read the console, end-to-end checks | Long unattended work: it runs only while the PC is on |

## Rules
1. **Cloud first.** If a story can be built and reviewed without Unity, a thread does it in the cloud and Juan verifies it with the PR's test steps.
2. **Local only when needed.** A thread that needs Unity starts the Remote Control session itself, with one purpose (for example "create the Unity project for K-01") and the exact instructions. Juan only approves the permission prompt; he does not open sessions or relay requests. Say before starting any long build. If Juan prefers the manual route for a task, the thread lists what to ask the local session instead.
3. **Everything goes through a PR**, including what a local session produces. Branch per story (`feat/k-01-...`), never push to `main`.
4. **Report what ran.** A PR that was not executed says so in its notes. A failing test is reported with its output, never skipped.
5. **Review rounds.** When Juan asks for changes, leave a PR comment that says what changed since the last review and why.
6. **Learning first on the .NET lane.** R tasks are taught, not delivered: the thread gives a short lesson (what it is, why it is used, how it fits Kindred) and a small example, Juan writes the code, and the thread reviews and explains the errors. Cloud-written server code (K stories) comes with the same kind of explanation in the PR notes.
7. **Close every session with the devlog.** Add or update one entry in [`docs/devlog/`](devlog/README.md) in the same PR (copy `_template.md`): what was done, why, decisions, what was learned, what was deferred and the next step. It is the portfolio's evidence.
8. **Docs move with the change.** README and `docs/` are updated in the same PR.
9. **Free tier only.** Unity CI is postponed on purpose until Juan decides otherwise.

## Typical cycle
1. Coordinator turns Juan's request into a thread (or sends it to an existing one).
2. The thread works on a branch in the cloud and opens a small PR.
3. If Unity is needed, the thread starts a local session, Juan approves it, and Claude Code with Unity CLI does that part on the same branch.
4. Juan reviews, asks for changes if needed, squash-merges.
5. The thread updates the [devlog](devlog/README.md) and reports to the coordinator, who updates memory.

## Tools on Juan's PC
- Unity Hub + Unity 6.6 line (6000.6.x, currently 6000.6.11f1) with Android Build Support.
- Unity CLI (`unity`), plus the official Unity plugin for Claude Code once the Unity project exists:
  `unity pipeline install` and `unity mcp configure claude` inside `unity-client/`, then
  `/plugin marketplace add Unity-Technologies/unity-agent-plugin` and `/plugin install unity@unity-agent-plugin`.
- Docker Desktop (WSL 2), .NET SDK 10.0.404, Git + Git LFS.

## Unity CLI 1.0 in local sessions
Use `unity` instead of raw Editor flags (CLI 1.0 keeps commands, flags and output stable across 1.x). Find commands with `unity commands --grep <term>`, and use `--format json` when a script reads the output.
- **Before a session:** `unity --version`, `unity self-update --check --format json`, `unity doctor`. Install with `winget install Unity.CLI`.
- **Editor and Android module:** `unity install 6000.6.11f1 -m android --yes --accept-eula`, then `unity editors --installed --format json`.
- **Tests:** `unity test unity-client --mode EditMode --output <reports>/edit.xml --timeout 600` (same with `PlayMode`). Exit `0` pass, `8` tests failed (fix, do not retry), `6` no verdict (compile error, license, crash), `14` timeout. While iterating use `--filter` or `--rerun-failed`; run the full suite once on the final code. It refuses a project that is open in an Editor.
- **Android build:** `unity build unity-client --target Android --android-export-type aab --output-path <out>`. Pass keystore data through `UNITY_ANDROID_KEYSTORE_PASSWORD` and `UNITY_ANDROID_KEY_ALIAS_PASSWORD`, never as literals.
- **Live Editor:** `unity pipeline install --project-path unity-client` once, then `unity open --until-ready`, `unity status`, `unity command ...` and `unity recompile`. Compile errors put the Editor in Safe Mode; `unity status` lists them.
- **Packages:** no top-level command; use the Pipeline `package add` through `unity command`.

## Lanes
- **Tuesday (3 to 4 h):** Unity lane and review of the week's server PRs.
- **Monday, Wednesday, Thursday, Friday (2 h):** server lane. This is also the .NET learning path: R tasks and K stories share the same branches and PRs (see `docs/backlog.md`).
- No weekends.

## Art sessions
- Rules and prompts are in [art-direction.md](art-direction.md); tasks A-01 to A-04 are in the backlog.
- **Scenario (creatures):** the thread drives the browser on Juan's PC; Juan approves the access and signs in himself. Free credits only.
- **Unity AI (fallback and scenery):** the thread starts a local Claude Code session through Remote Control, Juan approves it. Used when Scenario credits run out, or for backgrounds and scenes.
- Art sessions fit on Tuesdays after the Unity story; they never displace a K story.

## Which story uses which
| Stories | Where |
| --- | --- |
| K-01 Unity base project | Local (create project) + cloud (PR with structure) |
| K-02, K-03 Collection and battle player | Cloud code, local test run |
| K-04 OpenAPI contract | Cloud |
| K-05 IGameApi | Cloud code, local PlayMode run |
| K-06, K-07 Simulator, data model | Cloud (tests run in CI) |
| K-08 to K-12 Backend | Cloud (tests run in CI) |
| K-13 End-to-end integration | Local |
| K-14, K-15, K-16 Config, deploy, portfolio | Cloud |
| A-01 Creatures | Browser on Juan's PC (Scenario) |
| A-02, A-03, A-04 Unity AI art and import | Local (Unity) |
