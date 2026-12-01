namespace Ome.Engine.Moc3;

/// <summary>A mesh as one update leaves it to be drawn: its number, its points (x, y in canvas units, y up), its
/// opacity (its own times its part's times its deformer's), its texture number and its constant flags.</summary>
public readonly record struct Moc3MeshDraw(int Mesh, float[] Points, float Opacity, int Texture, Moc3MeshFlags Flags);

/// <summary>
/// One model's evaluation state, as the Core keeps it (<c>cubism_core_initialize_model_in_place@0x584620</c>) and
/// updates it (<c>cubism_core_update_model@0x58a600</c>; docs/engine-re.md, "4.85Q's Live2D", "The evaluation";
/// docs/superpowers/specs/2026-12-01-cubism3-design.md §3.2): the parameter values, the parts' own opacities and every
/// object's interpolated and deformed state. Float arithmetic runs in the instructions' order, read from the Core's SSE
/// code; the rotation's sine and cosine and the angle's arc tangents run in double, as the CRT and the x87 compute
/// them, and are rounded to floats where native stores them.
/// </summary>
/// <remarks>Native skips an object whose keys did not change since the last update and keeps what it computed; the
/// pose evaluates every enabled object at each update, which gives the same values. A disabled object keeps what it
/// last had, as native's buffers do.</remarks>
public sealed class Moc3Pose
{
    private readonly float[] _values;
    private readonly float[] _epsilon, _epsilon15;
    private readonly float[] _partOwnOpacity, _partOpacity;
    private readonly bool[] _partEnabled;
    private readonly int[] _keyIndex;
    private readonly float[] _fraction;
    private readonly bool[] _keyOutside;
    private readonly int[] _cornerCount;
    private readonly int[][] _cornerIndex;
    private readonly float[][] _cornerWeight;
    private readonly bool[] _bindingOutside;
    private readonly bool[] _deformerEnabled;
    private readonly float[] _deformerOpacity, _deformerScale;
    private readonly float[] _warpOpacity;
    private readonly float[][] _warpPoints;
    private readonly float[] _rotationOpacity, _rotationAngle, _rotationOriginX, _rotationOriginY, _rotationScale;
    private readonly bool[] _rotationReflectX, _rotationReflectY;
    private readonly bool[] _meshEnabled;
    private readonly float[] _meshOpacity;
    private readonly int[] _meshDrawOrder, _renderOrder;
    private readonly float[][] _meshPoints;
    private readonly int[] _sorted;
    private readonly List<Moc3MeshDraw> _draws = new();
    private readonly float[] _probe = new float[2];

    /// <summary>The state <c>cubism_core_initialize_model_in_place</c> makes: every parameter at its default, each
    /// part's own opacity 1 where its section 7 flag is set and 0 elsewhere, and one update (the Core's initialize
    /// calls <c>cubism_core_update_model</c> at <c>0x5846be</c>).</summary>
    public Moc3Pose(Moc3Model model)
    {
        Model = model;
        _values = (float[])model.ParameterDefaults.Clone();
        _epsilon = new float[model.ParameterCount];
        _epsilon15 = new float[model.ParameterCount];
        for (int p = 0; p < model.ParameterCount; p++)
        {
            // cubism_core_initialize_parameters@0x584710: pow((double)0.1f, decimals) by the CRT, kept as a float, and
            // that float times 1.5 for two keys too close to tell apart.
            _epsilon[p] = (float)Math.Pow(0.10000000149011612, (float)model.ParameterDecimals[p]);
            _epsilon15[p] = _epsilon[p] * 1.5f;
        }
        _partOwnOpacity = model.PartVisible.Select(visible => visible ? 1f : 0f).ToArray();
        _partOpacity = new float[model.PartCount];
        _partEnabled = new bool[model.PartCount];
        int bindings = model.ParameterBindingKeyBegins.Length;
        _keyIndex = new int[bindings];
        _fraction = new float[bindings];
        _keyOutside = new bool[bindings];
        int keyformBindings = model.KeyformBindingBegins.Length;
        _cornerCount = new int[keyformBindings];
        _cornerIndex = new int[keyformBindings][];
        _cornerWeight = new float[keyformBindings][];
        _bindingOutside = new bool[keyformBindings];
        for (int k = 0; k < keyformBindings; k++)
        {
            int corners = 1 << Math.Min(model.KeyformBindingCounts[k], 30);
            _cornerIndex[k] = new int[corners];
            _cornerWeight[k] = new float[corners];
        }
        _deformerEnabled = new bool[model.DeformerCount];
        _deformerOpacity = new float[model.DeformerCount];
        _deformerScale = new float[model.DeformerCount];
        _warpOpacity = new float[model.WarpCount];
        _warpPoints = model.WarpPointCounts.Select(count => new float[2 * count]).ToArray();
        _rotationOpacity = new float[model.RotationCount];
        _rotationAngle = new float[model.RotationCount];
        _rotationOriginX = new float[model.RotationCount];
        _rotationOriginY = new float[model.RotationCount];
        _rotationScale = new float[model.RotationCount];
        _rotationReflectX = new bool[model.RotationCount];
        _rotationReflectY = new bool[model.RotationCount];
        _meshEnabled = new bool[model.MeshCount];
        _meshOpacity = new float[model.MeshCount];
        _meshDrawOrder = new int[model.MeshCount];
        _renderOrder = new int[model.MeshCount];
        _meshPoints = model.MeshVertexCounts.Select(count => new float[2 * count]).ToArray();
        _sorted = new int[model.DrawOrderMeshes.Length];
        Update();
    }

