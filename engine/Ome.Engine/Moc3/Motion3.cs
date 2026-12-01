using System.Globalization;
using System.Text.Json;

namespace Ome.Engine.Moc3;

/// <summary>What a motion's curve drives (<c>Target</c>).</summary>
public enum Motion3Target
{
    Model,
    Parameter,
    PartOpacity,
}

/// <summary>A segment's kind, the number its <c>Segments</c> entry gives, truncated.</summary>
public enum Motion3SegmentKind
{
    Linear = 0,
    Bezier = 1,
    Stepped = 2,
    InverseStepped = 3,
}

/// <summary>A curve: its target and id, its own fades (-1 for none) and its segments (first and count).</summary>
public sealed record Motion3Curve(Motion3Target Target, string Id, float FadeInTime, float FadeOutTime, int SegmentBegin,
                                  int SegmentCount);

/// <summary>A motion file (<c>.MOTION3.JSON</c>) as the Framework's parse leaves it
/// (<c>cubism_CubismMotion_parse@0x570610</c>; docs/engine-re.md, "4.85Q's Live2D", "The motions"): every number a float
/// rounded once from its text, as the parser's <c>strtof</c> gives it. Immutable; a playing motion's own fades and loop
/// flag live in <c>Motion3Queue</c>'s entries.</summary>
public sealed class Motion3
{
    /// <summary><c>Meta.Duration</c> in seconds.</summary>
    public float Duration { get; init; }
    /// <summary><c>Meta.Loop</c>.</summary>
    public bool Loop { get; init; }
    /// <summary><c>Meta.Fps</c>.</summary>
    public float Fps { get; init; }
    /// <summary><c>Meta.FadeInTime</c> and <c>Meta.FadeOutTime</c>, 1 second when absent or negative.</summary>
    public float FadeInTime { get; init; } = 1f;
    public float FadeOutTime { get; init; } = 1f;
    public required Motion3Curve[] Curves { get; init; }
    /// <summary>Each segment's kind and first point; its points run from there, one for a linear or stepped segment
    /// and three for a bezier, after that first point.</summary>
    public required Motion3SegmentKind[] SegmentKinds { get; init; }
    public required int[] SegmentPoints { get; init; }
    /// <summary>The points' times and values, every curve's in turn.</summary>
    public required float[] Times { get; init; }
    public required float[] Values { get; init; }

    /// <summary>A curve's value at <paramref name="time"/> seconds into the motion
    /// (<c>cubism_CubismMotion_evaluate_curve@0x570290</c>): the first segment whose last point lies after the time
    /// gives it; with none, the last point of the curve's last segment does (of the motion's first point for a curve
    /// with no segment, as native reads it).</summary>
    public float Evaluate(Motion3Curve curve, float time)
    {
        int last = 0;
        for (int s = curve.SegmentBegin, end = s + curve.SegmentCount; s < end; s++)
        {
            int first = SegmentPoints[s];
            last = first + (SegmentKinds[s] == Motion3SegmentKind.Bezier ? 3 : 1);
            if (time < Times[last]) return EvaluateSegment(s, time);
        }
        return Values[last];
    }

    private float EvaluateSegment(int segment, float time)
    {
        int p = SegmentPoints[segment];
        switch (SegmentKinds[segment])
        {
            case Motion3SegmentKind.Linear:
            {
                // cubism_motion_segment_linear@0x5705c0: r = max(0, (t - t0) / (t1 - t0)), then r (v1 - v0) + v0.
                float r = MaxZero((time - Times[p]) / (Times[p + 1] - Times[p]));
                return r * (Values[p + 1] - Values[p]) + Values[p];
            }
            case Motion3SegmentKind.Bezier:
            {
                // cubism_motion_segment_bezier@0x56f660: r over the whole span, then (b - a) r + a in de Casteljau's
                // steps, in the instructions' order.
                float r = MaxZero((time - Times[p]) / (Times[p + 3] - Times[p]));
                float v0 = Values[p], v1 = Values[p + 1], v2 = Values[p + 2], v3 = Values[p + 3];
                float p23 = (v3 - v2) * r + v2;
                float p12 = (v2 - v1) * r + v1;
                float p01 = (v1 - v0) * r + v0;
                float p123 = (p23 - p12) * r + p12;
                float p012 = (p12 - p01) * r + p01;
                return (p123 - p012) * r + p012;
            }
            case Motion3SegmentKind.Stepped:
                return Values[p];                   // cubism_motion_segment_stepped@0x5716f0
            default:
                return Values[p + 1];               // cubism_motion_segment_inverse_stepped@0x570570
        }
    }

    // MAXSS with 0 as its destination: 0 when 0 > r, else r (a NaN passes).
    private static float MaxZero(float r) => 0f > r ? 0f : r;

    /// <summary>The Framework's sine ease (<c>cubism_ease_sine@0x567290</c>): 0 below 0, 1 above 1, else
    /// <c>0.5 - cos(π x) × 0.5</c>, with <c>π x</c> a float, the cosine in double rounded to a float, and the rest in
    /// floats.</summary>
    public static float EaseSine(float x)
    {
        if (x < 0f) return 0f;
        if (x > 1f) return 1f;
        float c = (float)Math.Cos(MathF.PI * x);
        return 0.5f - c * 0.5f;
    }
}

