using System.Numerics;
using Ome.Engine.Devices;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

// AGE 4.82J's leaves (DirectXToolKitEffects; docs/engine-re.md, "4.82J's CMO meshes and leaves"). Native draws each
// leaf's .CMO model with DirectX Tool Kit's Model::Draw, its BasicEffects updated by the leaf's lambda; the port lights
// the model's vertices as BasicEffect's vertex shader does and hands the renderers polygon items, one a part.
public sealed partial class Graphics
{
    // Scratch for one part's vertices: where each lands and its colour, unclamped, reused part to part.
    private Vector4[] _modelClip = [];
    private Vector4[] _modelColor = [];
    private readonly List<(float Depth, int Index)> _leafOrder = new();
    private readonly List<FramePolygonVertex> _modelCorners = new();
    private readonly List<FramePolygonVertex> _modelOverflow = new();

    /// <summary>
    /// The leaves as effect_leaf_draw@0x49cb50 draws them (nothing while one of the effect's meshes holds no model, as a
    /// run with no catalog loads none); for
    /// each leaf (leaf_particle_draw_model@0x49c800) the world scale · rotation · translation, the rotation
    /// DirectXMath's from the leaf's angles read as (pitch, yaw, roll) (xm_quaternion_rotation_roll_pitch_yaw_from_vector
    /// @0x49d400), and the view and projection the display was handed (<see cref="Scene3DState.EffectView"/>); each
    /// BasicEffect given op 0x33f's colour as its diffuse colour and the fade as its alpha
    /// (leaf_draw_update_effect_lambda@0x49d860), drawn in op 0x33f's blend with the default rasterizer state
    /// (leaf_draw_custom_state_lambda@0x49d7f0: counter-clockwise triangles culled). Native depth tests the leaves
    /// against each other (an opaque part draws with DepthDefault); the port, which has no depth buffer, lowers them
    /// farthest first by their centres in the view, equal depths in index order.
    /// </summary>
    private void LowerModelLeaves(List<FrameItem> items, Scene3DLeafEffect effect)
    {
        foreach (Scene3DMesh mesh in effect.Meshes)
            if (mesh.Model == null) return;
        Matrix4x4 view = _scene3D.EffectView;
        Matrix4x4 viewProjection = view * Projection(_screenWidth, _screenHeight, _scene3D.EffectProjection);
        Vector3 diffuse = Rgb(_scene3D.LeafColorArgb);
        IReadOnlyList<Scene3DLeaf> leaves = effect.Leaves;
        _leafOrder.Clear();
        for (int index = 0; index < leaves.Count; index++)
            _leafOrder.Add((Vector3.Transform(leaves[index].Position, view).Z, index));
        _leafOrder.Sort((a, b) => a.Depth != b.Depth ? b.Depth.CompareTo(a.Depth) : a.Index.CompareTo(b.Index));
        foreach ((_, int index) in _leafOrder)
        {
            Scene3DLeaf leaf = leaves[index];
            Matrix4x4 world = Matrix4x4.CreateScale(leaf.Scale)
                              * Matrix4x4.CreateFromYawPitchRoll(leaf.Rotation.Y, leaf.Rotation.X, leaf.Rotation.Z)
                              * Matrix4x4.CreateTranslation(leaf.Position);
            LowerModel(effect.Meshes[leaf.Mesh].Model!, world, world * viewProjection, diffuse,
                       Scene3DLeafEffect.Fade(leaf.Position.Y), items);
        }
    }

