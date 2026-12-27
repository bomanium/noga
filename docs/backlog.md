# Backlog

What Noga does next, in priority order. Three sections: **Next** (open work, the first item first), **Waiting**
(items that wait on the owner or an outside event) and **Maybe** (ideas not committed to). Update a status when work
starts or lands; add an item when a gap turns up, with why it matters. An item moves to
[backlog-done.md](backlog-done.md) when it is Done, Dropped or Won't do. Design questions go to [decisions/](decisions/).

Status: **Open**, **In progress**, **Waiting**, **Maybe**; finished (in backlog-done.md): **Done**, **Dropped**,
**Won't do**.

## Next

- A download that exists: the README sends people to the Releases page, and the repository has neither a release nor a
  tag. Tag one (which version is asked first), or say in the README that Noga is built from source until then
  - Why: Noga is public since 2026-11-05 and its install section leads to an empty page
  - Status: Open

- Dependencies caught up: the five open Dependabot pull requests (ManagedCodecs 0.19.0, #88; Microsoft.NET.Test.Sdk,
  #89; xunit.v3 4, #90; Avalonia, #92, and Avalonia.Headless.XUnit, #93), and FrameReader 2.29.0 with ShotDetector
  3.31.0
  - Why: #90 and #92 fail CI and won't land by themselves: xunit.v3 4 wants `dotnet test` on Microsoft.Testing.Platform,
    and Avalonia's four packages probably have to move together, as they did to 12.1.6. ManagedCodecs is fifteen minor
    versions behind
  - Status: Open

- Room tone at the head and tail of a spoken-word file: quiet, but not digital silence, for 1 to 5 s (ACX's figures;
  its blog says 0.5 to 1 s at the head), judged under acx
  - Why: ACX asks for it in each file (decisions/2026-11-09-acx-profile.md); silences and each channel's RMS are
    measured already, so it needs a profile threshold and a reading of where the first and last words are
  - Status: Open

- The noise floor under acx: a meter in FrameReader (bisforboman/FrameReader) for the RMS of a track's quietest 500 ms
  (digital silence left out) and its release, then `Profile.MaxNoiseFloor` (-60 dB under acx) judged as
  `level.noise-floor`, checked against astats' per-window RMS
  - Why: ACX asks for a noise floor no higher than -60 dB RMS, and astats' own "Noise floor" is a 50 ms peak, -∞ at
    any digital silence; the owner chose a new meter, which belongs in FrameReader (decisions/2026-11-09-noise-floor.md).
    It waited on a release there, but FrameReader 2.29.0 has no such meter: nobody builds it unless this item does
  - Status: Open

- A folder as one set in `noga serve` and `noga-app`: the set's verdict and its report, as `noga check FOLDER` writes
  them
  - Why: both queue a folder's files as separate checks, so a book's format and levels are compared only on the command
    line (decisions/2026-11-15-set-check.md)
  - Status: Open

- Podcast profiles (issue #78): the podcast platforms' current loudness targets and true-peak limits read from their
  own pages, then a profile for each that differs
  - Why: the half of the issue that isn't built; the targets weren't found when it was filed
  - Status: Open

- HDR metadata: the mastering display (SMPTE ST 2086) and MaxCLL/MaxFALL reported, and required by a profile's
  `format`; a PQ file without them said so. Checked against ffprobe's side data
  - Why: Noga names PQ and HLG but not the values that go with PQ, which YouTube asks for and Vidchecker checks
    (decisions/2026-12-27-backlog-refill.md)
  - Status: Open

- Profile templates for SVT and TV 2 Denmark, from their published delivery specifications, each figure with the
  document's version and section
  - Why: today's three templates are generic starting points. The originals must be read first: b2b.svt.se and
    producent.tv2.dk are blocked in the cloud environment, and search summaries have TV 2's 2024 English and Danish
    versions giving different true-peak limits (-3 and -1 dBTP)
  - Status: Open

- Tape dropouts in digitised video (EBU QC 0039B): repeated lines and stray pixels, checked against signalstats' VREP
  and TOUT
  - Why: archives are among those Noga is for, and nothing it measures now sees a tape fault. The meter belongs in
    FrameReader (decisions/2026-11-07-switching-to-framereaders-meters.md)
  - Status: Open

- Blockiness (EBU QC 0023B): visible compression blocks, checked against blockdetect; the threshold tuned on the open
  films and on generated low-bitrate files before it warns
  - Why: it finds a heavily compressed source inside a high-quality file, which the format can't show; a careless
    threshold would warn about good files. The meter belongs in FrameReader
  - Status: Open

- Sync pops before and after the programme (EBU QC 0027B, 0028B), as part of what a profile's head and tail ask for
  - Why: the head and tail are judged for bars, tone and black, not for the pop that shows picture and sound in sync
  - Status: Open

- Each audio track's language tag, and whether captions or subtitles are there, reported and required by a profile's
  `format` (EBU QC 0094W, 0248B). Checked against ffprobe; presence only, not whether they are right
  - Why: with several tracks measured, the report doesn't say which language each is tagged as, nor that captions are
    missing
  - Status: Open

## Waiting

Nothing.

## Maybe

- The shots from the picture pass's frames on the FFmpeg path, for the formats ShotDetector's frame source takes
  (yuv420p, yuv422p and their full-range forms, yuv420p10le: DNxHR SQ, H.264 in MOV or with several audio tracks)
  - Why: the shots decode the video a second time, the largest piece of work left in a check now that the meters run
    side by side (docs/notes/performance.md); ProRes HQ (yuv422p10le) can't, so it would not speed up the main case
  - Status: Maybe

- AS-11 UK metadata in MXF; flashing (PSE) only as an indicative warning, as FFmpeg has nothing to check it against
  - Why: the rest of the 2026-11-03 review's delivery checks; the owner took the others first
    (decisions/2026-11-05-av-lengths.md). FFmpeg's MXF reader skips descriptive metadata, so ffprobe gives none of
    AS-11's fields: it would be read by Noga and checked against MediaInfo, on files made with BBC's bmx
    (decisions/2026-11-06-as-11-parked.md)
  - Status: Maybe (parked 2026-11-06)

- The desktop app's next steps: macOS (osx-arm64, signed and notarised), code signing on Windows
  - Why: decisions/2026-11-01-desktop-app.md shipped noga-app in the release folders, unsigned; the icon, a Linux
    desktop entry (decisions/2026-11-02-app-icon.md, 2026-11-02-app-icon-wiring.md) and installers (a setup.exe and an
    AppImage: decisions/2026-11-02-installers.md) are done
  - Status: Maybe

- A macOS (osx-arm64) release
  - Why: FrameReader.Native has an osx-arm64 package; CI can't run it (ubuntu only, macOS minutes cost 10x, and qemu
    doesn't run macOS binaries), and macOS wants a signed, notarised binary. Linux arm64 is done
    (decisions/2026-11-03-linux-arm64.md)
  - Status: Maybe

- Code signing for the Windows build
  - Why: an unsigned noga.exe or setup.exe from a download is blocked or warned about by SmartScreen; signing would
    also allow an MSIX (decisions/2026-11-02-installers.md)
  - Status: Maybe

- The AVC patent pool before selling
  - Why: Software with an H.264 decoder falls under the Via LA AVC pool (the first 100,000 units a year carry no
    royalty, then $0.20 a unit). Check the current terms, and whether decoding through FFmpeg's libraries changes it,
    before the first sale (docs/notes/origin.md)
  - Status: Maybe

- Captions' content (timing, text) and ad markers; whether captions are there at all is in Next
  - Why: Out of scope at first (docs/notes/origin.md); what customers ask for after the first version decides which
  - Status: Maybe

- ARIB TR-B32 1.7's chapter 2 checked against arib-tr-b32
  - Why: decisions/2026-11-02-op59-arib-figures.md read the English edition, 1.5-E1 (2016); 1.7 (2026-09-10) is in
    Japanese and sold to non-members, and its amendment notes don't mention changing the target, tolerance or true peak
  - Status: Maybe
