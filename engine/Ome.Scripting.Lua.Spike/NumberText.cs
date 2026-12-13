using System.Globalization;
using Lua;
using Lua.Runtime;
using Lua.Standard;

namespace Ome.Scripting.Lua.Spike;

/// <summary>Plan §5.5's measurement: the values a mod meets, each with the text the library's <c>tostring</c> gives
/// it, one line a value (class, the number in .NET's round-trip form, the text). <c>tools/lua_number_text.py</c>
/// compares each text with C's <c>"%.14g"</c>, the format Lua 5.2 uses. CONFORMANCE_NUMBERS=lua selects the library's
/// Lua number format, as in the conformance run.</summary>
internal static class NumberText
{
    public static int Run(string output)
    {
        var random = new Random(20261213);
        var classes = new List<(string Name, List<double> Values)>();
        List<double> Class(string name)
        {
            var values = new List<double>();
            classes.Add((name, values));
            return values;
        }
        long Digits(int count) => random.NextInt64((long)Math.Pow(10, count - 1), (long)Math.Pow(10, count));

        List<double> cells = Class("32-bit cell values");
        cells.AddRange([0, 1, -1, int.MaxValue, int.MinValue, uint.MaxValue, 65535, 65536]);
        for (int i = 0; i < 20000; i++) cells.Add(random.Next(int.MinValue, int.MaxValue));

        List<double> whole = Class("whole numbers of up to 14 digits");
        for (int digits = 1; digits <= 14; digits++)
        {
            whole.AddRange([Math.Pow(10, digits) - 1, -(Math.Pow(10, digits) - 1), Math.Pow(10, digits - 1)]);
            for (int i = 0; i < 1500; i++) whole.Add(random.Next(2) == 0 ? Digits(digits) : -Digits(digits));
        }

        List<double> arithmetic = Class("whole results of float arithmetic (10 / 2, 2^n, math.floor(x * 1.1))");
        arithmetic.Add(10.0 / 2);
        for (int n = 0; n <= 46; n++) arithmetic.Add(Math.Pow(2, n));
        for (int x = 1; x <= 1000; x++) arithmetic.Add(Math.Floor(x * 1.1));

        List<double> written = Class("decimals as a mod writes them (d / 10^k, up to four places)");
        for (int k = 1; k <= 4; k++)
            for (int d = 1; d <= 9999; d += k == 4 ? 1 : 7)
                written.Add(double.Parse($"{d / Math.Pow(10, k):F4}", CultureInfo.InvariantCulture));

        foreach (double factor in new[] { 1.5, 0.5, 1.25, 1.1, 0.9, 0.3, 0.01 })
        {
            List<double> products = Class($"x * {factor.ToString(CultureInfo.InvariantCulture)} for x in 1..1000");
            for (int x = 1; x <= 1000; x++) products.Add(x * factor);
        }

        List<double> quotients = Class("a / b for a, b in 1..100");
        List<double> percents = Class("x * 100 / y for x, y in 1..100");
        for (int a = 1; a <= 100; a++)
            for (int b = 1; b <= 100; b++)
            {
                quotients.Add((double)a / b);
                percents.Add(a * 100.0 / b);
            }

        List<double> large = Class("whole numbers of 15 to 17 digits");
        for (int i = 0; i < 6000; i++) large.Add(Digits(15 + i % 3));
        List<double> ties = Class("ties at the 14th digit (15 digits ending in 5; 14 digits and a half)");
        for (int i = 0; i < 3000; i++) ties.Add(Digits(14) * 10 + 5);
        for (int i = 0; i < 3000; i++) ties.Add(Digits(14) + 0.5);
        List<double> small = Class("magnitudes below 10^-4");
        List<double> huge = Class("magnitudes above 10^15");
        for (int i = 0; i < 5000; i++)
        {
            small.Add((random.NextDouble() + 0.1) * Math.Pow(10, -5 - random.Next(300)));
            huge.Add((random.NextDouble() + 0.1) * Math.Pow(10, 17 + random.Next(290)));
        }
        List<double> any = Class("any double (random bits)");
        while (any.Count < 20000)
            if (BitConverter.Int64BitsToDouble(random.NextInt64(long.MinValue, long.MaxValue)) is var value && double.IsFinite(value))
                any.Add(value);
        Class("inf, -inf, nan").AddRange([double.PositiveInfinity, double.NegativeInfinity, double.NaN]);

        using LuaState state = Conformance.CreateLuaState(bytes: false);
        state.OpenStandardLibraries();
        LuaClosure closure = state.Load(
            "local out = {} for i = 1, #v do out[i] = tostring(v[i]) end return table.concat(out, '\\n')", "number-text");
        using var writer = new StreamWriter(output, false, new System.Text.UTF8Encoding(false)) { NewLine = "\n" };
        foreach (var (name, values) in classes)
        {
            var table = new LuaTable();
            for (int i = 0; i < values.Count; i++) table[i + 1] = values[i];
            state.Environment["v"] = table;
            string[] texts = state.ExecuteAsync(closure, CancellationToken.None).AsTask().GetAwaiter().GetResult()[0]
                .Read<string>().Split('\n');
            for (int i = 0; i < values.Count; i++)
                writer.WriteLine($"{name}\t{values[i].ToString("R", CultureInfo.InvariantCulture)}\t{texts[i]}");
        }
        Console.WriteLine($"number text: {classes.Sum(c => c.Values.Count)} values in {classes.Count} classes -> {output}");
        return 0;
    }
}
