using System.Numerics;
using System.Runtime.CompilerServices;
using Ome.Engine.Devices;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

/// <summary>
/// AGE 4.43B's models in the frame lowering (docs/superpowers/specs/2026-12-03-koukaku-models-design.md §3.4; native's
/// draw is gfx_model_draw_at_handle@0x49e0e0). A walk that draws models (the frame walk, and op 0x20c's into a render
/// target) keeps one depth buffer: the polygons it drew before a model write their depth first, and each model, its
/// slot advanced and posed, is drawn into an image of its own (<see cref="MeshRasterizer"/>), which the frame carries
/// as a texture item with the model's blend. The renderers draw it as any texture.
/// </summary>
public sealed partial class Graphics
{
    /// <summary>The asset id of every model's image, apart from the surfaces' (<c>int.MinValue</c> plus the slot), the
    /// drawings' (<see cref="DrawingAssetId"/>) and the catalog's; the model's handle is its dynamic key.</summary>
    public const int MeshModelAssetId = int.MinValue + 0x50000000;

    private readonly MeshRasterizer _meshRaster = new();
    // The polygons a walk drew since its last model, whose depth the next model's draw writes first.
    private readonly List<PolygonRenderState> _meshWalkPolygons = new();
    // Scratch for a pose: each frame's local and combined matrices, and each vertex's place and light.
    private Matrix4x4[] _meshLocal = [], _meshCombined = [];
    private Vector4[] _meshClip = [];
    private Vector3[] _meshLight = [];

    /// <summary>
    /// The models of one walk (spec §3.4, "Which walks draw models"): a walk that does not draw them passes each by.
    /// <see cref="Polygon"/> hears every polygon the walk draws and <see cref="Model"/> every model it reaches, in its
    /// order. The first model clears the depth buffer to the walk's target size.
    /// </summary>
    private struct MeshModelWalk(Graphics graphics, bool draws, int width, int height)
    {
        private bool _started;

        public readonly bool Draws => draws;

        /// <summary>The walk drew a polygon: a later model tests against its depth.</summary>
        public readonly void Polygon(PolygonRenderState polygon)
        {
            if (draws && polygon.Depths is { Length: > 0 }) graphics._meshWalkPolygons.Add(polygon);
        }

        /// <summary>The walk reaches a model: true when it drew a pixel, its item then added.</summary>
        public bool Model(long handle, MeshModelRenderState model, List<FrameItem> items)
        {
            if (!draws) return false;
            if (!_started)
            {
                _started = true;
                graphics._meshRaster.BeginWalk(width, height);
            }
            return graphics.LowerMeshModel(handle, model, items);
        }

        /// <summary>The walk ends: its polygons are dropped with it.</summary>
        public readonly void End() => graphics._meshWalkPolygons.Clear();
    }

    // One model's turn (gfx_model_draw_at_handle): an empty slot is skipped silently, nothing advanced; otherwise the
    // slot's clock moves by the frame's delta (mesh_slot_advance_time@0x489e30), or takes the drive step's pin, and the
    // model is posed and drawn.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private bool LowerMeshModel(long handle, MeshModelRenderState model, List<FrameItem> items)
    {
        if (!_scene3D.Meshes.TryGetValue(model.Slot, out Scene3DMesh mesh) || mesh.Hierarchy is not { } slot)
            return false;
        if (State.ModelTimePin is { } pin) slot.Clock = pin;
        else
        {
            int delta = unchecked((int)(State.CurrentFrameTimeMilliseconds - State.PreviousFrameTimeMilliseconds));
            slot.Clock += Math.Max(0, delta) / 1000.0;
        }
        foreach (PolygonRenderState polygon in _meshWalkPolygons)
            _meshRaster.WriteDepth(polygon.Geometry.Vertices, polygon.Depths);
        _meshWalkPolygons.Clear();
        if (_screenWidth <= 0 || _screenHeight <= 0 || _meshRaster.Width <= 0 || _meshRaster.Height <= 0) return false;

        XModel pose = slot.Model;
        int frames = pose.Frames.Count;
        if (_meshLocal.Length < frames)
        {
            _meshLocal = new Matrix4x4[frames];
            _meshCombined = new Matrix4x4[frames];
        }
        Span<Matrix4x4> local = _meshLocal.AsSpan(0, frames), combined = _meshCombined.AsSpan(0, frames);
        pose.Pose(slot.Clock, local);
        pose.Combine(local, model.World, combined);

        Matrix4x4 viewProjection = View() * Projection(_screenWidth, _screenHeight, _scene3D.Projection);
        Vector3 ambient = Rgb(_scene3D.AmbientArgb ?? 0);
        var color = new Vector4(((model.Argb >> 16) & 0xff) / 255f, ((model.Argb >> 8) & 0xff) / 255f,
                                (model.Argb & 0xff) / 255f, (model.Argb >> 24) / 255f);
        _meshRaster.BeginImage(model.Blend);
        foreach (XModelFrame frame in pose.DrawOrder)
        {
            // mesh_frames_draw_containers@0x475f40 walks the containers but draws the list's head each time.
            int containers = frame.Meshes.Count;
            for (int container = 0; container < containers; container++)
                DrawMeshContainer(frame.Meshes[0], combined[frame.Index], viewProjection, ambient, color, slot);
        }
        RgbaImage? image = _meshRaster.EndImage(out int left, out int top);
        if (image == null) return false;
        BlendKind blend = model.Blend switch
        {
            FramePolygonBlend.Additive => BlendKind.Additive,
            FramePolygonBlend.Subtractive => BlendKind.Subtractive,
            _ => BlendKind.Alpha,
        };
        items.Add(new FrameItem(FrameItemKind.Texture, image, MeshModelAssetId, true, handle, -1, 0, 0, image.Width,
                                image.Height, new Affine2D(1, 0, 0, 1, left, top), 1f, 0xffffff, 0, true, blend));
        return true;
    }