    public Moc3Model Model { get; }

    /// <summary>The parameters' values (<c>csmGetParameterValues@0x580590</c>), which an update clamps to their ranges.
    /// </summary>
    public ReadOnlySpan<float> ParameterValues => _values;

    /// <summary>A parameter's value as the Framework's setter writes it at a weight of 1, as every motion write is
    /// (<c>cubism_CubismModel_set_parameter_value@0x563570</c>): the maximum unless the value is at most it, then the
    /// minimum unless that is at most the value. An index past the model's parameters (<see cref="ParameterIndex"/>)
    /// is the side table's, written unclamped.</summary>
    public void SetParameter(int index, float value)
    {
        int count = _values.Length;
        if (index >= count)
        {
            _sideValues[index - count] = value;
            return;
        }
        float maximum = Model.ParameterMaximums[index], minimum = Model.ParameterMinimums[index];
        float v = value <= maximum ? value : maximum;
        _values[index] = minimum <= v ? v : minimum;
    }

    /// <summary>A parameter's index by its id (<c>cubism_CubismModel_get_parameter_index@0x5627a0</c>): an id the
    /// model lacks gets the next index past its parameters, its value kept in a side table that nothing draws.
    /// </summary>
    public int ParameterIndex(string id)
    {
        int index = Model.ParameterIndex(id);
        if (index >= 0) return index;
        int side = _sideIds.IndexOf(id);
        if (side < 0)
        {
            side = _sideIds.Count;
            _sideIds.Add(id);
            _sideValues.Add(0f);
        }
        return _values.Length + side;
    }

    /// <summary>A parameter's value by its index (<c>cubism_CubismModel_get_parameter_value@0x5628b0</c>), the side
    /// table's past the model's parameters.</summary>
    public float GetParameter(int index)
        => index < _values.Length ? _values[index] : _sideValues[index - _values.Length];

    private readonly List<string> _sideIds = new();
    private readonly List<float> _sideValues = new();

    /// <summary>A parameter's value as given, unclamped; the next update clamps it, as the Core's does whatever wrote
    /// it. The check tool sets native's values with it.</summary>
    public void SetParameterValue(int index, float value) => _values[index] = value;

    /// <summary>A part's own opacity (<c>csmGetPartOpacities@0x580650</c>, which op 0x351 writes); an unknown id does
    /// nothing. The update clamps it to 0 to 1.</summary>
    public void SetPartOpacity(string id, float opacity)
    {
        int part = Model.PartIndex(id);
        if (part >= 0) _partOwnOpacity[part] = opacity;
    }

    /// <summary>Each mesh's points after the last update (<c>csmGetDrawableVertexPositions@0x580370</c>), in canvas
    /// units with y up; a disabled mesh keeps what it had.</summary>
    public float[] MeshPoints(int mesh) => _meshPoints[mesh];

    /// <summary>Each mesh's opacity (<c>csmGetDrawableOpacities@0x580270</c>).</summary>
    public ReadOnlySpan<float> MeshOpacities => _meshOpacity;

    /// <summary>Each mesh's draw order (<c>csmGetDrawableDrawOrders</c>) and render order
    /// (<c>csmGetDrawableRenderOrders@0x5802b0</c>).</summary>
    public ReadOnlySpan<int> MeshDrawOrders => _meshDrawOrder;
    public ReadOnlySpan<int> MeshRenderOrders => _renderOrder;

    /// <summary>Whether each mesh is enabled: its flag set, its part, its deformer and their parents enabled, and none
    /// of its keys outside.</summary>
    public ReadOnlySpan<bool> MeshEnabled => _meshEnabled;

    /// <summary>A mesh's dynamic flags as far as the draw reads them
    /// (<c>cubism_core_update_dynamic_flags@0x587b60</c>): bit 0 when it is enabled and its opacity is not 0, bit 5
    /// when it is enabled. The change bits (1 to 4) are not kept.</summary>
    public int DynamicFlags(int mesh)
        => (_meshEnabled[mesh] && _meshOpacity[mesh] != 0f ? 1 : 0) | (_meshEnabled[mesh] ? 0x20 : 0);

    /// <summary>The meshes the last update left visible (dynamic flag bit 0), in render order: what
    /// <c>cubism_CubismRenderer_D3D11_do_draw_model@0x55d6c0</c> walks.</summary>
    public IReadOnlyList<Moc3MeshDraw> Draws => _draws;

