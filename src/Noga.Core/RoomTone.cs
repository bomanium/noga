namespace Noga;

/// <summary>
/// The quiet before a track's first sound and after its last (docs/decisions/2026-12-27-room-tone.md): the spans at the
/// head and the tail where every sample stays under <c>Profile.RoomToneLevel</c> (seconds; empty when there is none),
/// and the digital silences within each.
/// </summary>
public sealed record RoomTone(TimeRange Head, TimeRange Tail, IReadOnlyList<TimeRange> HeadSilences, IReadOnlyList<TimeRange> TailSilences)
{
    /// <summary>The shortest quiet, and the shortest digital silence, counted (seconds): an MP3's encoder padding is shorter.</summary>
    public const double Shortest = 0.1;

    /// <summary>What counts as digital silence (dBFS): samples of 0, or one step of 16 bits (-90.3 dBFS).</summary>
    public const double SilenceLevel = -90;

    /// <summary>Whether nothing in the track is above the level: its head is its tail.</summary>
    public bool Throughout => Head.Duration > 0 && Head == Tail;

    /// <summary>
    /// The room tone of a track of <paramref name="duration"/> seconds, from its <paramref name="quiet"/> spans and its
    /// digital <paramref name="silences"/> (silencedetect's, at the two levels).
    /// </summary>
    public static RoomTone From(IReadOnlyList<TimeRange> quiet, IReadOnlyList<TimeRange> silences, double duration)
    {
        ArgumentNullException.ThrowIfNull(quiet);
        ArgumentNullException.ThrowIfNull(silences);

        // With several channels silencedetect's start can be a sample late.
        const double Edge = 0.001;
        var head = quiet.FirstOrDefault(q => q.Start <= Edge);
        var tail = quiet.LastOrDefault(q => q.End >= duration - Edge);
        return new RoomTone(head, tail, Within(head), Within(tail));

        IReadOnlyList<TimeRange> Within(TimeRange span) => span.Duration <= 0 ? [] : [.. silences.Where(s => s.Start >= span.Start - Edge && s.End <= span.End + Edge)];
    }
}
