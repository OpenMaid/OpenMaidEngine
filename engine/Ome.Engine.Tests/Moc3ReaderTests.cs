using System.Text;
using Ome.Engine.Moc3;
using Xunit;

namespace Ome.Engine.Tests;

// The .MOC3 and motion3 JSON readers (cubism3 design §3.2, §5), on files the tests write: native's revive
// (cubism_core_revive_moc@0x5819b0) and the Framework's motion parse (cubism_CubismMotion_parse@0x570610).
public sealed class Moc3ReaderTests
{
    // A part, a rotation, a warp under it and a mesh under the warp, keyed on one parameter's two keys.
    internal static Moc3TestWriter Small()
    {
        var w = new Moc3TestWriter();
        w.Parameters.Add(new("ParamA", -1f, 1f, 0f));
        w.Bindings.Add(new());                                       // binding 0: no parameter, one keyform
        w.Bindings.Add(new((0, [-1f, 1f])));                         // binding 1: ParamA at -1 and 1
        w.Parts.Add(new("PartA", 0, [500f]));
        w.Deformers.Add(new("Rot", 1, 0, -1, Rotation:
        [
            new(1f, -10f, 0f, 0f, 1f), new(1f, 10f, 0f, 0f, 1f),
        ]));
        w.Deformers.Add(new("Warp", 0, 0, 0, Rows: 1, Columns: 1, Warp:
        [
            new(1f, [-0.5f, -0.5f, 0.5f, -0.5f, -0.5f, 0.5f, 0.5f, 0.5f]),
        ]));
        w.Meshes.Add(new("Mesh", 0, 0, 1, Uvs: [0f, 0f, 1f, 0f, 0f, 1f], Triangles: [0, 1, 2],
                         Keyforms: [new(1f, 500f, [0f, 0f, 1f, 0f, 0f, 1f])], Flags: 5));
        return w;
    }

    [Fact]
    public void AModelReadsWithItsTrianglesAsTheCoreDrawsThemAndItsUvsAsTheFileHasThem()
    {
        Moc3Model model = Moc3Reader.Read(Small().Build(), "small");

        Assert.Equal(2, model.Version);
        Assert.Equal((100f, 200f, 200f), (model.PixelsPerUnit, model.CanvasWidth, model.CanvasHeight));
        Assert.Equal(2f, model.CanvasHeightUnits);
        Assert.Equal(["PartA"], model.PartIds);
        Assert.Equal(["Rot", "Warp"], model.DeformerIds);
        Assert.Equal([Moc3DeformerKind.Rotation, Moc3DeformerKind.Warp], model.DeformerKinds);
        Assert.Equal([0, 0], model.DeformerSpecifics);
        Assert.Equal([-1, 0], model.DeformerParents);
        Assert.Equal([true], model.WarpCorners);
        Assert.Equal([-10f, 10f], model.RotationKeyformAngles);
        Assert.Equal(Moc3MeshFlags.Additive | Moc3MeshFlags.DoubleSided, model.MeshFlags[0]);
        Assert.Equal([0, 1, 2], model.Indices.Select(i => (int)i));
        Assert.Equal([0f, 0f, 1f, 0f, 0f, 1f], model.Uvs);
        Assert.Equal([0], model.DrawOrderMeshes);
        Assert.Equal(500, model.DrawOrderMaximum);
        Assert.Equal(0, model.ParameterIndex("ParamA"));
        Assert.Equal(1, model.KeyformBindingCounts[1]);
        Assert.Equal([-1f, 1f], model.Keys);
    }

    [Fact]
    public void AVersionOneFileHasNoCornerFlags()
    {
        Moc3TestWriter w = Small();
        w.Version = 1;

        Assert.Equal([false], Moc3Reader.Read(w.Build(), "v1").WarpCorners);
    }

    [Theory]
    [InlineData("magic")]
    [InlineData("size")]
    [InlineData("version 4")]
    [InlineData("version 3")]
    [InlineData("big-endian")]
    [InlineData("glue")]
    [InlineData("repeat")]
    [InlineData("canvas flag")]
    [InlineData("part object")]
    [InlineData("second group")]
    [InlineData("index")]
    [InlineData("keyforms")]
    [InlineData("mask")]
    [InlineData("section")]
    public void TheReaderRefusesWhatTheCoreRefusesWhatPointsOutsideAndWhatWasNotRead(string fault)
    {
        Moc3TestWriter w = Small();
        switch (fault)
        {
            case "version 4": w.Version = 4; break;
            case "version 3": w.Version = 3; break;
            case "big-endian": w.Endian = 1; break;
            case "glue": w.GlueCount = 1; break;
            case "repeat": w.Parameters[0] = w.Parameters[0] with { Repeat = true }; break;
            case "canvas flag": w.CanvasFlags = 1; break;
            case "part object": w.PartObject = true; break;
            case "second group": w.Groups = 2; break;
            case "index": w.Meshes[0] = w.Meshes[0] with { Triangles = [0, 1, 3] }; break;
            case "keyforms": w.Meshes[0] = w.Meshes[0] with { Binding = 1 }; break;
            case "mask": w.Meshes[0] = w.Meshes[0] with { Masks = [1] }; break;
        }
        byte[] file = w.Build();
        if (fault == "magic") file[0] = (byte)'X';
        if (fault == "size") file = file.Concat(new byte[4]).ToArray();
        if (fault == "section") BitConverter.GetBytes(file.Length - 4).CopyTo(file, 0x40 + 71 * 4);

        Assert.Throws<Moc3FormatException>(() => Moc3Reader.Read(file, "bad"));
    }

