using Ome.Engine.Moc3;
using Xunit;
using static Ome.Engine.Tests.Moc3TestWriter;

namespace Ome.Engine.Tests;

// The Cubism 3 evaluation (cubism3 design §3.2, §5) on models the tests write: cubism_core_update_model@0x58a600's
// steps, the keys, the corners, the deformers, the parts' opacities and the render orders.
public sealed class Moc3PoseTests
{
    private static float Bits(uint bits) => BitConverter.UInt32BitsToSingle(bits);

    private static readonly float[] Triangle = [0f, 0f, 1f, 0f, 0f, 1f];

    // A mesh at the top of a part, on a binding, with one keyform per opacity and the triangle's points.
    private static Mesh Keyed(string id, int binding, params float[] opacities)
        => new(id, binding, 0, -1, Triangle, [0, 1, 2],
               opacities.Select(o => new MeshKeyform(o, 500f, Triangle)).ToArray());

    private static Moc3TestWriter WithParameters(params Parameter[] parameters)
    {
        var w = new Moc3TestWriter();
        w.Parameters.AddRange(parameters);
        w.Bindings.Add(new());
        w.Parts.Add(new("Part", 0, [500f]));
        return w;
    }

    private static Moc3Pose Pose(Moc3TestWriter w) => new(Moc3Reader.Read(w.Build(), "test"));

    [Fact]
    public void AValueTakesItsKeysAsFindKeysPlacesIt()
    {
        Moc3TestWriter w = WithParameters(new Parameter("A", -1f, 1f, 0f));
        w.Bindings.Add(new((0, [-1f, 1f])));                     // 1: the whole range
        w.Bindings.Add(new((0, [-0.5f, 0.5f])));                 // 2: a part of it
        w.Bindings.Add(new((0, [0f])));                          // 3: one key
        w.Meshes.Add(Keyed("Whole", 1, 0.2f, 1f));
        w.Meshes.Add(Keyed("Part", 2, 0.3f, 0.7f));
        w.Meshes.Add(Keyed("One", 3, 0.9f));
        Moc3Pose pose = Pose(w);

        Assert.Equal(0f + 0.5f * 0.2f + 0.5f * 1f, pose.MeshOpacities[0]);
        Assert.Equal(0f + 0.5f * 0.3f + 0.5f * 0.7f, pose.MeshOpacities[1]);
        Assert.Equal(0.9f, pose.MeshOpacities[2]);
        Assert.Equal([true, true, true], pose.MeshEnabled.ToArray());

        pose.SetParameter(0, 0.7f);                              // past the second binding's keys and the one key
        pose.Update();
        Assert.Equal([true, false, false], pose.MeshEnabled.ToArray());
        Assert.Equal([0], pose.Draws.Select(d => d.Mesh));

        pose.SetParameter(0, 0.5004f);                           // within 0.001 of a key: that key, with 0
        pose.Update();
        Assert.True(pose.MeshEnabled[1]);
        Assert.Equal(0.7f, pose.MeshOpacities[1]);

        pose.SetParameterValue(0, -1.5f);                        // below the range: the update clamps it
        pose.Update();
        Assert.Equal(-1f, pose.ParameterValues[0]);
        Assert.Equal(0.2f, pose.MeshOpacities[0]);
        Assert.False(pose.MeshEnabled[1]);
    }

    [Fact]
    public void TwoParametersBlendFourCornersTheFirstVaryingFastest()
    {
        Moc3TestWriter w = WithParameters(new Parameter("A", -1f, 1f, 0.5f), new Parameter("B", 0f, 1f, 0.25f));
        w.Bindings.Add(new((0, [-1f, 1f]), (1, [0f, 1f])));
        float[] o = [0.1f, 0.2f, 0.4f, 0.8f];
        w.Meshes.Add(Keyed("Mesh", 1, o));
        Moc3Pose pose = Pose(w);

        float ta = (0.5f - -1f) / (1f - -1f), tb = (0.25f - 0f) / (1f - 0f);
        float[] weight = [1f * (1f - ta) * (1f - tb), 1f * ta * (1f - tb), 1f * (1f - ta) * tb, 1f * ta * tb];
        float expected = 0f;
        for (int c = 0; c < 4; c++) expected += weight[c] * o[c];
        Assert.Equal(expected, pose.MeshOpacities[0]);
        Assert.Equal(1, pose.BlendedCornerBindings);

        pose.SetParameter(1, 1f);                                // B on its second key: two corners, B's stride 2
        pose.Update();
        Assert.Equal(0f + 1f * (1f - ta) * o[2] + 1f * ta * o[3], pose.MeshOpacities[0]);
        Assert.Equal(0, pose.BlendedCornerBindings);
    }

