using System.Globalization;
using System.Text.Json;
using Ome.Engine.Moc;
using Ome.Engine.Sys4;

/// <summary>
/// <c>live2d-pose</c> (live2d design §5): reads one of the selected install's Live2D models, sets the parameters given
/// (<c>--param ID=VALUE</c>, repeatable; the rest stay at their defaults), evaluates it once and prints each mesh it
/// draws, in draw order: its id, texture, opacity, blend, culling and the box its points span in canvas units.
/// <c>--json FILE</c> writes every point too, the port's side of the vertex check against native
/// (<c>tools/live2d_check.py</c>). <c>--motion NAME.MTN --at MS</c> first plays that motion as amayui's op 0x34e sites
/// load it (looping, no fade-in) to MS milliseconds into its loop, blending over the parameters given, as native blends
/// over the previous draw's. <c>--all</c> reads every model of the install instead and prints, for each, what it uses
/// of the runtime: its deformers, its meshes, and the most parameters one keyed object interpolates over (a deformer's
/// or a mesh's), and for a <c>.MOC3</c> the most keyform bindings blended over two fractions not 0 and warp points
/// mapped from outside the unit square at its defaults, minimums and maximums. A <c>.MOC3</c> model (cubism3 design
/// §3.8) takes <c>--param-bits</c> and <c>--projection</c> too (<see cref="RunMoc3"/>). Exit 0, or 2 when it could not
/// run (with <c>--all</c>, when a model did not read).
/// </summary>
internal static class Live2DPoseCommand
{
    public static int Run(string[] args, Sys4AssetCatalog catalog, Sys4AssetStore store)
    {
        if (args.Contains("--all")) return RunAll(catalog, store);
        string? name = Value(args, "--model");
        if (name == null)
        {
            Console.Error.WriteLine("live2d-pose: --model NAME.MOC or NAME.MOC3 is required");
            return 2;
        }
        PackedAssetEntry? packed = catalog.EnumerateAssets()
            .FirstOrDefault(entry => string.Equals(entry.Asset.Name, name, StringComparison.OrdinalIgnoreCase));
        if (packed == null)
        {
            Console.Error.WriteLine($"live2d-pose: the catalog has no {name}; its models include " + string.Join(", ",
                catalog.EnumerateAssets().Select(entry => entry.Asset.Name)
                    .Where(n => n.EndsWith(".MOC", StringComparison.OrdinalIgnoreCase)).Take(12)));
            return 2;
        }
        if (packed.Asset.Name.EndsWith(".MOC3", StringComparison.OrdinalIgnoreCase)) return RunMoc3(args, packed, store);
        MocModel model;
        try { model = MocReader.Read(store.ReadAll(packed.Asset), packed.Asset.Name); }
        catch (Exception exception) when (exception is FormatException or IOException)
        {
            Console.Error.WriteLine($"live2d-pose: {exception.Message}");
            return 2;
        }
        var pose = new MocPose(model);
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (args[i] != "--param") continue;
            string[] pair = args[i + 1].Split('=', 2);
            if (pair.Length != 2 || !float.TryParse(pair[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
            {
                Console.Error.WriteLine($"live2d-pose: --param {args[i + 1]} is not ID=VALUE");
                return 2;
            }
            pose.Parameters.Set(pose.Parameters.IndexOf(pair[0]), value);
        }
        if (Value(args, "--motion") is { } motionName)
        {
            // A looping motion A with no fade-in, as amayui's op 0x34e sites load it. Its first update, at 0, starts
            // it on scratch parameters; a second runs --at milliseconds into its loop over the pose's, so that each
            // value blends over the one --param gave, as native's blends over the previous draw's.
            PackedAssetEntry? motionEntry = catalog.EnumerateAssets()
                .FirstOrDefault(entry => string.Equals(entry.Asset.Name, motionName, StringComparison.OrdinalIgnoreCase));
            if (motionEntry == null ||
                !long.TryParse(Value(args, "--at") ?? "0", NumberStyles.Integer, CultureInfo.InvariantCulture, out long at))
            {
                Console.Error.WriteLine($"live2d-pose: no motion {motionName}, or --at is not milliseconds");
                return 2;
            }
            var motion = new MocMotion(MtnReader.Read(store.ReadAll(motionEntry.Asset))) { FadeInMs = 0, Loop = true };
            var queue = new MocMotionQueue();
            queue.Start(motion, 0);
            queue.Update(new MocPose(model).Parameters, 0);
            queue.Update(pose.Parameters, at);
        }
        pose.Update();

        Console.WriteLine($"live2d-pose: {packed.Asset.Name} version={model.Version} canvas={model.CanvasWidth}x{model.CanvasHeight} " +
                          $"parameters={model.Parameters.Count} parts={model.Parts.Count} " +
                          $"visible-parts={model.Parts.Count(part => part.SecondBit)} " +
                          $"rotations={model.Parts.Sum(part => part.Deformers.Count(d => d is MocRotationDeformer))} " +
                          $"warps={model.Parts.Sum(part => part.Deformers.Count(d => d is MocWarpDeformer))} " +
                          $"meshes={model.Parts.Sum(part => part.Meshes.Count)} drawn={pose.Draws.Count}");
        foreach (MocMeshDraw draw in pose.Draws)
        {
            float[] p = draw.Points;
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            for (int i = 0; i + 1 < p.Length; i += 2)
            {
                minX = Math.Min(minX, p[i]);
                maxX = Math.Max(maxX, p[i]);
                minY = Math.Min(minY, p[i + 1]);
                maxY = Math.Max(maxY, p[i + 1]);
            }
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"  {draw.Mesh.Id} texture={draw.Texture} opacity={draw.Opacity:0.###} blend={draw.Mesh.Blend} " +
                $"culling={draw.Culling} points={p.Length / 2} box=({minX:0.#},{minY:0.#})-({maxX:0.#},{maxY:0.#})"));
        }
        if (Value(args, "--json") is { } output)
        {
            var report = new
            {
                model = packed.Asset.Name,
                canvas = new[] { model.CanvasWidth, model.CanvasHeight },
                // In the model's order; two parameters may share an id (a motion's track adds one the model lacks).
                parameters = Enumerable.Range(0, pose.Parameters.Count)
                    .Select(index => new { id = pose.Parameters.Id(index), value = pose.Parameters[index] }),
                meshes = pose.Draws.Select(draw => new
                {
                    id = draw.Mesh.Id, texture = draw.Texture, opacity = draw.Opacity, blend = draw.Mesh.Blend.ToString(),
                    points = draw.Points,
                }),
            };
            File.WriteAllText(output, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        }
        return 0;
    }

    // Every model's use of the runtime, one line each, then a total.
    private static int RunAll(Sys4AssetCatalog catalog, Sys4AssetStore store)
    {
        int models = 0, failed = 0, withWarps = 0, maxKeys = 0;
        foreach (PackedAssetEntry entry in catalog.EnumerateAssets()
                     .Where(e => e.Asset.Name.EndsWith(".MOC", StringComparison.OrdinalIgnoreCase))
                     .OrderBy(e => e.Asset.Name, StringComparer.OrdinalIgnoreCase))
        {
            MocModel model;
            try { model = MocReader.Read(store.ReadAll(entry.Asset), entry.Asset.Name); }
            catch (Exception exception) when (exception is FormatException or IOException)
            {
                Console.WriteLine($"{entry.Asset.Name}: does not read: {exception.Message}");
                failed++;
                continue;
            }
            models++;
            var deformers = model.Parts.SelectMany(part => part.Deformers).ToList();
            var meshes = model.Parts.SelectMany(part => part.Meshes).ToList();
            int warps = deformers.Count(d => d is MocWarpDeformer);
            int keys = deformers.Select(d => d.Pivots.Parameters.Count)
                .Concat(meshes.Select(m => m.Pivots.Parameters.Count)).DefaultIfEmpty(0).Max();
            if (warps > 0) withWarps++;
            maxKeys = Math.Max(maxKeys, keys);
            Console.WriteLine($"{entry.Asset.Name}: version={model.Version} rotations={deformers.Count - warps} " +
                              $"warps={warps} meshes={meshes.Count} most-keys={keys}");
        }
        // AGE 4.85Q's .MOC3 models (cubism3 design §3.8).
        foreach (PackedAssetEntry entry in catalog.EnumerateAssets()
                     .Where(e => e.Asset.Name.EndsWith(".MOC3", StringComparison.OrdinalIgnoreCase))
                     .OrderBy(e => e.Asset.Name, StringComparer.OrdinalIgnoreCase))
        {
            Ome.Engine.Moc3.Moc3Model model;
            try { model = Ome.Engine.Moc3.Moc3Reader.Read(store.ReadAll(entry.Asset), entry.Asset.Name); }
            catch (Exception exception) when (exception is FormatException or IOException)
            {
                Console.WriteLine($"{entry.Asset.Name}: does not read: {exception.Message}");
                failed++;
                continue;
            }
            models++;
            int keys = model.KeyformBindingCounts.DefaultIfEmpty(0).Max();
            if (model.WarpCount > 0) withWarps++;
            maxKeys = Math.Max(maxKeys, keys);
            // The pose at the defaults, then with every parameter at its minimum and at its maximum: how many keyform
            // bindings blend two parameters or more, and how many warp points come from outside the unit square.
            var pose = new Ome.Engine.Moc3.Moc3Pose(model);
            int blended = pose.BlendedCornerBindings, outside = pose.OutsideWarpPoints;
            foreach (bool maximum in new[] { false, true })
            {
                for (int p = 0; p < model.ParameterCount; p++)
                    pose.SetParameter(p, maximum ? model.ParameterMaximums[p] : model.ParameterMinimums[p]);
                pose.Update();
                blended = Math.Max(blended, pose.BlendedCornerBindings);
                outside = Math.Max(outside, pose.OutsideWarpPoints);
            }
            Console.WriteLine($"{entry.Asset.Name}: version={model.Version} parts={model.PartCount} " +
                              $"rotations={model.RotationCount} warps={model.WarpCount} meshes={model.MeshCount} " +
                              $"parameters={model.ParameterCount} masked={Enumerable.Range(0, model.MeshCount)
                                  .Count(m => model.MeshMaskCounts[m] > 0)} most-keys={keys} " +
                              $"blended-corners={blended} outside-warp-points={outside}");
        }
        Console.WriteLine($"live2d-pose --all: {models} models read, {failed} not; {withWarps} with warps; " +
                          $"the most parameters one keyed object has: {maxKeys}");
        return failed == 0 ? 0 : 2;
    }