    /// <summary>How many keyform bindings the last update blended over two or more parameters whose fractions were not
    /// 0, and how many points its warps mapped from outside their unit square, of those from beyond -2 and 3: the paths
    /// the vertex check must reach.</summary>
    public int BlendedCornerBindings { get; private set; }
    public int OutsideWarpPoints { get; private set; }
    public int FarWarpPoints { get; private set; }

    /// <summary><c>cubism_core_update_model@0x58a600</c>'s steps in order (docs/engine-re.md, "The evaluation"),
    /// without the glue, which the reader refuses.</summary>
    public void Update()
    {
        BlendedCornerBindings = OutsideWarpPoints = FarWarpPoints = 0;
        Moc3Model m = Model;
        // 2. Each parameter clamped to its range (a repeating one, which the reader refuses, would wrap).
        for (int p = 0; p < m.ParameterCount; p++)
        {
            float v = _values[p], min = m.ParameterMinimums[p], max = m.ParameterMaximums[p];
            float clamped = min;
            if (min <= v)
            {
                clamped = max;
                if (v <= max) clamped = v;
            }
            _values[p] = clamped;
        }
        // 3. Each parameter binding's keys, then each keyform binding's corners.
        for (int p = 0; p < m.ParameterCount; p++)
            for (int b = m.ParameterBindingBegins[p], end = b + m.ParameterBindingCounts[p]; b < end; b++)
                FindKeys(b, _values[p], _epsilon[p], _epsilon15[p]);
        for (int k = 0; k < _cornerCount.Length; k++) KeyformWeights(k);
        // 4. The parts: own opacities clamped (cubism_core_clamp_part_opacities@0x58b340), enabled in index order.
        for (int i = 0; i < m.PartCount; i++)
        {
            float v = _partOwnOpacity[i], clamped = 0f;
            if (0f <= v)
            {
                clamped = 1f;
                if (v <= 1f) clamped = v;
            }
            _partOwnOpacity[i] = clamped;
        }
        for (int i = 0; i < m.PartCount; i++)
            _partEnabled[i] = m.PartEnabled[i] && (m.PartParents[i] == -1 || _partEnabled[m.PartParents[i]]) &&
                              !_bindingOutside[m.PartKeyformBindings[i]];
        // 5. The deformers, enabled in index order; warps and rotations interpolated.
        for (int d = 0; d < m.DeformerCount; d++)
            _deformerEnabled[d] = m.DeformerEnabled[d] &&
                                  (m.DeformerParentParts[d] == -1 || _partEnabled[m.DeformerParentParts[d]]) &&
                                  (m.DeformerParents[d] == -1 || _deformerEnabled[m.DeformerParents[d]]) &&
                                  !_bindingOutside[m.DeformerKeyformBindings[d]];
        for (int d = 0; d < m.DeformerCount; d++)
        {
            if (!_deformerEnabled[d]) continue;
            int s = m.DeformerSpecifics[d];
            if (m.DeformerKinds[d] == Moc3DeformerKind.Warp) InterpolateWarp(s);
            else InterpolateRotation(s);
        }
        // 6. The meshes, enabled by the same rule: opacity, draw order and points.
        for (int i = 0; i < m.MeshCount; i++)
        {
            _meshEnabled[i] = m.MeshEnabled[i] && (m.MeshParentParts[i] == -1 || _partEnabled[m.MeshParentParts[i]]) &&
                              (m.MeshParents[i] == -1 || _deformerEnabled[m.MeshParents[i]]) &&
                              !_bindingOutside[m.MeshKeyformBindings[i]];
            if (_meshEnabled[i]) InterpolateMesh(i);
        }
        // 7. Each enabled part's opacity: its own, times its parent's.
        for (int i = 0; i < m.PartCount; i++)
        {
            if (!_partEnabled[i]) continue;
            float own = _partOwnOpacity[i];
            _partOpacity[i] = own;
            if (m.PartParents[i] != -1) _partOpacity[i] = _partOpacity[m.PartParents[i]] * own;
        }
        // 8. Each enabled deformer set up against its parent, in index order.
        for (int d = 0; d < m.DeformerCount; d++)
        {
            if (!_deformerEnabled[d]) continue;
            if (m.DeformerKinds[d] == Moc3DeformerKind.Warp) SetUpWarp(d);
            else SetUpRotation(d);
        }
        // 9. Each enabled mesh: its opacity times its part's, then its deformer's, and its points mapped through it.
        for (int i = 0; i < m.MeshCount; i++)
        {
            if (!_meshEnabled[i]) continue;
            if (m.MeshParentParts[i] != -1) _meshOpacity[i] = _partOpacity[m.MeshParentParts[i]] * _meshOpacity[i];
            int parent = m.MeshParents[i];
            if (parent == -1) continue;
            _meshOpacity[i] = _deformerOpacity[parent] * _meshOpacity[i];
            Transform(parent, _meshPoints[i], _meshPoints[i], m.MeshVertexCounts[i]);
        }
        // 10. The y flip (cubism_core_flip_y@0x587e30: canvas flag bit 0 clear, as the reader requires), the render
        // orders and the draws.
        for (int i = 0; i < m.MeshCount; i++)
        {
            if (!_meshEnabled[i]) continue;
            float[] points = _meshPoints[i];
            for (int j = 1; j < points.Length; j += 2) points[j] *= -1f;
        }
        UpdateRenderOrders();
        _draws.Clear();
        foreach (int i in _sorted)
            if (_meshEnabled[i] && _meshOpacity[i] != 0f)
                _draws.Add(new Moc3MeshDraw(i, _meshPoints[i], _meshOpacity[i], m.MeshTextures[i], m.MeshFlags[i]));
    }