    [Fact]
    public void APartsOpacityIsItsOwnTimesItsParentsAndADisabledPartDisablesWhatHangsFromIt()
    {
        Moc3TestWriter w = WithParameters(new Parameter("A", -1f, 1f, 0f));
        w.Parts.Add(new("Child", 0, [500f], Parent: 0));
        w.Meshes.Add(Keyed("Mesh", 0, 0.5f) with { ParentPart = 1 });
        Moc3Pose pose = Pose(w);
        pose.SetPartOpacity("Part", 0.5f);
        pose.SetPartOpacity("Child", 2f);                        // clamped to 1
        pose.Update();
        Assert.Equal(0.5f * 1f * 0.5f, pose.MeshOpacities[0]);

        w.Parts[0] = w.Parts[0] with { Enabled = false };
        Moc3Pose off = Pose(w);
        Assert.False(off.MeshEnabled[0]);
        Assert.Equal(0, off.DynamicFlags(0));
        Assert.Empty(off.Draws);
    }

    [Fact]
    public void RenderOrdersFollowTheDrawOrdersAMeshesTieInObjectOrderAndADisabledMeshTakesTheMinimum()
    {
        Moc3TestWriter w = WithParameters(new Parameter("A", -1f, 1f, 0f));
        w.DrawOrderMinimum = 0;
        w.DrawOrderMaximum = 1000;
        w.Bindings.Add(new((0, [-1f, 1f])));
        w.Bindings.Add(new((0, [-0.5f, 0.5f])));
        MeshKeyform At(float order) => new(1f, order, Triangle);
        w.Meshes.Add(new("High", 0, 0, -1, Triangle, [0, 1, 2], [At(600f)]));
        w.Meshes.Add(new("Low", 0, 0, -1, Triangle, [0, 1, 2], [At(400f)]));
        w.Meshes.Add(new("Keyed", 1, 0, -1, Triangle, [0, 1, 2], [At(400f), At(600f)]));
        w.Meshes.Add(new("Tied", 2, 0, -1, Triangle, [0, 1, 2], [At(500f), At(500f)]));
        w.Meshes.Add(new("Clear", 0, 0, -1, Triangle, [0, 1, 2], [new MeshKeyform(0f, 450f, Triangle)]));
        Moc3Pose pose = Pose(w);

        Assert.Equal([600, 400, 500, 500, 450], pose.MeshDrawOrders.ToArray());
        Assert.Equal([4, 0, 2, 3, 1], pose.MeshRenderOrders.ToArray());
        Assert.Equal([1, 2, 3, 0], pose.Draws.Select(d => d.Mesh));   // the clear one is not drawn
        Assert.Equal(0x20, pose.DynamicFlags(4));
        Assert.Equal(0x21, pose.DynamicFlags(0));

        pose.SetParameter(0, 0.9f);                               // "Tied" outside its keys: disabled, at the minimum
        pose.Update();
        Assert.Equal([4, 1, 3, 0, 2], pose.MeshRenderOrders.ToArray());
    }

    [Fact]
    public void AMeshWithNoDeformerOnlyHasItsYNegated()
    {
        Moc3TestWriter w = WithParameters(new Parameter("A", -1f, 1f, 0f));
        w.Meshes.Add(Keyed("Mesh", 0, 1f));
        Moc3Pose pose = Pose(w);

        Assert.Equal([0f, -0f, 1f, -0f, 0f, -1f], pose.MeshPoints(0));
    }

    [Fact]
    public void AWarpAtTheTopMapsItsMeshIntoItsGrid()
    {
        Moc3TestWriter w = WithParameters(new Parameter("A", -1f, 1f, 0f));
        w.Deformers.Add(new("Warp", 0, 0, -1, Rows: 1, Columns: 1,
                            Warp: [new WarpKeyform(0.5f, [0f, 0f, 2f, 0f, 0f, 2f, 2f, 2f])]));
        w.Meshes.Add(new("Mesh", 0, 0, 0, Triangle, [0, 1, 2],
                         [new MeshKeyform(0.8f, 500f, [0.25f, 0.5f, 0.5f, 0.5f, 0.25f, 0.75f])]));
        Moc3Pose pose = Pose(w);

        Assert.Equal([0.5f, -1f, 1f, -1f, 0.5f, -1.5f], pose.MeshPoints(0));
        Assert.Equal(0.5f * 0.8f, pose.MeshOpacities[0]);
    }

