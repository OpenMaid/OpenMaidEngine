namespace Ome.Engine.Moc3;

/// <summary>
/// The matrix a model is drawn with, as AGE 4.85Q builds it (docs/engine-re.md, "4.85Q's Live2D", "The draw";
/// docs/superpowers/specs/2026-12-01-cubism3-design.md §2.1, §3.5): <c>age_live2d_manager_draw_slot@0x4a7d00</c> makes
/// a projection from four elements of the record's world matrix and the screen's size, and
/// <c>age_live2d_model_draw@0x4a89b0</c> multiplies the model matrix by it
/// (<c>cubism_CubismMatrix44_multiply@0x5610f0</c>). Matrices are 16 floats, row-major, for row vectors: a point (x, y,
/// 0, 1) times the matrix gives clip space.
/// </summary>
public static class Moc3Projection
{
    /// <summary>The model matrix's scale as a load makes it (<c>cubism_CubismModelMatrix_ctor@0x563800</c>): 2 over the
    /// canvas's height in units, on both axes.</summary>
    public static float ModelScale(Moc3Model model) => 2f / model.CanvasHeightUnits;

    /// <summary>The matrix <c>age_live2d_manager_draw_slot</c> hands the renderer: the model matrix (whose scale
    /// <paramref name="modelScale"/> the slot keeps, and which the second branch fits to a width of 2 for good, as
    /// <c>cubism_CubismModelMatrix_set_width@0x563b70</c> does) times the projection from <paramref name="m0"/>,
    /// <paramref name="m5"/>, <paramref name="m12"/> and <paramref name="m13"/> of the record's matrix and the screen's
    /// <paramref name="width"/> by <paramref name="height"/>. Native multiplies the scales and translations by the
    /// letterboxed screen's size over the back buffer's (<paramref name="fittedWidth"/> over <paramref
    /// name="targetWidth"/>, each axis only when its fitted size is not 0); the port passes 0, since it scales the
    /// whole frame afterwards.</summary>
    public static float[] Build(Moc3Model model, ref float modelScale, float m0, float m5, float m12, float m13,
                                int width, int height, int targetWidth = 0, int targetHeight = 0, int fittedWidth = 0,
                                int fittedHeight = 0)
    {
        float w = width, h = height;
        float tx = 0f, ty = 0f;
        if (m12 != 0f)
        {
            float t = m12 + 0f;
            if (fittedWidth != 0) t *= (float)fittedWidth / targetWidth;
            tx = t / (w * 0.5f);
        }
        if (m13 != 0f)
        {
            float t = m13 + 0f;
            if (fittedHeight != 0) t *= (float)fittedHeight / targetHeight;
            ty = t / (h * 0.5f);
        }
        float sx = m0, sy = m5;
        // The screen's sizes compare as unsigned ints, as native's do.
        if (model.CanvasWidthUnits <= 1f || (uint)height <= (uint)width)
        {
            sx *= h / w;
            if (fittedWidth != 0) sx *= (float)fittedWidth / targetWidth;
            if (fittedHeight != 0) sy = ((float)fittedHeight / targetHeight) * sy;
        }
        else
        {
            modelScale = 2f / model.CanvasWidthUnits;
            sy = (w / h) * sy;
            if (fittedWidth != 0) sx *= (float)fittedWidth / targetWidth;
            if (fittedHeight != 0) sy *= (float)fittedHeight / targetHeight;
        }
        float[] projection = Identity();
        projection[0] = sx;
        projection[5] = sy;
        projection[12] = tx;
        projection[13] = ty;
        float[] modelMatrix = Identity();
        modelMatrix[0] = modelScale;
        modelMatrix[5] = modelScale;
        return Multiply(modelMatrix, projection);
    }

    /// <summary>A point in canvas units (y up) to the screen's pixels (y down) through <paramref name="matrix"/>:
    /// <c>x = (ndc.x + 1) × w / 2</c>, <c>y = (1 - ndc.y) × h / 2</c>, as Direct3D 11's viewport maps clip space; w is
    /// 1, since the matrices are affine.</summary>
    public static (float X, float Y) ToScreen(float[] matrix, float x, float y, int width, int height)
    {
        float cx = x * matrix[0] + y * matrix[4] + matrix[12];
        float cy = x * matrix[1] + y * matrix[5] + matrix[13];
        return ((cx + 1f) * width * 0.5f, (1f - cy) * height * 0.5f);
    }

    // cubism_CubismMatrix44_multiply@0x5610f0: a times b, each element a sum from 0 in k order.
    internal static float[] Multiply(float[] a, float[] b)
    {
        var result = new float[16];
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 4; j++)
            {
                float sum = 0f;
                for (int k = 0; k < 4; k++) sum += a[i * 4 + k] * b[k * 4 + j];
                result[i * 4 + j] = sum;
            }
        return result;
    }

    private static float[] Identity() => [1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f];
}
