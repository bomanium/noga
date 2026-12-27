# Refilling the backlog

Asked 2026-12-27, when Next had one item left (room tone under acx) and Waiting one (the noise floor's meter).

## Which items are added to Next?

- **Releases and dependencies** (recommended): the README's download link, which leads to an empty Releases page, and
  the open Dependabot pull requests with FrameReader's and ShotDetector's newer releases.
- **The noise floor's meter** (recommended): moved from Waiting to Next, built in FrameReader, released, then judged
  under acx.
- **Folder sets in the UIs** (recommended): `noga serve` and `noga-app` check a folder as one set.
- Podcast profiles: the rest of issue #78.

**Answer: all four.** The order is the session's: what a visitor meets first, then the dependencies the later items
build on, then ACX finished, then the rest.

## Look outside the repository for new ideas too?

- Not now (recommended): the items above are enough work for now.
- Research too: delivery specifications Noga doesn't cover and what comparable tools check, as a short list to pick
  from before anything is added.

**Answer: research too.**

## Which of the research's ideas are added?

Found by comparing Noga with EBU's QC catalogue (qc.ebu.io, read directly) and Vidchecker's published check list;
broadcasters' and vendors' pages only through search summaries, their sites being blocked in the cloud environment.
Kept: what can be tested against FFmpeg.

- **HDR metadata** (recommended): the mastering display and MaxCLL/MaxFALL.
- **SVT and TV 2 Denmark templates** (recommended).
- **Tape dropouts** (recommended): signalstats' VREP and TOUT.
- Blockiness: blockdetect.
- Smaller checks: sync pops; audio languages and caption presence; or neither (recommended).

**Answer: all six**, the smaller two last.

Not offered: dialogue loudness (EBU R 128 s4 asks for programme loudness at most 5 LU above dialogue; FFmpeg has no
speech gating to check it against), IMF packages (too large for a cheap first pass) and flashing (parked,
[2026-11-06-as-11-parked.md](2026-11-06-as-11-parked.md)).
