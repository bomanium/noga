using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using Noga.Ffmpeg;
using Noga.Managed;

namespace Noga.Tests;

/// <summary>
/// The room tone at a track's head and tail (docs/decisions/2026-12-27-room-tone.md): its spans and the digital silence
/// in them against silencedetect, on both decoding paths, and how the acx profile judges them.
/// </summary>
public sealed class RoomToneTests : IDisposable
{
    readonly string _folder = Directory.CreateTempSubdirectory("noga-roomtone-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    static string N(double value) => value.ToString("0.######", CultureInfo.InvariantCulture);

    // Noise at -19 dB RMS for 4 s between a head and a tail of noise at roomTone dB RMS (white: its peaks 5 dB above);
    // null is digital silence.
    string Make(string name, double head, double tail, double? roomTone = -65, int channels = 1, params string[] output)
    {
        string file = Path.Combine(_folder, name);
        double room = roomTone is { } level ? Math.Pow(10, (level + 19) / 20) : 0;
        string source = $"anoisesrc=d={N(head + 4 + tail)}:r=44100:a=0.194:seed=5,asetnsamples=n=441,volume='if(gte(t,{N(head)})*lt(t,{N(head + 4)}),1,{N(room)})':eval=frame";
        Run(["-f", "lavfi", "-i", source, "-ac", channels.ToString(CultureInfo.InvariantCulture), .. output, file]);
        return file;
    }

    static void Run(string[] args)
    {
        var start = new ProcessStartInfo("ffmpeg") { RedirectStandardError = true, UseShellExecute = false };
        foreach (string arg in (string[])["-hide_banner", "-loglevel", "error", "-nostdin", "-y", .. args])
            start.ArgumentList.Add(arg);
        using var process = Process.Start(start)!;
        string log = process.StandardError.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, $"ffmpeg failed:\n{log}");
    }

    // silencedetect's spans on samples counted from 0 (asetpts), one still running at the end closed there by ffmpeg.
    static List<TimeRange> Silencedetect(string file, double level)
    {
        string log = FfmpegCli.Run(file, $"-map 0:a:0 -af asetpts=N/SR/TB,silencedetect=n={N(level)}dB:d=0.1");
        double Value(Match m) => double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        var starts = Regex.Matches(log, @"silence_start: (\S+)").Select(Value).ToList();
        var ends = Regex.Matches(log, @"silence_end: (\S+)").Select(Value).ToList();
        Assert.Equal(starts.Count, ends.Count);
        return [.. starts.Zip(ends, (s, e) => new TimeRange(s, e))];
    }

    static RoomTone AssertIsSilencedetects(string file, Measurements measured)
    {
        var tone = Assert.IsType<RoomTone>(measured.RoomTone);
        var quiet = Silencedetect(file, -45);
        var silent = Silencedetect(file, -90);
        AssertSpan(quiet[0], tone.Head);
        AssertSpan(quiet[^1], tone.Tail);
        var expected = silent.Where(s => s.End <= quiet[0].End + 0.001).ToList();
        Assert.Equal(expected.Count, tone.HeadSilences.Count);
        foreach (var (e, a) in expected.Zip(tone.HeadSilences))
            AssertSpan(e, a);
        expected = [.. silent.Where(s => s.Start >= quiet[^1].Start - 0.001)];
        Assert.Equal(expected.Count, tone.TailSilences.Count);
        foreach (var (e, a) in expected.Zip(tone.TailSilences))
            AssertSpan(e, a);
        return tone;
    }

    static void AssertSpan(TimeRange expected, TimeRange actual)
    {
        Assert.Equal(expected.Start, actual.Start, 0.001);
        Assert.Equal(expected.End, actual.End, 0.001);
    }

    static Finding Single(QcReport report, string check) => Assert.Single(report.Findings, f => f.Check == check);

    // An MP3 and a WAV, mono and stereo, room tone within 1 to 5 s: found where silencedetect finds it, and passed.
    [Theory]
    [InlineData("mono.mp3", 1, -65)]
    [InlineData("stereo.mp3", 2, -65)]
    [InlineData("loudest.mp3", 1, -60)]
    [InlineData("quietest.mp3", 1, -80)]
    [InlineData("stereo.wav", 2, -65)]
    public void RoomToneIsFoundAndPasses(string name, int channels, double level)
    {
        string file = Make(name, 1.5, 3, level, channels, name.EndsWith("mp3", StringComparison.Ordinal) ? ["-c:a", "libmp3lame", "-b:a", "192k"] : ["-c:a", "pcm_s24le"]);

        var measured = FfmpegMeasurer.Measure(file, Profiles.AcxMaster);
        var tone = AssertIsSilencedetects(file, measured);
        var report = Profiles.AcxMaster.Evaluate(measured);

        Assert.Equal(1.5, tone.Head.Duration, 0.05);
        Assert.Equal(3, tone.Tail.Duration, 0.05);
        Assert.Empty(tone.HeadSilences);
        Assert.Empty(tone.TailSilences);
        Assert.Equal(Severity.Pass, Single(report, "room-tone.head").Severity);
        Assert.Equal("Room tone at the head for 1.5 s (1 to 5 s)", Single(report, "room-tone.head").Message);
        Assert.Equal(Severity.Pass, Single(report, "room-tone.tail").Severity);
        Assert.Equal(Profiles.AcxMaster.RoomToneFilter, Single(report, "room-tone.tail").CheckedAgainst);
        Assert.DoesNotContain(report.Findings, f => f.Check == "room-tone.silence");
    }

