# 2026-12-01: creature catalog and local Collection

**Lane:** Unity
**Stories / tasks:** K-02
**PRs:** pending

## What was done
- `CreatureDefinition` and `CreatureCatalog` ScriptableObjects in `Kindred.Data`; 12 creatures across 4 elements and 4 rarities.
- `CollectionModel` (plain C#) joins the catalog with the owned creatures into one entry per species: owned or locked.
- `CollectionScreen` (UI Toolkit, built in code) shows a grid of cards; locked ones are disabled and tapping an owned one shows level, HP, Attack and Speed.
- `Bootstrap` wires catalog, a local owned list and the screen. The owned list is a stand-in until `IGameApi` (K-05).
- Tests: EditMode for the model and the catalog asset, PlayMode for the Boot scene.

## Why
- **ScriptableObjects for species data**: designers edit assets, no code changes, and the same ids will match the server catalog later.
- **Model separate from the view**: the join logic is testable in EditMode without a scene; the screen only draws.
- **Integer stats** (`StatsAt(level)` adds 10% of base per level): the simulator is integer-only, so the client shows the same numbers the server will use.
- **UI Toolkit in code, no UXML**: fewest assets for a single screen; it can move to UXML when screens grow.
- Rejected: a `ScriptableObject` event channel and a view-model layer; too much for one screen.

## What I learned
- Unity 6.6 compiles C# 9, so no file-scoped namespaces.
- `Configure` helpers guarded by `UNITY_EDITOR` let tests build ScriptableObjects in memory without exposing setters at runtime.

## Not done / deferred
- Real art and icons: cards are text only.
- Owned creatures come from the Bootstrap inspector, not from a save or the server.
- No Android build or device test.

## Next step
Tue 8 Dec: K-03, battle player from a JSON log.