    private static Motion3 ReadMotion(string json) => Motion3Reader.Read(Encoding.UTF8.GetBytes(json), "test");

    private const string Meta = "\"Meta\": {\"Duration\": 2.0, \"Fps\": 30.0, \"Loop\": true, \"AreBeziersRestricted\": true, " +
                                "\"CurveCount\": 2, \"TotalSegmentCount\": 4, \"TotalPointCount\": 8}";

    [Fact]
    public void AMotionReadsItsMetaCurvesSegmentsAndPoints()
    {
        Motion3 motion = ReadMotion("{\"Version\": 3, " + Meta + ", \"Curves\": [" +
            "{\"Target\": \"Parameter\", \"Id\": \"ParamA\", \"Segments\": [0, 0, 0, 1, 1, 1, 1.333, 2, 1.667, 3, 2, 4]}," +
            "{\"Target\": \"PartOpacity\", \"Id\": \"PartA\", \"FadeInTime\": 0.5, " +
            "\"Segments\": [0, 1, 2, 0.5, 0, 3, 1, 1]}]}");

        Assert.Equal((2f, true, 30f, 1f, 1f), (motion.Duration, motion.Loop, motion.Fps, motion.FadeInTime,
                                                motion.FadeOutTime));
        Assert.Equal(2, motion.Curves.Length);
        Assert.Equal(new Motion3Curve(Motion3Target.Parameter, "ParamA", -1f, -1f, 0, 2), motion.Curves[0]);
        Assert.Equal(new Motion3Curve(Motion3Target.PartOpacity, "PartA", 0.5f, -1f, 2, 2), motion.Curves[1]);
        Assert.Equal([Motion3SegmentKind.Linear, Motion3SegmentKind.Bezier, Motion3SegmentKind.Stepped,
                      Motion3SegmentKind.InverseStepped], motion.SegmentKinds);
        Assert.Equal([0, 1, 5, 6], motion.SegmentPoints);
        Assert.Equal(1.333f, motion.Times[2]);
    }

    [Fact]
    public void EachSegmentEvaluatesAsNativesDoes()
    {
        Motion3 motion = ReadMotion("{" + Meta + ", \"Curves\": [" +
            "{\"Target\": \"Parameter\", \"Id\": \"A\", \"Segments\": [0, 0, 0, 1, 1, 1, 1.333, 2, 1.667, 3, 2, 4]}," +
            "{\"Target\": \"Parameter\", \"Id\": \"B\", \"Segments\": [0, 1, 2, 0.5, 0, 3, 1, 3]}]}");
        Motion3Curve a = motion.Curves[0], b = motion.Curves[1];

        Assert.Equal(0.25f, motion.Evaluate(a, 0.25f));
        float r = (1.5f - 1f) / (2f - 1f);
        float p23 = (4f - 3f) * r + 3f, p12 = (3f - 2f) * r + 2f, p01 = (2f - 1f) * r + 1f;
        float p123 = (p23 - p12) * r + p12, p012 = (p12 - p01) * r + p01;
        Assert.Equal((p123 - p012) * r + p012, motion.Evaluate(a, 1.5f));
        Assert.Equal(4f, motion.Evaluate(a, 2f));                  // past the last point: the curve's last value
        Assert.Equal(1f, motion.Evaluate(b, 0.25f));               // stepped: the start value
        Assert.Equal(3f, motion.Evaluate(b, 0.75f));               // inverse stepped: the end value
        Assert.Equal(0f, Motion3.EaseSine(-1f));
        Assert.Equal(1f, Motion3.EaseSine(2f));
        Assert.Equal(0.5f - (float)Math.Cos(MathF.PI * 0.25f) * 0.5f, Motion3.EaseSine(0.25f));
    }

    [Theory]
    [InlineData("{\"Meta\": {\"Duration\": 1, \"CurveCount\": 0, \"TotalSegmentCount\": 0, \"TotalPointCount\": 0}, " +
                "\"Curves\": [{\"Target\": \"Parameter\", \"Id\": \"A\", \"Segments\": [0, 0]}]}")]
    [InlineData("{\"Meta\": {\"Duration\": 1, \"CurveCount\": 1, \"TotalSegmentCount\": 1, \"TotalPointCount\": 2}, " +
                "\"Curves\": [{\"Target\": \"Parameter\", \"Id\": \"A\", \"Segments\": [0, 0, 7, 1, 1]}]}")]
    [InlineData("{\"Meta\": {\"Duration\": 1, \"CurveCount\": 1, \"TotalSegmentCount\": 1, \"TotalPointCount\": 2}, " +
                "\"Curves\": [{\"Target\": \"Parameter\", \"Id\": \"A\", \"Segments\": [0, 0, 1, 1]}]}")]
    [InlineData("{\"Meta\": {\"Duration\": 1}, \"Curves\": []}")]
    [InlineData("not json")]
    public void AMotionTheParseWouldNotTakeIsRefused(string json)
        => Assert.Throws<Motion3FormatException>(() => ReadMotion(json));

    [Fact]
    public void AbsentOrNegativeMetaFadesAreOneSecond()
    {
        Motion3 motion = ReadMotion("{\"Meta\": {\"Duration\": 1, \"CurveCount\": 0, \"TotalSegmentCount\": 0, " +
                                    "\"TotalPointCount\": 0, \"FadeInTime\": -2, \"FadeOutTime\": 0.25}, \"Curves\": []}");

        Assert.Equal((1f, 0.25f, false), (motion.FadeInTime, motion.FadeOutTime, motion.Loop));
    }
}