    // cubism_core_find_keys@0x58a1e0, for one parameter binding: the key the value lies at or above, the fraction
    // towards the next, and whether the value lies outside the keys.
    private void FindKeys(int binding, float v, float epsilon, float epsilon15)
    {
        int n = Model.ParameterBindingKeyCounts[binding], first = Model.ParameterBindingKeyBegins[binding];
        float[] keys = Model.Keys;
        int index = 0;
        float fraction = 0f;
        bool outside = false;
        if (n >= 1)
        {
            float k0 = keys[first];
            if (n == 1)
            {
                if (v <= k0 - epsilon || k0 + epsilon <= v) outside = true;
            }
            else if (k0 - epsilon <= v)
            {
                if (!(v < k0 + epsilon))
                {
                    bool found = false;
                    float lower = k0;
                    for (index = 1; index < n; index++)
                    {
                        float k = keys[first + index];
                        if (v < k + epsilon)
                        {
                            found = true;
                            if (k - epsilon < v) break;             // within ε of this key: it, with 0
                            index--;
                            if (k - lower < epsilon15) break;       // keys too close: the lower one, with 0
                            fraction = (v - lower) / (k - lower);
                            break;
                        }
                        lower = k;
                    }
                    if (!found)
                    {
                        index = n - 1;
                        outside = true;
                    }
                }
            }
            else outside = true;
        }
        _keyIndex[binding] = index;
        _fraction[binding] = fraction;
        _keyOutside[binding] = outside;
    }

    // update_model's keyform binding loop and cubism_core_keyform_weights@0x584d90: outside when any of its parameter
    // bindings is; else one corner for each combination of the parameters whose fraction is not 0, the first such
    // parameter varying fastest. A corner's keyform is the sum of each parameter's key, plus its bit, times its stride
    // (the product of the earlier parameters' key counts); its weight the product, from 1 in parameter order, of the
    // fraction for a set bit and 1 less it for a clear one.
    private void KeyformWeights(int k)
    {
        int begin = Model.KeyformBindingBegins[k], count = Model.KeyformBindingCounts[k];
        for (int j = 0; j < count; j++)
            if (_keyOutside[Model.BindingIndices[begin + j]])
            {
                _bindingOutside[k] = true;
                return;
            }
        _bindingOutside[k] = false;
        int corners = 1, blended = 0;
        for (int j = 0; j < count; j++)
            if (_fraction[Model.BindingIndices[begin + j]] != 0f)
            {
                corners <<= 1;
                blended++;
            }
        if (blended >= 2) BlendedCornerBindings++;
        int[] index = _cornerIndex[k];
        float[] weight = _cornerWeight[k];
        _cornerCount[k] = corners;
        for (int c = 0; c < corners; c++)
        {
            index[c] = 0;
            weight[c] = 1f;
        }
        int stride = 1, bit = 1;
        for (int j = 0; j < count; j++)
        {
            int b = Model.BindingIndices[begin + j], key = _keyIndex[b];
            float t = _fraction[b];
            if (t == 0f)
            {
                for (int c = 0; c < corners; c++) index[c] += key * stride;
            }
            else
            {
                for (int c = 0; c < corners; c++)
                {
                    bool set = (c & bit) != 0;
                    index[c] += (set ? key + 1 : key) * stride;
                    weight[c] *= set ? t : 1f - t;
                }
                bit <<= 1;
            }
            stride = Model.ParameterBindingKeyCounts[b] * stride;
        }
    }

    // The interpolators (cubism_core_interpolate_parts@0x586520 and its kin): each value is the sum, from 0 in corner
    // order, of each corner's weight times its keyform's value.
    private float Blend(int binding, int begin, float[] values)
    {
        int[] index = _cornerIndex[binding];
        float[] weight = _cornerWeight[binding];
        float sum = 0f;
        for (int c = 0, n = _cornerCount[binding]; c < n; c++) sum += weight[c] * values[begin + index[c]];
        return sum;
    }