/// <summary>A motion file the port refuses: one that is no JSON, or whose shape the parse would not take.</summary>
public sealed class Motion3FormatException(string message) : FormatException(message);

/// <summary>Reads a <c>.MOTION3.JSON</c> as <c>cubism_CubismMotion_parse@0x570610</c> does. The parse sizes its arrays
/// by <c>Meta</c>'s counts and fills them from the curves, so a file whose curves hold more than the counts say is
/// refused, where native would write past them.</summary>
public static class Motion3Reader
{
    public static Motion3 Read(byte[] data, string name)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(data, new JsonDocumentOptions
            {
                AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip,
            });
            return Read(document.RootElement, name);
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or KeyNotFoundException
                                              or FormatException and not Motion3FormatException)
        {
            throw new Motion3FormatException($"{name}: {exception.Message}");
        }
    }

    private static Motion3 Read(JsonElement root, string name)
    {
        JsonElement meta = root.GetProperty("Meta");
        int curveCount = (int)Number(meta.GetProperty("CurveCount"));
        int segmentCount = (int)Number(meta.GetProperty("TotalSegmentCount"));
        int pointCount = (int)Number(meta.GetProperty("TotalPointCount"));
        var curves = new List<Motion3Curve>();
        var kinds = new List<Motion3SegmentKind>();
        var firsts = new List<int>();
        var times = new List<float>();
        var values = new List<float>();
        foreach (JsonElement curve in root.GetProperty("Curves").EnumerateArray())
        {
            string targetName = curve.GetProperty("Target").GetString() ?? "";
            Motion3Target target = targetName switch
            {
                "Model" => Motion3Target.Model,
                "Parameter" => Motion3Target.Parameter,
                "PartOpacity" => Motion3Target.PartOpacity,
                _ => throw new Motion3FormatException($"{name}: a curve's target is {targetName}"),
            };
            string id = curve.GetProperty("Id").GetString() ?? "";
            float fadeIn = curve.TryGetProperty("FadeInTime", out JsonElement curveIn) ? Number(curveIn) : -1f;
            float fadeOut = curve.TryGetProperty("FadeOutTime", out JsonElement curveOut) ? Number(curveOut) : -1f;
            float[] segments = curve.GetProperty("Segments").EnumerateArray().Select(Number).ToArray();
            if (segments.Length < 2) throw new Motion3FormatException($"{name}: curve {id} has no first point");
            int segmentBegin = kinds.Count;
            times.Add(segments[0]);
            values.Add(segments[1]);
            for (int i = 2; i < segments.Length;)
            {
                var kind = (Motion3SegmentKind)(int)segments[i];
                int points = kind switch
                {
                    Motion3SegmentKind.Linear or Motion3SegmentKind.Stepped or Motion3SegmentKind.InverseStepped => 1,
                    Motion3SegmentKind.Bezier => 3,
                    _ => throw new Motion3FormatException($"{name}: curve {id} has a segment of kind {segments[i]}"),
                };
                if (i + 1 + 2 * points > segments.Length)
                    throw new Motion3FormatException($"{name}: curve {id}'s last segment is cut short");
                kinds.Add(kind);
                firsts.Add(times.Count - 1);
                for (int k = 0; k < points; k++)
                {
                    times.Add(segments[i + 1 + 2 * k]);
                    values.Add(segments[i + 2 + 2 * k]);
                }
                i += 1 + 2 * points;
            }
            curves.Add(new Motion3Curve(target, id, fadeIn, fadeOut, segmentBegin, kinds.Count - segmentBegin));
        }
        if (curves.Count > curveCount || kinds.Count > segmentCount || times.Count > pointCount)
            throw new Motion3FormatException($"{name}: its curves hold more than its Meta counts");
        return new Motion3
        {
            Duration = Number(meta.GetProperty("Duration")),
            Loop = meta.TryGetProperty("Loop", out JsonElement loop) && loop.ValueKind == JsonValueKind.True,
            Fps = meta.TryGetProperty("Fps", out JsonElement fps) ? Number(fps) : 0f,
            FadeInTime = Fade(meta, "FadeInTime"),
            FadeOutTime = Fade(meta, "FadeOutTime"),
            Curves = curves.ToArray(),
            SegmentKinds = kinds.ToArray(),
            SegmentPoints = firsts.ToArray(),
            Times = times.ToArray(),
            Values = values.ToArray(),
        };
    }

    // Meta's fades: 1 when absent or negative.
    private static float Fade(JsonElement meta, string key)
        => meta.TryGetProperty(key, out JsonElement value) && Number(value) is var fade && fade >= 0f ? fade : 1f;

    // A number as strtof reads its text: rounded once to a float (.NET's parse rounds correctly, as the UCRT's does).
    private static float Number(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Number)
            throw new Motion3FormatException($"{element.GetRawText()} is not a number");
        return float.Parse(element.GetRawText(), NumberStyles.Float, CultureInfo.InvariantCulture);
    }
}
