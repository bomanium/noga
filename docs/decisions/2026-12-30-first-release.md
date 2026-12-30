# The first release

Asked 2026-12-30: the README's install section leads to the Releases page, and the repository had neither a release nor
a tag. Pushing a tag makes CI publish the archives and installers at once
([2026-11-01-release-workflow.md](2026-11-01-release-workflow.md)).

Choices:

1. Release v0.1.0-alpha.3 (recommended): FrameReader 2.29.0 and ShotDetector 3.31.0 first, so the first download has
   current libraries, then the version, the tag and a check of what was published. A pre-release.
2. Release v0.1.0-alpha.2 now: main as it was, the libraries afterwards. A pre-release.
3. Release v0.1.0: the libraries first, then a version without the suffix, which GitHub shows as the latest release.
4. No release yet: the README says Noga is built from source until there is one.

Answer: 1.