    // The points of a keyed object: for each corner in order, its weight times its keyform's points added to the sum.
    private void BlendPoints(int binding, int begin, int[] pointBegins, float[] destination)
    {
        int[] index = _cornerIndex[binding];
        float[] weight = _cornerWeight[binding];
        float[] points = Model.Points;
        Array.Clear(destination);
        for (int c = 0, n = _cornerCount[binding]; c < n; c++)
        {
            float w = weight[c];
            int at = pointBegins[begin + index[c]];
            for (int j = 0; j < destination.Length; j++) destination[j] = w * points[at + j] + destination[j];
        }
    }

    // cubism_core_interpolate_warps@0x587560
    private void InterpolateWarp(int w)
    {
        int binding = Model.WarpKeyformBindings[w], begin = Model.WarpKeyformBegins[w];
        _warpOpacity[w] = Blend(binding, begin, Model.WarpKeyformOpacities);
        BlendPoints(binding, begin, Model.WarpKeyformPointBegins, _warpPoints[w]);
    }

    // cubism_core_interpolate_rotations@0x586830 (and the gather, cubism_core_gather_rotation_keyforms@0x58b540, which
    // takes the reflect flags from the first corner's keyform).
    private void InterpolateRotation(int r)
    {
        Moc3Model m = Model;
        int binding = m.RotationKeyformBindings[r], begin = m.RotationKeyformBegins[r];
        _rotationOpacity[r] = Blend(binding, begin, m.RotationKeyformOpacities);
        _rotationAngle[r] = Blend(binding, begin, m.RotationKeyformAngles);
        _rotationOriginX[r] = Blend(binding, begin, m.RotationKeyformOriginXs);
        _rotationOriginY[r] = Blend(binding, begin, m.RotationKeyformOriginYs);
        _rotationScale[r] = Blend(binding, begin, m.RotationKeyformScales);
        int first = begin + _cornerIndex[binding][0];
        _rotationReflectX[r] = m.RotationKeyformReflectXs[first];
        _rotationReflectY[r] = m.RotationKeyformReflectYs[first];
    }

    // cubism_core_interpolate_meshes@0x5857d0: the opacity, the draw order (the sum plus 0.001, truncated) and the
    // points.
    private void InterpolateMesh(int i)
    {
        Moc3Model m = Model;
        int binding = m.MeshKeyformBindings[i], begin = m.MeshKeyformBegins[i];
        _meshOpacity[i] = Blend(binding, begin, m.MeshKeyformOpacities);
        _meshDrawOrder[i] = (int)(Blend(binding, begin, m.MeshKeyformDrawOrders) + 0.001f);
        BlendPoints(binding, begin, m.MeshKeyformPointBegins, _meshPoints[i]);
    }

    // cubism_core_warp_setup@0x589780: at the top its own opacity and a scale of 1; under a parent its grid mapped
    // through the parent in place, the parent's opacity times its own, and the parent's scale.
    private void SetUpWarp(int d)
    {
        int w = Model.DeformerSpecifics[d], parent = Model.DeformerParents[d];
        if (parent == -1)
        {
            _deformerOpacity[d] = _warpOpacity[w];
            _deformerScale[d] = 1f;
            return;
        }
        Transform(parent, _warpPoints[w], _warpPoints[w], Model.WarpPointCounts[w]);
        _deformerOpacity[d] = _deformerOpacity[parent] * _warpOpacity[w];
        _deformerScale[d] = _deformerScale[parent];
    }

    // cubism_core_rotation_setup@0x5880a0: at the top its own opacity and scale. Under a parent it probes the parent's
    // map at its origin with (0, -0.1), or (0, -10) under a rotation, forward or else backward and negated, the probe
    // shortened tenfold up to ten times; the angle from the probe to its image comes off its angle, its origin is
    // mapped, and its opacity and scale are the parent's times its own.
    private void SetUpRotation(int d)
    {
        Moc3Model m = Model;
        int r = m.DeformerSpecifics[d], parent = m.DeformerParents[d];
        if (parent == -1)
        {
            _deformerOpacity[d] = _rotationOpacity[r];
            _deformerScale[d] = _rotationScale[r];
            return;
        }
        float ox = _rotationOriginX[r], oy = _rotationOriginY[r];
        float probeX = 0f, probeY = m.DeformerKinds[parent] == Moc3DeformerKind.Rotation ? -10f : -0.1f;
        (float baseX, float baseY) = TransformPoint(parent, ox, oy);
        float f = 1f, dx = 0f, dy = 0f;
        for (int tries = 10; ;)
        {
            tries--;
            (float x, float y) = TransformPoint(parent, probeX * f + ox, probeY * f + oy);
            dx = x - baseX;
            dy = y - baseY;
            if (dx != 0f || dy != 0f) break;
            (x, y) = TransformPoint(parent, ox - f * probeX, oy - probeY * f);
            dx = x - baseX;
            dy = y - baseY;
            if (dx != 0f || dy != 0f)
            {
                dx *= -1f;
                dy *= -1f;
                break;
            }
            f *= 0.1f;
            if (tries == 0)
            {
                // Native warns ("[CSM] [W]RotationDeformer: Not found transformed Direction.") and measures from a
                // vector it never wrote; the port measures from none.
                dx = dy = 0f;
                break;
            }
        }
        float turn = AngleBetween(probeX, probeY, dx, dy);
        (float mappedX, float mappedY) = TransformPoint(parent, ox, oy);
        float degrees = turn * 180f / MathF.PI;
        _rotationOriginX[r] = mappedX;
        _rotationOriginY[r] = mappedY;
        _rotationAngle[r] = _rotationAngle[r] - degrees;
        _deformerOpacity[d] = _deformerOpacity[parent] * _rotationOpacity[r];
        float scale = _deformerScale[parent] * _rotationScale[r];
        _deformerScale[d] = scale;
        _rotationScale[r] = scale;
    }

