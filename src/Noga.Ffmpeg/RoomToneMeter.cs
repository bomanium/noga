using FrameReader;

namespace Noga.Ffmpeg;

/// <summary>
/// A track's room tone at the head and the tail (docs/decisions/2026-12-27-room-tone.md), from its decoded samples on
/// both paths: two of FrameReader's SilenceFinders (silencedetect's arithmetic), one at the profile's level and one at
/// digital silence's.
/// </summary>
public sealed class RoomToneMeter
{
    readonly SilenceFinder _quiet;
    readonly SilenceFinder _silent;
    readonly int _sampleRate;
    readonly int _channels;
    long _samples;

    /// <summary>A meter of interleaved samples, quiet being every sample under <paramref name="level"/> dBFS.</summary>
    public RoomToneMeter(int sampleRate, int channels, double level)
    {
        _sampleRate = sampleRate;
        _channels = channels;
        var shortest = TimeSpan.FromSeconds(RoomTone.Shortest);
        _quiet = new SilenceFinder(sampleRate, channels, level, shortest);
        _silent = new SilenceFinder(sampleRate, channels, RoomTone.SilenceLevel, shortest);
    }

    /// <summary>The meter <paramref name="profile"/> asks for; null when it has no room tone level.</summary>
    public static RoomToneMeter? For(Profile profile, int sampleRate, int channels)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return profile.RoomToneLevel is { } level ? new RoomToneMeter(sampleRate, channels, level) : null;
    }

    /// <summary>The next samples, interleaved.</summary>
    public void Add(ReadOnlySpan<float> samples)
    {
        _quiet.Add(samples);
        _silent.Add(samples);
        _samples += samples.Length / _channels;
    }

    /// <summary>The room tone, once every sample is added.</summary>
    public RoomTone Finish() => RoomTone.From(Spans(_quiet), Spans(_silent), (double)_samples / _sampleRate);

    List<TimeRange> Spans(SilenceFinder finder) => [.. finder.Finish().Select(s => new TimeRange((double)s.StartSample / _sampleRate, (double)s.EndSample / _sampleRate))];
}
