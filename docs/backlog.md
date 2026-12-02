# MVP backlog

The MVP is 16 stories closing on 2027-01-26. Work runs in two lanes: **Unity** on Tuesdays (3 to 4 hours) and **server** on Monday, Wednesday, Thursday and Friday (2 hours a day). The server lane is also how the .NET learning path is followed: the `/server` of Kindred Arena is the learning project, there is no separate reservations API before the MVP (see [Learning path](#learning-path-r-tasks-and-k-stories)).

## How it is used
Each window of the board takes its stories, closes them against their DoD and updates the status. If a story does not fit, it is split in two; it is never carried over half done.

Story format: *As a [player or operator], I want [action] so that [benefit].* Acceptance criteria use Given / When / Then and each one becomes a test.

**Definition of Ready (before starting)**
- The story has verifiable acceptance criteria.
- It fits in one window (one Tuesday, or one server week); if not, it is split.
- Its dependencies are Done.
- It is clear which endpoint or screen it touches.

**Definition of Done (to close)**
- Every acceptance criterion has a test and passes in CI.
- Small PR (under 300 lines) merged to `main`.
- No new warnings; errors returned as `ProblemDetails` where it applies.
- OpenAPI or README updated if a contract changed.
- The session devlog entry (`docs/devlog/`) is added: what was done, why, what was learned.

## Board

Dates are the week or Tuesday in which the story closes. Route weeks 4 and 5 fall on Christmas and New Year, so expect less than 2 h on some days.

| Window | ID | Story | Epic | Hours | Lane |
| --- | --- | --- | --- | --- | --- |
| Tue 1 Dec | K-01 | Unity base project and structure | Client | 2 | Unity |
| Tue 1 Dec | K-02 | Creature catalog and local Collection | Client | 1 | Unity |
| Tue 8 Dec | K-03 | Battle player from a JSON log | Client | 1 | Unity |
| Tue 15 Dec | K-05 | IGameApi with mock and HTTP client | Client | 2 | Unity |
| Tue 22 and 29 Dec | K-06 | Deterministic simulator with golden tests | Battle | 2.5 | Tuesday (pure C#) |
| Tue 19 Jan | K-13 | End-to-end Unity integration | Client | 2 | Unity |
| Route weeks 1-2 (30 Nov to 11 Dec) | K-04 | MVP OpenAPI contract | Contract | 1.5 | Server |
| Route week 3 (14 to 18 Dec) | K-07 | Data model and migrations | Data | 1.5 | Server |
| Route week 4 (21 to 25 Dec) | K-08 | Device login with JWT | Backend | 1 | Server |
| Route week 5 (28 Dec to 1 Jan) | K-09 | Player profile and team | Backend | 1 | Server |
| Route week 6 (4 to 8 Jan) | K-10 | Battles with Elo and season leaderboard | Backend | 2 | Server |
| Route week 7 (11 to 15 Jan) | K-11 | Idempotent egg shop | Economy | 3.5 | Server |
| Route week 7 (11 to 15 Jan) | K-12 | Level up and idle gold | Economy | 1.5 | Server |
| Route week 8 (18 to 22 Jan) | K-14 | Versioned remote config | Live ops | 2 | Server |
| Route week 8 (18 to 22 Jan) | K-15 | Deploy, CI/CD and load test | DevOps | 2 | Server |
| Tue 26 Jan | K-16 | README, video and case study | Portfolio | 3.5 | Portfolio |

K-06 is Tuesday work because it has no R task: it is pure C# in `shared/`. It must be Done before K-10 (week 6) starts. Tuesdays 5 Jan and 12 Jan have no Unity story: they are slack and review days. If the server lane slips a week, that slack absorbs it without moving the 26 Jan close.

## Learning path: R tasks and K stories

The .NET learning path (R tasks, in `plan-v2.md` of the project workspace) is built on this repo. Each R task lands in the same PR flow as a K story, so one piece of work serves both:

| Route week | R tasks | K story it feeds |
| --- | --- | --- |
| 1 | R-01 SDK, IDE, Git, Docker; R-02 Minimal API with DI, config, logging and `/health` | K-04 |
| 2 | R-03 in-memory creature CRUD with Swagger; R-04 xUnit tests and README | K-04, K-05 |
| 3 | R-05 SQL basics in PostgreSQL; R-06 EF Core 10 migration and seed of 12 creatures | K-07 |
| 4 | R-07 device JWT; R-08 refresh tokens with rotation | K-08 |
| 5 | R-09 `ProblemDetails` and stable error codes; R-10 profile and team | K-09 |
| 6 | R-11 transactions and Elo in `POST /battles` | K-10 |
| 7 | R-12 idempotency keys and optimistic concurrency | K-11 |
| 8 | R-13 GitHub Actions CI and free-tier deploy | K-15 |

K-06 (simulator) has no R task: it is plain C# on `netstandard2.1`, built on the Tuesdays of 22 and 29 Dec. K-12 and K-14 are done in the same weeks as their neighbours without a dedicated R task. After the MVP, a second project outside games (a web or business app, for example reservations and payments with a React front) reuses the same base: JWT, EF Core, Postgres, Docker, CI and tests.

## Stories and acceptance criteria

### Tue 1 and 8 Dec: client base

**K-01 Unity base project.** As a developer, I want a clear structure so every feature grows without coupling.
- [ ] Given the repo, when I open `unity-client/`, then `Assets/_Project/` exists with `Core`, `Api`, `Features`, `Data` and `Tests`, each with its assembly definition.
- [ ] Given the project, when I run the EditMode tests, then at least one test passes in CI.
- [ ] Given the project, when I search for static singletons, then there are none: composition happens in a `Bootstrap`.

**K-02 Local Collection.** As a player, I want to see my creatures to know what I have.
- [ ] Given 12 `CreatureDefinition` (ScriptableObject), when I open Collection, then I see the owned ones with name, element and rarity, and the rest locked.
- [ ] When I tap an owned creature, then I see its level, HP, Attack and Speed.

**K-03 Battle player.** As a player, I want to watch the battle animated to understand why I won or lost.
- [ ] Given a sample JSON log, when I load it in Arena, then each event (`attack`, `damage`, `faint`, `end`) plays in order.
- [ ] Given a log with an unknown event, when it plays, then it is ignored with a warning and nothing breaks.

### Contract and client

**K-04 OpenAPI contract.** As a developer, I want the contract defined before the code so client and server do not diverge.
- [ ] `docs/openapi.yaml` exists with the 13 MVP endpoints, their requests, responses and errors.
- [ ] Every error has a stable code (`insufficient_gold`, `invalid_team`, `rate_limited`...).

**K-05 IGameApi.** As a developer, I want an API interface so I can work in Unity without a server.
- [ ] Given `MockGameApi`, when I use it in Play Mode, then every screen works offline.
- [ ] Given `HttpGameApi`, when the network fails, then it retries with backoff and then shows an error, without freezing the UI.
- [ ] Calls are `async` and accept a `CancellationToken`.

### Battle and data

**K-06 Deterministic simulator.** As a player, I want fair, reproducible battles.
- [ ] Given the same teams and seed, when I simulate twice, then the log is byte-for-byte identical.
- [ ] At least 4 golden battles (element advantage, speed tie, 30-turn cap, perfect victory) pass in CI.
- [ ] The simulator does not use `System.Random`, `float` or the clock.

**K-07 Data model.** As a developer, I want a versioned schema so I can evolve it without losing data.
- [ ] The entities in the design have their EF Core migration and apply on an empty Postgres with Docker Compose.
- [ ] The 12 creatures are seeded by migration.

### Core API

**K-08 Device login.** As a player, I want to get in without signing up.
- [ ] Given a new device id, when I call `POST /auth/device`, then the player is created with starting gold and I receive access and refresh tokens.
- [ ] Given an already-used refresh token, when I reuse it, then I get 401 and the chain is revoked.

**K-09 Profile and team.** As a player, I want to save my team so others can fight it.
- [ ] Given a team with a creature I do not own or a repeated one, when I call `PUT /team`, then I get 400 `invalid_team`.
- [ ] `GET /players/me` returns current gold, rating and team.

**K-10 Battles and leaderboard.** As a player, I want to fight and climb the season ranking.
- [ ] When I call `POST /battles`, then the server picks an opponent with a close rating, simulates, stores seed and result, and applies Elo and reward in one transaction.
- [ ] `GET /battles/{id}` returns the same log as the original battle.
- [ ] `GET /leaderboards/season/current` returns the top 100 and my position.

### Shop

**K-11 Idempotent egg shop.** As a player, I want to open eggs without fear of being charged twice.
- [ ] Given enough gold, when I buy, then gold is deducted and I get a creature from the server drop table.
- [ ] Given the same `Idempotency-Key`, when I repeat the purchase, then I get the same response and gold is deducted once.
- [ ] Given insufficient gold, when I buy, then I get 409 `insufficient_gold` and nothing changes.
- [ ] Given a duplicate creature, then it converts into gold.

### Progress and integration

**K-12 Level up and idle.** As a player, I want to improve my creatures and collect what they generated without playing.
- [ ] Leveling up costs `50 x current level` in one transaction.
- [ ] Given I change the phone clock, when I claim idle, then the amount does not change: it uses server time, capped at 8 hours.

**K-13 End-to-end integration.** As a player, I want the game to use the real server.
- [ ] With `HttpGameApi` against local Docker the loop completes: login, idle, egg, team, battle and ranking.
- [ ] A PlayMode test walks that loop against the mock.

### Live ops and production

**K-14 Remote config.** As an operator, I want to change prices and events without shipping another version.
- [ ] Given I activate a new config version, when the client calls `GET /config`, then it receives the new values and the server charges with them.
- [ ] Given a config that is invalid by schema, then it is rejected and the active version does not change.
- [ ] Rolling back to the previous version is a single operation.

**K-15 Deploy.** As an operator, I want the API public and stable.
- [ ] A push to `main` with green tests builds the image and deploys it.
- [ ] `/health` returns 200 in production.
- [ ] A k6 read test records its p95 in the README.

### Portfolio

**K-16 README, video and case study.** As a candidate, I want to show the project in 2 minutes.
- [ ] README with architecture diagram, how to run it and a link to the ADRs.
- [ ] 90-second video of the full loop with the API in production.
- [ ] 3 CV bullets and a LinkedIn post.

## Art tasks (A-01 to A-04)

Art runs beside the MVP, never instead of a K story. It lives in `docs/art-direction.md` (style, prompts, tools). Art sessions happen on Tuesdays after that day's Unity story, and use the slack Tuesdays (5 and 12 Jan) first. Free tier only. Every session needs Juan's approval; he opens the browser or local session permission from the thread.

| ID | Task | Tool | Needs |
| --- | --- | --- | --- |
| A-01 | Generate and polish the 12 creatures (to generate: Ascuo, Marejo, Musgor; redo Pirofex; polish Brasito, Hidrel) | Scenario in the browser | Juan signs in; free credits available |
| A-02 | Same creatures, matched to the Scenario look, when its credits run out | Unity AI generators via a local Claude Code session | Remote Control approval; free tier in 6000.6.x confirmed |
| A-03 | Backgrounds and arena scenes (Home, Arena, Incubator) | Unity AI generators via a local Claude Code session | Remote Control approval |
| A-04 | Import approved art: PSB or PNG, portraits, atlas and Addressables group from the asset manifest | Unity | Approved A-01 to A-03 assets |

- [ ] A-01: Given a creature prompt from `docs/art-direction.md`, when it is generated, then it passes the approval checklist or is regenerated.
- [ ] A-01: Given an approved image, when it is saved, then it has the manifest file name (`crt_<element>_<name>`) and a 256 px portrait.
- [ ] A-02: Given the Scenario reference images, when a Unity AI result is judged, then it is accepted only if it keeps the style rules (no chibi, four legs, no Pokemon look).
- [ ] A-04: Given an approved portrait, when I open Collection, then the card shows it instead of text only.

## Out of the MVP

None of these enters before 26 January.

| ID | Story | Why later |
| --- | --- | --- |
| K-17 | Real-time battles with SignalR | Phase 2: adds netcode and rooms; pushes toward MMO and multiplayer |
| K-18 | Admin panel in Blazor | Phase 2: edits config and shows KPIs on the same API |
| K-19 | Link account with email or Google | Needed for real production, not for the portfolio |
| K-20 | KPI dashboard (retention, gold in circulation, win rate) | Depends on having traffic and the panel |
| K-21 | Juice and visual life on the screens (art direction itself is in `docs/art-direction.md`; assets are the A tasks) | Gameplay and visual life are picked up after the MVP |