    // cubism_core_angle_between@0x58be10: each direction's atan2 on the x87 in double, rounded to a float, their
    // difference, brought within ±π by steps of 2π.
    private static float AngleBetween(float ax, float ay, float bx, float by)
    {
        float a = (float)Math.Atan2(ay, ax), b = (float)Math.Atan2(by, bx);
        float d = a - b;
        while (d < -MathF.PI) d += 2f * MathF.PI;
        while (d > MathF.PI) d -= 2f * MathF.PI;
        return d;
    }

    private (float X, float Y) TransformPoint(int deformer, float x, float y)
    {
        _probe[0] = x;
        _probe[1] = y;
        Transform(deformer, _probe, _probe, 1);
        return (_probe[0], _probe[1]);
    }

    /// <summary>Maps <paramref name="count"/> points through a deformer as its transform does, in place when the two
    /// arrays are one.</summary>
    private void Transform(int deformer, float[] source, float[] destination, int count)
    {
        int s = Model.DeformerSpecifics[deformer];
        if (Model.DeformerKinds[deformer] == Moc3DeformerKind.Warp) WarpTransform(s, source, destination, count);
        else RotationTransform(s, source, destination, count);
    }

    // cubism_core_rotation_transform@0x588410: a = ((angle + base angle) × π) / 180 in floats, its sine and cosine by
    // the CRT in double, rounded; s the scale, and rx, ry -1 where reflected.
    private void RotationTransform(int r, float[] source, float[] destination, int count)
        => MapThroughRotation(_rotationAngle[r], Model.RotationBaseAngles[r], _rotationScale[r], _rotationOriginX[r],
                              _rotationOriginY[r], _rotationReflectX[r], _rotationReflectY[r], source, destination, count);

    /// <summary>The rotation transform of a rotation at <paramref name="angle"/> plus <paramref name="baseAngle"/>
    /// degrees, scaled, about its origin.</summary>
    internal static void MapThroughRotation(float angle, float baseAngle, float scale, float originX, float originY,
                                            bool reflectX, bool reflectY, float[] source, float[] destination, int count)
    {
        float a = (angle + baseAngle) * MathF.PI / 180f;
        float sin = (float)Math.Sin(a), cos = (float)Math.Cos(a);
        float rx = reflectX ? -1f : 1f, ry = reflectY ? -1f : 1f;
        float sinX = scale * sin * rx, sinY = -(scale * sin * ry), cosY = scale * cos * ry, cosX = scale * cos * rx;
        for (int i = 0; i < count; i++)
        {
            float x = source[2 * i], y = source[2 * i + 1];
            destination[2 * i] = y * sinY + x * cosX + originX;
            destination[2 * i + 1] = y * cosY + x * sinX + originY;
        }
    }

    // cubism_core_warp_transform@0x588710. A point of the unit square goes into its cell: its four corners blended
    // bilinearly where the warp has the corner flag, else the cell's two triangles. A point outside it follows an
    // affine map fitted to the grid's corners, alone beyond -2 and 3 on either axis, and between those and the square
    // in a band of cells whose far corners the fit gives. Every sum and product in the instructions' order.
    private void WarpTransform(int w, float[] source, float[] destination, int count)
    {
        int outside = 0, far = 0;
        MapThroughWarp(Model.WarpRows[w], Model.WarpColumns[w], Model.WarpCorners[w], _warpPoints[w], source,
                       destination, count, ref outside, ref far);
        OutsideWarpPoints += outside;
        FarWarpPoints += far;
    }