    // A .MOC3 (cubism3 design §3.8): the pose at the parameters given, by --param ID=VALUE or, bit for bit, by
    // --param-bits FILE (each parameter's float bits in hexadecimal, in the model's order, as live2d_check.py captures
    // them); each drawn mesh in render order; --json FILE writes every mesh in the model's order with its points,
    // opacity, render order and dynamic flags, and the --projection matrix: the port's side of the vertex check.
    private static int RunMoc3(string[] args, PackedAssetEntry packed, Sys4AssetStore store)
    {
        Ome.Engine.Moc3.Moc3Model model;
        try { model = Ome.Engine.Moc3.Moc3Reader.Read(store.ReadAll(packed.Asset), packed.Asset.Name); }
        catch (Exception exception) when (exception is FormatException or IOException)
        {
            Console.Error.WriteLine($"live2d-pose: {exception.Message}");
            return 2;
        }
        var pose = new Ome.Engine.Moc3.Moc3Pose(model);
        if (Value(args, "--param-bits") is { } bitsFile)
        {
            string[] words = File.ReadAllText(bitsFile).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length != model.ParameterCount)
            {
                Console.Error.WriteLine($"live2d-pose: {bitsFile} has {words.Length} values for {model.ParameterCount} " +
                                        "parameters");
                return 2;
            }
            for (int p = 0; p < words.Length; p++)
                pose.SetParameterValue(p, BitConverter.UInt32BitsToSingle(
                    uint.Parse(words[p], NumberStyles.HexNumber, CultureInfo.InvariantCulture)));
        }
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (args[i] != "--param") continue;
            string[] pair = args[i + 1].Split('=', 2);
            int index = pair.Length == 2 ? model.ParameterIndex(pair[0]) : -1;
            if (index < 0 || !float.TryParse(pair[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
            {
                Console.Error.WriteLine($"live2d-pose: --param {args[i + 1]} is not ID=VALUE of a parameter of the model");
                return 2;
            }
            pose.SetParameter(index, value);
        }
        // --motion NAME.MOTION3.JSON --steps FILE: the motion as labyrinth's BTL and INFOEN load it (op 0x352's fade-in
        // of 0, then op 0x34e's looping motion A), then one update of the drawn model for each step, each a float's
        // bits in hexadecimal, in seconds, as live2d_check.py captures native's; each update's parameters go to the
        // JSON's steps. The engine's own slot code plays it (GfxState.UpdateLive2DCubism3).
        List<string[]>? steps = null;
        if (Value(args, "--motion") is { } motionName)
        {
            PackedAssetEntry? motionEntry = store.Catalog.EnumerateAssets().FirstOrDefault(entry =>
                string.Equals(entry.Asset.Name, motionName, StringComparison.OrdinalIgnoreCase));
            if (motionEntry == null || Value(args, "--steps") is not { } stepsFile)
            {
                Console.Error.WriteLine($"live2d-pose: --motion needs a motion of the catalog and --steps FILE");
                return 2;
            }
            Ome.Engine.Moc3.Motion3 motion;
            try
            {
                motion = Ome.Engine.Moc3.Motion3Reader.Read(store.ReadAll(motionEntry.Asset), motionEntry.Asset.Name);
            }
            catch (Exception exception) when (exception is FormatException or IOException)
            {
                Console.Error.WriteLine($"live2d-pose: {exception.Message}");
                return 2;
            }
            var gfx = new Ome.Engine.Model.GfxState();
            gfx.LoadLive2DCubism3Model(0, 0, model);
            gfx.SetLive2DCubism3FadeOverride(0, 0, 0);
            gfx.LoadLive2DCubism3Motion(0, 0, 0, true, motion);
            Ome.Engine.Model.GfxState.Live2DCubism3Model slot = gfx.TryGetLive2DSlot(0)!.Cubism3!;
            slot.Drawn = true;
            pose = slot.Pose!;
            steps = new List<string[]>();
            string[] words = File.ReadAllText(stepsFile).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
            {
                float step = BitConverter.UInt32BitsToSingle(uint.Parse(word, NumberStyles.HexNumber,
                                                                        CultureInfo.InvariantCulture));
                Ome.Engine.Model.GfxState.UpdateLive2DCubism3(slot, step);
                steps.Add(pose.ParameterValues.ToArray()
                    .Select(v => BitConverter.SingleToUInt32Bits(v).ToString("x8", CultureInfo.InvariantCulture))
                    .ToArray());
            }
        }
        else pose.Update();
        Console.WriteLine($"live2d-pose: {packed.Asset.Name} version={model.Version} " +
                          $"canvas={model.CanvasWidth}x{model.CanvasHeight} parameters={model.ParameterCount} " +
                          $"parts={model.PartCount} rotations={model.RotationCount} warps={model.WarpCount} " +
                          $"meshes={model.MeshCount} drawn={pose.Draws.Count} " +
                          $"blended-corners={pose.BlendedCornerBindings} outside-warp-points={pose.OutsideWarpPoints} " +
                          $"far-warp-points={pose.FarWarpPoints}");
        foreach (Ome.Engine.Moc3.Moc3MeshDraw draw in pose.Draws)
        {
            float[] p = draw.Points;
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            for (int i = 0; i + 1 < p.Length; i += 2)
            {
                minX = Math.Min(minX, p[i]);
                maxX = Math.Max(maxX, p[i]);
                minY = Math.Min(minY, p[i + 1]);
                maxY = Math.Max(maxY, p[i + 1]);
            }
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"  {model.MeshIds[draw.Mesh]} texture={draw.Texture} opacity={draw.Opacity:0.###} flags={draw.Flags} " +
                $"points={p.Length / 2} box=({minX:0.###},{minY:0.###})-({maxX:0.###},{maxY:0.###})"));
        }
        // --projection M0,M5,M12,M13,W,H[,TW,TH,FW,FH]: the matrix native's draw builds from the record's matrix and
        // the screen (and its letterbox ratio), for the check's comparison.
        float[]? matrix = null;
        if (Value(args, "--projection") is { } projection)
        {
            string[] parts = projection.Split(',');
            if (parts.Length is not (6 or 10) ||
                !parts.Take(4).All(part => float.TryParse(part, NumberStyles.Float, CultureInfo.InvariantCulture, out _)) ||
                !parts.Skip(4).All(part => int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)))
            {
                Console.Error.WriteLine("live2d-pose: --projection is M0,M5,M12,M13,W,H or those and TW,TH,FW,FH");
                return 2;
            }
            float[] m = parts.Take(4).Select(part => float.Parse(part, CultureInfo.InvariantCulture)).ToArray();
            int[] sizes = parts.Skip(4).Select(part => int.Parse(part, CultureInfo.InvariantCulture)).ToArray();
            float scale = Ome.Engine.Moc3.Moc3Projection.ModelScale(model);
            matrix = Ome.Engine.Moc3.Moc3Projection.Build(model, ref scale, m[0], m[1], m[2], m[3], sizes[0], sizes[1],
                sizes.Length > 2 ? sizes[2] : 0, sizes.Length > 2 ? sizes[3] : 0, sizes.Length > 2 ? sizes[4] : 0,
                sizes.Length > 2 ? sizes[5] : 0);
        }
        if (Value(args, "--json") is { } output)
        {
            var report = new
            {
                model = packed.Asset.Name,
                matrix,
                canvas = new[] { model.CanvasWidth, model.CanvasHeight },
                pixelsPerUnit = model.PixelsPerUnit,
                parameters = Enumerable.Range(0, model.ParameterCount)
                    .Select(index => new { id = model.ParameterIds[index], value = pose.ParameterValues[index] }),
                blendedCorners = pose.BlendedCornerBindings,
                outsideWarpPoints = pose.OutsideWarpPoints,
                steps,
                meshes = Enumerable.Range(0, model.MeshCount).Select(mesh => new
                {
                    id = model.MeshIds[mesh], texture = model.MeshTextures[mesh], opacity = pose.MeshOpacities[mesh],
                    renderOrder = pose.MeshRenderOrders[mesh], dynamicFlags = pose.DynamicFlags(mesh),
                    points = pose.MeshPoints(mesh),
                }),
            };
            File.WriteAllText(output, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        }
        return 0;
    }

    private static string? Value(string[] args, string option)
    {
        int at = Array.IndexOf(args, option);
        return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
    }
}