    // Model::Draw (dxtk_model_draw@0x4f9c30): every mesh's opaque parts, then every mesh's alpha parts (a material whose
    // diffuse alpha is below 1), each part in submesh order: a polygon item with its material's texture, and another for
    // the colour past 1 (LowerPart).
    private void LowerModel(Scene3DModel model, Matrix4x4 world, Matrix4x4 clipFromModel, Vector3 diffuse, float alpha,
                            List<FrameItem> items)
    {
        // BasicEffect's normals go through the world's inverse transpose and are normalized again.
        Matrix4x4 normalMatrix = Matrix4x4.Invert(world, out Matrix4x4 inverse) ? Matrix4x4.Transpose(inverse) : world;
        for (int pass = 0; pass < 2; pass++)
            foreach (CmoMesh mesh in model.Model.Meshes)
                foreach (CmoSubmesh part in mesh.Submeshes)
                {
                    CmoMaterial material = mesh.Materials[part.Material];
                    if (material.IsAlpha != (pass == 1)) continue;
                    var (geometry, overflow) = LowerPart(mesh, part, material, normalMatrix, clipFromModel, diffuse,
                                                         alpha);
                    if (geometry == null) continue;
                    Scene3DTexture? texture = model.TextureOf(material);
                    items.Add(Item(geometry));
                    if (overflow != null) items.Add(Item(overflow));

                    FrameItem Item(FramePolygonGeometry polygon) => texture is { } picture
                        ? FrameItem.PolygonItem(polygon, 1f, picture.Image, picture.AssetId, false, 0, -1)
                        : FrameItem.PolygonItem(polygon, 1f);
                }
    }

    // A part's triangles (ModelMeshPart: PrimCount · 3 indices from StartIndex; the port draws those inside the index
    // buffer), each kept as Faces keeps one. ModelMeshPart's sampler wraps (LinearWrap) and a polygon item's clamps, so
    // each triangle's texture coordinates move by whole textures to start in [0, 1); a triangle that spans a texture's
    // edge would still clamp there.
    //
    // BasicEffect's colour is not clamped before the pixel shader multiplies the texel by it, so a lit white leaf draws
    // brighter than its texture; a polygon item's colour is a byte, at most 1. So where a part's colour passes 1 it is
    // lowered twice: once with the colour clamped, once with the colour past 1 in the overflow blend, both with the
    // same alpha. Together they add texel · colour · alpha, as native's one draw does, except where the texel times the
    // colour passes 1: native clamps that product, the frame only the sum.
    private (FramePolygonGeometry? Geometry, FramePolygonGeometry? Overflow) LowerPart(
        CmoMesh mesh, CmoSubmesh part, CmoMaterial material, Matrix4x4 normalMatrix, Matrix4x4 clipFromModel,
        Vector3 diffuse, float alpha)
    {
        CmoVertex[] vertices = mesh.VertexBuffers[part.VertexBuffer];
        ushort[] indices = mesh.IndexBuffers[part.IndexBuffer];
        if (_modelClip.Length < vertices.Length)
        {
            _modelClip = new Vector4[vertices.Length];
            _modelColor = new Vector4[vertices.Length];
        }
        for (int index = 0; index < vertices.Length; index++)
        {
            _modelClip[index] = Vector4.Transform(new Vector4(vertices[index].Position, 1f), clipFromModel);
            _modelColor[index] = BasicEffectColor(vertices[index], normalMatrix, material, diffuse, alpha);
        }

        long first = (uint)part.StartIndex;
        long end = Math.Min(first + (long)(uint)part.PrimitiveCount * 3, indices.Length);
        List<FramePolygonVertex> corners = _modelCorners, overflow = _modelOverflow;
        corners.Clear();
        overflow.Clear();
        bool overflows = false;
        for (long at = first; at + 3 <= end; at += 3)
        {
            int a = indices[at], b = indices[at + 1], c = indices[at + 2];
            if (!Faces(_modelClip[a], _modelClip[b], _modelClip[c])) continue;
            Vector2 ta = vertices[a].TexCoord, tb = vertices[b].TexCoord, tc = vertices[c].TexCoord;
            var shift = new Vector2(MathF.Floor(MathF.Min(ta.X, MathF.Min(tb.X, tc.X))),
                                    MathF.Floor(MathF.Min(ta.Y, MathF.Min(tb.Y, tc.Y))));
            Corner(a, ta - shift);
            Corner(b, tb - shift);
            Corner(c, tc - shift);
        }
        if (corners.Count == 0) return (null, null);
        FramePolygonBlend blend = _scene3D.EffectBlend;
        return (new FramePolygonGeometry([.. corners], blend),
                overflows ? new FramePolygonGeometry([.. overflow], OverflowBlend(blend)) : null);

        void Corner(int vertex, Vector2 uv)
        {
            (float x, float y) = ScreenDirect3D11(_modelClip[vertex]);
            Vector4 color = _modelColor[vertex];
            uint alphaByte = UnitByte(color.W) << 24, past = Pack(color, 1f);
            overflows |= past != 0;
            corners.Add(new FramePolygonVertex(x, y, alphaByte | Pack(color, 0f), uv.X, uv.Y));
            overflow.Add(new FramePolygonVertex(x, y, alphaByte | past, uv.X, uv.Y));
        }

        static uint Pack(Vector4 color, float from)
            => UnitByte(color.X - from) << 16 | UnitByte(color.Y - from) << 8 | UnitByte(color.Z - from);
    }