    /// <summary>The warp transform on a grid of <paramref name="rows"/> by <paramref name="cols"/> cells, its points
    /// <paramref name="g"/> (x, y pairs, row by row), counting the points it maps from outside the unit square and of
    /// those the ones beyond -2 and 3.</summary>
    internal static void MapThroughWarp(int rows, int cols, bool corners, float[] g, float[] source, float[] destination,
                                        int count, ref int outsidePoints, ref int farPoints)
    {
        int stride = cols + 1;
        bool fitted = false;
        float ax = 0f, ay = 0f, bx = 0f, by = 0f, cx = 0f, cy = 0f;
        for (int n = 0; n < count; n++)
        {
            float x = source[2 * n], y = source[2 * n + 1];
            float fx = x * cols, fy = y * rows;
            float rxOut, ryOut;
            if (!(x < 0f || y < 0f || 1f <= x || 1f <= y))
            {
                int ix = (int)fx, iy = (int)fy;
                int i = iy * stride + ix, j = i + stride;
                if ((uint)ix >= (uint)stride || (uint)iy >= (uint)rows || 2 * (j + 1) + 1 >= g.Length)
                    continue;                           // a NaN; native indexes out of the grid
                float tx = fx - ix, ox = 1f - tx, ty = fy - iy;
                if (corners)
                {
                    float oy = 1f - ty;
                    rxOut = g[2 * i + 2] * tx * oy + ox * g[2 * i] * oy + g[2 * j] * ox * ty + g[2 * j + 2] * tx * ty;
                    ryOut = g[2 * i + 3] * tx * oy + g[2 * i + 1] * ox * oy + g[2 * j + 1] * ox * ty +
                            g[2 * j + 3] * tx * ty;
                }
                else if (1f < ty + tx)
                {
                    float a = tx - 1f + ty, c = 1f - ty;
                    rxOut = g[2 * j + 2] * a + g[2 * j] * ox + c * g[2 * i + 2];
                    ryOut = a * g[2 * j + 3] + ox * g[2 * j + 1] + c * g[2 * i + 3];
                }
                else
                {
                    float a = ox - ty;
                    rxOut = a * g[2 * i] + tx * g[2 * i + 2] + g[2 * j] * ty;
                    ryOut = a * g[2 * i + 1] + g[2 * i + 3] * tx + ty * g[2 * j + 1];
                }
                destination[2 * n] = rxOut;
                destination[2 * n + 1] = ryOut;
                continue;
            }
            outsidePoints++;
            if (!fitted)
            {
                fitted = true;
                int bottomLeft = stride * rows, last = bottomLeft + cols;
                float dx1 = g[2 * last] - g[0], dy1 = g[2 * last + 1] - g[1];
                float dx2 = g[2 * cols] - g[2 * bottomLeft], dy2 = g[2 * cols + 1] - g[2 * bottomLeft + 1];
                ax = (dx2 + dx1) * 0.5f;
                ay = (dy2 + dy1) * 0.5f;
                bx = (dx1 - dx2) * 0.5f;
                by = (dy1 - dy2) * 0.5f;
                cy = (g[1] + g[2 * cols + 1] + g[2 * bottomLeft + 1] + g[2 * last + 1]) * 0.25f - dy1 * 0.5f;
                cx = (g[0] + g[2 * cols] + g[2 * bottomLeft] + g[2 * last]) * 0.25f - dx1 * 0.5f;
            }
            if (!(-2f < x && x < 3f && -2f < y && y < 3f))
            {
                farPoints++;
                destination[2 * n] = ax * x + cx + bx * y;
                destination[2 * n + 1] = ay * x + cy + by * y;
                continue;
            }
            // The band's cell: its corners c00, c10 (u = 1), c01 (v = 1) and c11, and the point's u and v in it.
            float c00x, c00y, c10x, c10y, c01x, c01y, c11x, c11y, u, v;
            if (0f < x)
            {
                if (1f <= x)
                {
                    if (0f < y)
                    {
                        float yFar = cy + ay * 3f, xFar = cx + ax * 3f;
                        if (y < 1f)
                        {
                            int iy = (int)fy == rows ? rows - 1 : (int)fy;
                            int a = iy * stride + cols, b = (iy + 1) * stride + cols;
                            v = fy - iy;
                            float y0 = (float)iy / rows, y1 = (float)(iy + 1) / rows;
                            c00x = g[2 * a];
                            c00y = g[2 * a + 1];
                            c01x = g[2 * b];
                            c01y = g[2 * b + 1];
                            c10x = bx * y0;
                            c11x = bx * y1;
                            c10y = by * y0;
                            c11y = by * y1;
                        }
                        else
                        {
                            v = (y - 1f) * 0.5f;
                            int a = stride * rows + cols;
                            c00x = g[2 * a];
                            c00y = g[2 * a + 1];
                            c11x = bx * 3f;
                            c01x = cx + ax + c11x;
                            c11y = by * 3f;
                            c01y = cy + ay + c11y;
                            c10x = bx;
                            c10y = by;
                        }
                        c11x = c11x + xFar;
                        c10y = c10y + yFar;
                        c10x = c10x + xFar;
                        c11y = c11y + yFar;
                    }
                    else
                    {
                        c01x = g[2 * cols];
                        c01y = g[2 * cols + 1];
                        c11x = cx + ax * 3f;
                        c11y = cy + ay * 3f;
                        v = (y - -2f) * 0.5f;
                        c00x = cx + ax - (bx + bx);
                        c10x = c11x - (bx + bx);
                        c10y = c11y - (by + by);
                        c00y = cy + ay - (by + by);
                    }
                    u = (x - 1f) * 0.5f;
                }
                else
                {
                    int ix = (int)fx == cols ? cols - 1 : (int)fx;
                    u = fx - ix;
                    float x0 = (float)ix / cols, x1 = (float)(ix + 1) / cols;
                    if (0f < y)
                    {
                        if (y < 1f) continue;           // in the square: unreachable (native logs an error)
                        int a = stride * rows + ix;
                        c00x = g[2 * a];
                        c00y = g[2 * a + 1];
                        v = (y - 1f) * 0.5f;
                        c01x = ax * x0 + cx + bx * 3f;
                        c10x = g[2 * a + 2];
                        c10y = g[2 * a + 3];
                        c11x = ax * x1 + cx + bx * 3f;
                        c01y = ay * x0 + cy + by * 3f;
                        c11y = ay * x1 + cy + by * 3f;
                    }
                    else
                    {
                        c11x = g[2 * ix + 2];
                        c11y = g[2 * ix + 3];
                        c01x = g[2 * ix];
                        c00x = ax * x0 + cx - (bx + bx);
                        c01y = g[2 * ix + 1];
                        v = (y - -2f) * 0.5f;
                        c00y = ay * x0 + cy - (by + by);
                        c10x = ax * x1 + cx - (bx + bx);
                        c10y = ay * x1 + cy - (by + by);
                    }
                }
            }
            else
            {
                if (0f < y)
                {
                    float left = cy - (ay + ay), xLeft = cx - (ax + ax), yTerm;
                    if (y < 1f)
                    {
                        int iy = (int)fy == rows ? rows - 1 : (int)fy;
                        v = fy - iy;
                        float y0 = (float)iy / rows, y1 = (float)(iy + 1) / rows;
                        int a = iy * stride, b = (iy + 1) * stride;
                        c10x = g[2 * a];
                        c10y = g[2 * a + 1];
                        c11x = g[2 * b];
                        c11y = g[2 * b + 1];
                        c01x = bx * y1;
                        c00x = bx * y0;
                        c00y = by * y0;
                        yTerm = by * y1;
                    }
                    else
                    {
                        int a = stride * rows;
                        v = (y - 1f) * 0.5f;
                        c10x = g[2 * a];
                        c10y = g[2 * a + 1];
                        c01x = bx * 3f;
                        c11x = c01x + cx;
                        yTerm = by * 3f;
                        c11y = yTerm + cy;
                        c00y = by;
                        c00x = bx;
                    }
                    c00x = c00x + xLeft;
                    c00y = left + c00y;
                    c01x = c01x + xLeft;
                    c01y = left + yTerm;
                }
                else
                {
                    c11x = g[0];
                    c11y = g[1];
                    c01y = cy - (ay + ay);
                    c01x = cx - (ax + ax);
                    v = (y - -2f) * 0.5f;
                    c10x = cx - (bx + bx);
                    c00x = c01x - (bx + bx);
                    c00y = c01y - (by + by);
                    c10y = cy - (by + by);
                }
                u = (x - -2f) * 0.5f;
            }
            if (1f < v + u)
            {
                float ov = 1f - v, ou = 1f - u;
                destination[2 * n] = (c01x - c11x) * ou + c11x + (c10x - c11x) * ov;
                destination[2 * n + 1] = (c01y - c11y) * ou + c11y + (c10y - c11y) * ov;
            }
            else
            {
                destination[2 * n] = (c10x - c00x) * u + c00x + (c01x - c00x) * v;
                destination[2 * n + 1] = (c10y - c00y) * u + c00y + (c01y - c00y) * v;
            }
        }
    }

    // cubism_core_update_render_orders@0x584fe0 for the one group whose objects are meshes: each object's draw order,
    // or the group's minimum when its mesh is disabled, bucketed by that value in object order, the buckets numbered in
    // rising order. A value outside the group's range, where native writes outside its buckets, is held to it.
    private void UpdateRenderOrders()
    {
        int[] objects = Model.DrawOrderMeshes;
        int min = Model.DrawOrderMinimum, max = Model.DrawOrderMaximum;
        for (int o = 0; o < objects.Length; o++) _sorted[o] = o;
        Array.Sort(_sorted, (a, b) =>
        {
            int va = Bucket(objects[a]), vb = Bucket(objects[b]);
            return va != vb ? va.CompareTo(vb) : a.CompareTo(b);
        });
        for (int n = 0; n < _sorted.Length; n++)
        {
            int mesh = objects[_sorted[n]];
            _renderOrder[mesh] = n;
            _sorted[n] = mesh;
        }

        int Bucket(int mesh) => Math.Clamp(_meshEnabled[mesh] ? _meshDrawOrder[mesh] : min, min, Math.Max(min, max));
    }
}
