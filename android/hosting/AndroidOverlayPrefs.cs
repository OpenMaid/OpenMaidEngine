using System.Text;
using System.Text.Json;

namespace Ome.Engine.Hosting;

/// <summary>
/// The overlay's per-game settings: whether the virtual pad shows, whether every floating control is hidden, the
/// controls' opacity level (0 faint, 1 normal, 2 solid) and a custom pad layout (null for the default).
/// </summary>
internal sealed record AndroidOverlayPrefs(bool VirtualKeys = false, bool Hidden = false, int Opacity = 1,
                                           IReadOnlyList<AndroidPadItem>? Layout = null)
{
    public const string FileName = "android-overlay.json";
    public const int MaximumBytes = 64 * 1024;
    public static readonly float[] OpacityLevels = [0.45f, 0.72f, 0.95f];

    public float Alpha => OpacityLevels[Math.Clamp(Opacity, 0, OpacityLevels.Length - 1)];

    /// <summary>Reads settings leniently: a damaged field takes its default, and a layout with any bad item is
    /// dropped whole for the default pad.</summary>
    public static AndroidOverlayPrefs Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json) || Encoding.UTF8.GetByteCount(json) > MaximumBytes) return new();
        try
        {
            using var document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return new();
            bool Bool(string name, bool fallback)
                => root.TryGetProperty(name, out var v) && v.ValueKind is JsonValueKind.True or JsonValueKind.False
                    ? v.GetBoolean() : fallback;
            int opacity = root.TryGetProperty("opacity", out var o) && o.TryGetInt32(out int level)
                ? Math.Clamp(level, 0, OpacityLevels.Length - 1) : 1;
            return new(Bool("virtualKeys", false), Bool("hidden", false), opacity, ParseLayout(root));
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException)
        {
            return new();
        }
    }

    private static AndroidPadItem[]? ParseLayout(JsonElement root)
    {
        if (!root.TryGetProperty("layout", out var layout) || layout.ValueKind != JsonValueKind.Array) return null;
        if (layout.GetArrayLength() > AndroidPadLayout.MaximumItems) return null;
        var items = new List<AndroidPadItem>();
        foreach (JsonElement element in layout.EnumerateArray())
        {
            if (element.ValueKind != JsonValueKind.Object
                || !element.TryGetProperty("kind", out var kindValue) || kindValue.ValueKind != JsonValueKind.String
                || kindValue.GetString() is not { } kindName
                || !TryNumber(element, "x", out double x) || !TryNumber(element, "y", out double y)
                || !TryNumber(element, "size", out double size))
                return null;
            AndroidPadItemKind kind;
            AndroidPadKey key = AndroidPadKey.Up;
            if (kindName == "dpad") kind = AndroidPadItemKind.DPad;
            else if (kindName == "key" && element.TryGetProperty("key", out var keyValue)
                     && keyValue.ValueKind == JsonValueKind.String
                     && keyValue.GetString() is { } keyName
                     && Enum.TryParse(keyName, ignoreCase: false, out key)
                     && Array.IndexOf(AndroidPadKeys.Mappable, key) >= 0)
                kind = AndroidPadItemKind.Key;
            else return null;
            items.Add(AndroidPadLayout.Normalize(new(kind, key, x, y, size)));
        }
        return [.. items];

        static bool TryNumber(JsonElement element, string name, out double value)
        {
            value = 0;
            return element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number
                   && v.TryGetDouble(out value) && double.IsFinite(value);
        }
    }

    public string Serialize()
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
        {
            writer.WriteStartObject();
            writer.WriteNumber("version", 1);
            writer.WriteBoolean("virtualKeys", VirtualKeys);
            writer.WriteBoolean("hidden", Hidden);
            writer.WriteNumber("opacity", Math.Clamp(Opacity, 0, OpacityLevels.Length - 1));
            if (Layout != null)
            {
                writer.WriteStartArray("layout");
                foreach (var raw in Layout.Take(AndroidPadLayout.MaximumItems))
                {
                    var item = AndroidPadLayout.Normalize(raw);
                    writer.WriteStartObject();
                    writer.WriteString("kind", item.Kind == AndroidPadItemKind.DPad ? "dpad" : "key");
                    if (item.Kind == AndroidPadItemKind.Key) writer.WriteString("key", item.Key.ToString());
                    writer.WriteNumber("x", Math.Round(item.X, 4));
                    writer.WriteNumber("y", Math.Round(item.Y, 4));
                    writer.WriteNumber("size", Math.Round(item.Size, 4));
                    writer.WriteEndObject();
                }
                writer.WriteEndArray();
            }
            writer.WriteEndObject();
        }
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    /// <summary>Loads the settings in <paramref name="directory"/>, or defaults when there are none or they cannot be
    /// read.</summary>
    public static AndroidOverlayPrefs Load(string? directory)
    {
        if (directory == null) return new();
        try
        {
            var file = new FileInfo(Path.Combine(directory, FileName));
            if (!file.Exists || file.Length > MaximumBytes) return new();
            return Parse(File.ReadAllText(file.FullName, Encoding.UTF8));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return new();
        }
    }

    /// <summary>Writes the settings through a temporary file so a crash never leaves half a file.</summary>
    public void Save(string directory)
    {
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, FileName);
        string temporary = path + ".tmp";
        File.WriteAllText(temporary, Serialize(), new UTF8Encoding(false));
        File.Move(temporary, path, overwrite: true);
    }
}