    // Under 1 s warns, over 5 s fails, none at all warns.
    [Fact]
    public void ShortWarnsAndLongFails()
    {
        string wav = Make("short-long.wav", 0.4, 5.6);
        string none = Make("none.wav", 0, 2);

        var measured = FfmpegMeasurer.Measure(wav, Profiles.AcxMaster);
        AssertIsSilencedetects(wav, measured);
        var report = Profiles.AcxMaster.Evaluate(measured);
        var noHead = Profiles.AcxMaster.Evaluate(FfmpegMeasurer.Measure(none, Profiles.AcxMaster));

        Assert.Equal(Severity.Warning, Single(report, "room-tone.head").Severity);
        Assert.Equal(Severity.Failure, Single(report, "room-tone.tail").Severity);
        Assert.Equal(Severity.Warning, Single(noHead, "room-tone.head").Severity);
        Assert.Equal("No room tone at the head (1 to 5 s)", Single(noHead, "room-tone.head").Message);
        Assert.Equal(Severity.Pass, Single(noHead, "room-tone.tail").Severity);
    }

    // Digital silence instead of room tone, as MP3 and WAV: long enough, but each end warns.
    [Theory]
    [InlineData("silent.mp3")]
    [InlineData("silent.wav")]
    public void DigitalSilenceWarns(string name)
    {
        string file = Make(name, 1.5, 2, roomTone: null);

        var measured = FfmpegMeasurer.Measure(file, Profiles.AcxMaster);
        AssertIsSilencedetects(file, measured);
        var report = Profiles.AcxMaster.Evaluate(measured);

        Assert.Equal(Severity.Pass, Single(report, "room-tone.head").Severity);
        var silences = report.Findings.Where(f => f.Check == "room-tone.silence").ToList();
        Assert.Equal(2, silences.Count);
        Assert.All(silences, f => Assert.Equal(Severity.Warning, f.Severity));
        Assert.StartsWith("Digital silence for ", silences[0].Message, StringComparison.Ordinal);
        Assert.Contains("of the head", silences[0].Message, StringComparison.Ordinal);
        Assert.Contains("of the tail", silences[1].Message, StringComparison.Ordinal);
        Assert.Equal(Profile.DigitalSilenceFilter, silences[0].CheckedAgainst);
    }

    // The managed path finds what silencedetect and the FFmpeg path find in an MP4.
    [Fact]
    public void BothPathsFindTheSame()
    {
        string sound = Make("sound.wav", 1.2, 2);
        string file = Path.Combine(_folder, "clip.mp4");
        Run(["-f", "lavfi", "-i", "testsrc2=s=320x240:r=25:d=7.2", "-i", sound, "-c:v", "libx264", "-pix_fmt", "yuv420p", "-c:a", "aac", "-b:a", "192k", file]);
        Assert.True(ManagedMeasurer.CanMeasure(file));

        var managed = AssertIsSilencedetects(file, ManagedMeasurer.Measure(file, Profiles.AcxMaster));
        var ffmpeg = AssertIsSilencedetects(file, FfmpegMeasurer.Measure(file, Profiles.AcxMaster));

        AssertSpan(ffmpeg.Head, managed.Head);
        AssertSpan(ffmpeg.Tail, managed.Tail);
    }

    // Nothing above the level anywhere: one failure, not two ends of the same span.
    [Fact]
    public void ATrackWithoutSpeechFails()
    {
        string file = Path.Combine(_folder, "quiet.wav");
        Run(["-f", "lavfi", "-i", "anoisesrc=d=3:r=44100:a=0.001:seed=5", file]);

        var report = Profiles.AcxMaster.Evaluate(FfmpegMeasurer.Measure(file, Profiles.AcxMaster));

        var finding = Assert.Single(report.Findings, f => f.Check.StartsWith("room-tone.", StringComparison.Ordinal));
        Assert.Equal(Severity.Failure, finding.Severity);
        Assert.Equal("No speech: nothing in the track reaches -45 dBFS", finding.Message);
    }

    // Judged at the report's precision, 0.1 s: what an encoder pads passes.
    [Theory]
    [InlineData(0.94, Severity.Warning)]
    [InlineData(0.96, Severity.Pass)]
    [InlineData(5.04, Severity.Pass)]
    [InlineData(5.06, Severity.Failure)]
    public void TheLengthIsJudgedAsShown(double seconds, Severity expected)
    {
        var tone = RoomTone.From([new TimeRange(0, seconds), new TimeRange(58, 60)], [], 60);
        var measured = new Measurements { Duration = 60, RateNumerator = 25, RateDenominator = 1, RoomTone = tone };

        Assert.Equal(expected, Single(Profiles.Acx.Evaluate(measured), "room-tone.head").Severity);
        Assert.DoesNotContain(Profile.EbuR128.Evaluate(measured).Findings, f => f.Check.StartsWith("room-tone.", StringComparison.Ordinal));
    }

    [Fact]
    public void AProfileFileSetsTheRoomTone()
    {
        var profile = Profiles.Read("""{ "name": "x", "basedOn": "acx", "roomToneLevel": -40, "minRoomTone": 0.5, "maxRoomTone": 3 }""");

        Assert.Equal((-40, 0.5, 3), (profile.RoomToneLevel, profile.MinRoomTone, profile.MaxRoomTone));
        Assert.Null(Profile.EbuR128.RoomToneLevel);
        foreach (string json in (string[])["""{ "name": "x", "roomToneLevel": 1 }""", """{ "name": "x", "minRoomTone": 1 }""", """{ "name": "x", "basedOn": "acx", "minRoomTone": 6 }"""])
            Assert.Throws<ArgumentException>(() => Profiles.Read(json));
    }
}