    // mesh_container_draw@0x4759c0: the world is the frame's combined matrix; each material in order, coloured by the
    // model's colour (mesh_material_apply_draw_colors@0x475290), draws its triangles with its texture. Direct3D lights
    // each vertex (§2.5): the emissive, the ambient (the diffuse) times op 0x32d's colour, and the diffuse times each
    // directional light, with the normal through the inverse transpose of the world, not renormalized.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private void DrawMeshContainer(XModelMesh mesh, Matrix4x4 world, Matrix4x4 viewProjection, Vector3 ambient,
                                   Vector4 color, Scene3DHierarchy slot)
    {
        XModelVertex[] vertices = mesh.VertexArray;
        if (_meshClip.Length < vertices.Length)
        {
            _meshClip = new Vector4[vertices.Length];
            _meshLight = new Vector3[vertices.Length];
        }
        Matrix4x4 clipFromMesh = world * viewProjection;
        Matrix4x4 normalMatrix = Matrix4x4.Invert(world, out Matrix4x4 inverse) ? Matrix4x4.Transpose(inverse) : world;
        for (int index = 0; index < vertices.Length; index++)
        {
            _meshClip[index] = Vector4.Transform(new Vector4(vertices[index].Position, 1f), clipFromMesh);
            _meshLight[index] = LightAt(Vector3.TransformNormal(vertices[index].Normal, normalMatrix), ambient);
        }
        int[] indices = mesh.IndexArray;
        int[] triangleMaterials = mesh.TriangleMaterialArray;
        XModelMaterial[] materials = mesh.MaterialArray;
        int cullMode = State.CullMode;
        for (int triangle = 0; triangle < triangleMaterials.Length; triangle++)
        {
            XModelMaterial material = materials[triangleMaterials[triangle]];
            RgbaImage? texture = slot.TextureOf(material)?.Image;
            int a = indices[triangle * 3], b = indices[triangle * 3 + 1], c = indices[triangle * 3 + 2];
            _meshRaster.Draw(Corner(a), Corner(b), Corner(c), texture, cullMode);

            MeshCorner Corner(int vertex)
                => new(_meshClip[vertex], MeshLitColor(material, _meshLight[vertex], color),
                       vertices[vertex].TextureCoordinate);
        }
    }

    // A vertex's colour: every material colour times the model's (alpha included), then the fixed function's sum, each
    // channel clamped to 0..1; the alpha is the diffuse's.
    private static Vector4 MeshLitColor(XModelMaterial material, Vector3 light, Vector4 color)
    {
        Vector4 diffuse = material.Diffuse;
        Vector3 rgb = (material.Emissive + new Vector3(diffuse.X, diffuse.Y, diffuse.Z) * light)
                      * new Vector3(color.X, color.Y, color.Z);
        return Vector4.Clamp(new Vector4(rgb, diffuse.W * color.W), Vector4.Zero, Vector4.One);
    }
}
