# Starting a release by hand

Asked 2026-12-31: the release job ([2026-11-01-release-workflow.md](2026-11-01-release-workflow.md)) started only when
a `v*` tag was pushed, which cloud sessions can't do, so v0.1.0-alpha.3 was on main with nothing to publish it.

Choices:

1. A manual trigger (recommended): CI run by hand on main takes the version from Directory.Build.props, runs the same
   build and tests, then makes the tag and the release. The owner presses Run workflow, or asks a session to start it.
   Pushing a tag still works.
2. The same trigger, only ever pressed by the owner.
3. Tags only, pushed from the owner's computer.

Answer: 1.

To release: set Version in Directory.Build.props in a PR, merge it, then run CI on main (Actions, CI, Run workflow, or
`gh api -X POST repos/bomanium/noga/actions/workflows/ci.yml/dispatches -f ref=main`). It stops at once on another
branch or when the version is tagged already.
