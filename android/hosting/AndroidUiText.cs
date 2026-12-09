namespace Ome.Android.Hosting;

internal static class AndroidUiText
{
    private static int _chinese;

    internal static bool Chinese => Volatile.Read(ref _chinese) != 0;

    internal static bool IsChinese(string? saved, string? deviceLocale)
    {
        string language = (deviceLocale ?? "").Split('-', '_')[0];
        return saved == "zh-Hans" || (saved != "en" && language.Equals("zh", StringComparison.OrdinalIgnoreCase));
    }

    internal static void Select(string? saved, string? deviceLocale) =>
        Volatile.Write(ref _chinese, IsChinese(saved, deviceLocale) ? 1 : 0);

    internal static string T(string english, string chinese) => Chinese ? chinese : english;
}