    [Fact]
    public void ARotationUnderARotationTurnsWithItsParent()
    {
        Moc3TestWriter w = WithParameters(new Parameter("A", -1f, 1f, 0f));
        w.Deformers.Add(new("Parent", 0, 0, -1, Rotation: [new RotationKeyform(1f, 30f, 0f, 0f, 2f)]));
        w.Deformers.Add(new("Child", 0, 0, 0, Rotation: [new RotationKeyform(0.5f, 0f, 1f, 0f, 1f)]));
        w.Meshes.Add(new("Mesh", 0, 0, 1, Triangle, [0, 1, 2],
                         [new MeshKeyform(1f, 500f, [0.5f, 0f, 0.5f, 0f, 0.5f, 0f])]));
        Moc3Pose pose = Pose(w);

        // The child's origin goes to (2 cos 30°, 2 sin 30°), its angle gains 30° and its scale the parent's 2.
        float a = MathF.PI / 6f;
        Assert.Equal(3f * MathF.Cos(a), pose.MeshPoints(0)[0], 5);
        Assert.Equal(-3f * MathF.Sin(a), pose.MeshPoints(0)[1], 5);
        Assert.Equal(0.5f, pose.MeshOpacities[0]);
    }

    [Fact]
    public void ARotationUnderAWarpTakesTheWarpsTurnAndPlace()
    {
        Moc3TestWriter w = WithParameters(new Parameter("A", -1f, 1f, 0f));
        // A grid turned a quarter turn, twice the size: (x, y) goes to (2 - 2y, 2x).
        w.Deformers.Add(new("Warp", 0, 0, -1, Rows: 1, Columns: 1,
                            Warp: [new WarpKeyform(1f, [2f, 0f, 2f, 2f, 0f, 0f, 0f, 2f])]));
        w.Deformers.Add(new("Rotation", 0, 0, 0, Rotation: [new RotationKeyform(1f, 0f, 0.5f, 0.5f, 1f)]));
        w.Meshes.Add(new("Mesh", 0, 0, 1, Triangle, [0, 1, 2],
                         [new MeshKeyform(1f, 500f, [0.1f, 0f, 0.1f, 0f, 0.1f, 0f])]));
        Moc3Pose pose = Pose(w);

        // The probe (0, -0.1) goes to (0.2, 0): the rotation turns 90° and sits at the grid's centre.
        Assert.Equal(1f, pose.MeshPoints(0)[0], 5);
        Assert.Equal(-1.1f, pose.MeshPoints(0)[1], 5);
    }

    // The warp transform against native's own instructions, run under Ghidra's emulator on this grid of 2 rows by 3
    // columns: for each point its x and y, then what native gives without the corner flag and with it. The points
    // cover the square's two triangles, every band and beyond -2 and 3.
    private static readonly uint[] NativeGrid =
    [
        0xbec48821, 0x3e5ea915, 0x3e1fcb23, 0x3e3613ab, 0x3f3f76c0, 0x3db7920c, 0x3fa30076, 0x3d989044, 0xbea88993,
        0x3f61487e, 0x3e8d9bdb, 0x3f51e724, 0x3f56ed7a, 0x3f3f8405, 0x3fb0ffe7, 0x3f3118c8, 0xbe39657e, 0x3fbd7da1,
        0x3eb50820, 0x3fbce2a3, 0x3f67d384, 0x3fb2ac5e, 0x3fc033d3, 0x3fa93e69,
    ];