    // The overflow adds what the clamped colour left out: onto the frame for the alpha and additive blends, taken away
    // for the reverse subtract. A replace has no split that sums to native's; the port adds the overflow to it.
    private static FramePolygonBlend OverflowBlend(FramePolygonBlend blend)
        => blend == FramePolygonBlend.Subtractive ? FramePolygonBlend.Subtractive : FramePolygonBlend.Additive;

    // The viewport's mapping with Direct3D 11's pixel centres, which are the renderers' own: a corner lands where the
    // viewport puts it, without the half pixel Screen adds for Direct3D 9.
    private (float X, float Y) ScreenDirect3D11(Vector4 clip)
    {
        float x = clip.X / clip.W, y = clip.Y / clip.W;
        return ((1f + x) * _effectViewport.Width / 2f, (1f - y) * _effectViewport.Height / 2f);
    }

    // BasicEffect's vertex lighting (DirectX Tool Kit's Shaders/BasicEffect.fx, Lighting.fxh's ComputeLights) with the
    // constants EffectLights::SetConstants makes of what the leaf's lambda set: the diffuse colour and the alpha, the
    // display's ambient light (1, 1, 1), which op 0x32d never reaches, and lights 0 to 2, each direction as op 0x32e gave
    // it. Diffuse = (Σ max(0, -Lᵢ·N) Cᵢ · diffuse + emissive + ambient · diffuse) · alpha with N the normal renormalized,
    // its alpha the alpha, both times the vertex's colour, unclamped; the pixel shader multiplies the texture in.
    // Specular is not drawn: the effect factory disables it for a material whose specular colour is 0, as every catalog
    // material's is.
    private Vector4 BasicEffectColor(in CmoVertex vertex, Matrix4x4 normalMatrix, CmoMaterial material, Vector3 diffuse,
                                     float alpha)
    {
        Vector3 normal = Vector3.TransformNormal(vertex.Normal, normalMatrix);
        float length = normal.Length();
        normal = length > 0 ? normal / length : Vector3.Zero;
        Vector3 lit = Vector3.Zero;
        IReadOnlyList<Scene3DLight?> lights = _scene3D.Lights;
        for (int index = 0; index < Scene3DState.DirectXToolKitLightCount; index++)
        {
            if (lights[index] is not { } light) continue;
            float dot = -(light.Direction.X * normal.X + light.Direction.Y * normal.Y + light.Direction.Z * normal.Z);
            if (dot > 0) lit += Rgb(light.DiffuseArgb) * dot;
        }
        var emissive = new Vector3(material.Emissive.X, material.Emissive.Y, material.Emissive.Z);
        Vector3 color = (lit * diffuse + emissive + diffuse) * alpha;
        return new Vector4(color, alpha) * vertex.Color;
    }
}
