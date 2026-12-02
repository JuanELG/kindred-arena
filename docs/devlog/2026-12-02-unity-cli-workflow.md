# 2026-12-02: Unity CLI 1.0 in the local workflow

**Lane:** Docs / workflow
**Stories / tasks:** none (tooling)
**PRs:** this PR

## What was done
- Read the Unity CLI 1.0 announcement and the official Unity CLI skill.
- Added a "Unity CLI 1.0 in local sessions" section to `docs/workflow.md` with the commands for tests, Android builds, editors and the live Editor.

## Why
Local Remote Control sessions should use `unity test` and `unity build` (stable, parseable, clear exit codes) instead of raw Editor flags. Alternative rejected: keep raw flags, which have no stable output or exit-code contract.

## What I learned
- `unity test` exits `8` when tests ran and failed, and `6` when no verdict was produced, so CI can retry infrastructure failures but never failing tests.
- `--affected` runs the whole suite when the project uses Addressables, so it helps little here.
- `unity test` refuses a project that is open in an Editor.

## Not done / deferred
- Commands were not run on Juan's PC; they come from the docs and the skill. Unity CI stays deferred.

## Next step
Verify `unity --version` and `unity test` in the next local Unity session (Tuesday 8 Dec).