    private static readonly uint[][] NativeWarpPoints =
    [
        [0x3f8ac59d, 0x3ffeaf4b, 0x3fed0d56, 0x4023753d, 0x3fed0d56, 0x4023753d],
        [0xbe18ddc7, 0x4020a34b, 0xbdcd4255, 0x4059502b, 0xbdcd4255, 0x4059502b],
        [0x3e8fa12c, 0x3e444bbb, 0x3dd9b134, 0x3eddf52e, 0x3de6ddec, 0x3edcef62],
        [0x403e91ed, 0xbfebf9b2, 0x4085ec74, 0xc022a50e, 0x4085ec74, 0xc022a50e],
        [0x3f8e544a, 0xbfa8f154, 0x3f97109c, 0xbfcd0634, 0x3f97109c, 0xbfcd0634],
        [0x3f932299, 0x3f962f5a, 0x3fe4ce88, 0x3fc24a83, 0x3fe4ce88, 0x3fc24a83],
        [0x400af232, 0xc010daf7, 0x402fda3a, 0xc03c9a50, 0x402fda3a, 0xc03c9a50],
        [0x3f09407f, 0x4046b11b, 0x3f964828, 0x408135aa, 0x3f964828, 0x408135aa],
        [0x3e2b66c2, 0x4002b097, 0x3ea1a936, 0x40321e08, 0x3ea1a936, 0x40321e08],
        [0xbee562aa, 0xbf75f1d1, 0xbfabf775, 0xbf6b1f9e, 0xbfabf775, 0xbf6b1f9e],
        [0xbeeaff56, 0x3f6fe376, 0xbf76f818, 0x3fbc8d24, 0xbf76f818, 0x3fbc8d24],
        [0xbd1b6c68, 0xbfaa5d5a, 0xbf3d033e, 0xbfb8f7cb, 0xbf3d033e, 0xbfb8f7cb],
        [0xbf15d115, 0x3ff9b56d, 0xbf7351ce, 0x4030a95e, 0xbf7351ce, 0x4030a95e],
        [0xbea746c8, 0x3eb550cc, 0xbf621249, 0x3f3b1793, 0xbf621249, 0x3f3b1793],
        [0x400b5a04, 0x3d97f25d, 0x40509ce1, 0xbc5bdea0, 0x40509ce1, 0xbc5bdea0],
        [0x3ed693a5, 0xbdbb15c1, 0x3e93348c, 0x3d2b84d4, 0x3e93348c, 0x3d2b84d4],
        [0x3f1e5bd6, 0x3f9cb6b5, 0x3f60a1e7, 0x3fd77bfe, 0x3f60a1e7, 0x3fd77bfe],
        [0x4004d532, 0x3ee63b47, 0x404aea94, 0x3ef0beb6, 0x404aea94, 0x3ef0beb6],
        [0x3deb928a, 0x3e218664, 0xbe389f45, 0x3ed35984, 0xbe3147e5, 0x3ed235c3],
        [0x3f5650bf, 0xbfd045b3, 0x3f2971d4, 0xbffa030a, 0x3f2971d4, 0xbffa030a],
        [0x3f027653, 0x3f28de6f, 0x3f195174, 0x3f7dc6e4, 0x3f18d7dc, 0x3f7d6ed9],
        [0x3e95b679, 0x3f4218bf, 0x3e805bbf, 0x3f945e18, 0x3e7c6465, 0x3f94c9ca],
    ];

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheWarpTransformGivesNativesValues(bool corners)
    {
        float[] grid = NativeGrid.Select(Bits).ToArray();
        float[] source = NativeWarpPoints.SelectMany(p => new[] { Bits(p[0]), Bits(p[1]) }).ToArray();
        var destination = new float[source.Length];
        int outside = 0, far = 0;
        Moc3Pose.MapThroughWarp(2, 3, corners, grid, source, destination, NativeWarpPoints.Length, ref outside, ref far);

        for (int i = 0; i < NativeWarpPoints.Length; i++)
        {
            int column = corners ? 4 : 2;
            Assert.Equal(NativeWarpPoints[i][column], BitConverter.SingleToUInt32Bits(destination[2 * i]));
            Assert.Equal(NativeWarpPoints[i][column + 1], BitConverter.SingleToUInt32Bits(destination[2 * i + 1]));
        }
        Assert.Equal((18, 2), (outside, far));
    }

    // The rotation transform against native's instructions under the emulator, the CRT's sine and cosine given in
    // double: the base angle, the scale, the origin, the angle, the reflections, the point and what native gives.
    [Theory]
    [InlineData(0x40936b06u, 0x3f7466dau, 0x3e849b7cu, 0xbf727c0eu, 0xc2b40000u, true, true, 0x4127fd03u, 0xc143bcf4u,
                0x4131877du, 0x411fb687u)]
    [InlineData(0u, 0x3f307674u, 0xbf74ac76u, 0x3f27e1f5u, 0xc397299eu, true, false, 0x4242f9fau, 0x428f4abcu,
                0xc2729e9bu, 0xbfaa1b06u)]
    [InlineData(0u, 0x3f807cbau, 0xbf2763f9u, 0xbe891e27u, 0xc284d6bcu, false, true, 0x4272095bu, 0xbffb2c01u,
                0x41cb98a2u, 0xc25c96fbu)]
    [InlineData(0u, 0x40040b1cu, 0xbf060f97u, 0xbe95c259u, 0x4167d4f7u, false, false, 0x42a30248u, 0xc1ecd959u,
                0x433191adu, 0xc18adec9u)]
    public void TheRotationTransformGivesNativesValues(uint baseAngle, uint scale, uint originX, uint originY,
                                                        uint angle, bool reflectX, bool reflectY, uint x, uint y,
                                                        uint nativeX, uint nativeY)
    {
        float[] source = [Bits(x), Bits(y)];
        var destination = new float[2];
        Moc3Pose.MapThroughRotation(Bits(angle), Bits(baseAngle), Bits(scale), Bits(originX), Bits(originY), reflectX,
                                    reflectY, source, destination, 1);

        Assert.Equal((nativeX, nativeY),
                     (BitConverter.SingleToUInt32Bits(destination[0]), BitConverter.SingleToUInt32Bits(destination[1])));
    }
}
