using System.Text.RegularExpressions;

namespace ThoughtTree.Domain.Budgets.Support;

internal static class LineLengthGrowth
{
    public const string OneLongLine = "one line as long as all of them";

    private const int LongestLine = 1_000_000;

    private const int ShortestLine = 1_000;

    private const int TimesLonger = 10;

    private const int WarmUpRounds = 2;

    private const int Rounds = 10;

    private const double LeastCpuMillisecondsPerTiming = 20;

    public static void Assert(Regex pattern, string start, string repeated)
    {
        for (var length = ShortestLine; length < LongestLine; length *= TimesLonger)
        {
            AssertSameCostInOneLine(pattern, length, characters => start + string.Concat(Enumerable.Repeat(repeated, characters / repeated.Length)) + "x");
        }
    }

    private static void AssertSameCostInOneLine(Regex pattern, int length, Func<int, string> lineOf)
    {
        var shortLines = Enumerable.Range(0, TimesLonger).Select(_ => lineOf(length)).ToList();
        var longLine = new List<string> { lineOf(length * TimesLonger) };
        var repetitions = RepetitionsFor(pattern, shortLines);
        var fastestShort = double.MaxValue;
        var fastestLong = double.MaxValue;
        for (var round = 0; round < WarmUpRounds + Rounds; round++)
        {
            var (inShortLines, inOneLine) = (CpuTime(pattern, shortLines, repetitions), CpuTime(pattern, longLine, repetitions));
            if (round >= WarmUpRounds)
            {
                fastestShort = Math.Min(fastestShort, inShortLines);
                fastestLong = Math.Min(fastestLong, inOneLine);
            }
        }

        (fastestLong / fastestShort).ShouldBeLessThan(
            LinearGrowth.MostGrowthAgainstReference,
            $"{TimesLonger} lines of {length:N0} characters: {fastestShort:F1} ms of CPU time; {OneLongLine}: {fastestLong:F1} ms ({repetitions} times each)");
    }

    private static int RepetitionsFor(Regex pattern, IReadOnlyList<string> lines)
    {
        var repetitions = 1;
        while (CpuTime(pattern, lines, repetitions) < LeastCpuMillisecondsPerTiming)
        {
            repetitions *= 2;
        }

        return repetitions;
    }

    private static double CpuTime(Regex pattern, IReadOnlyList<string> lines, int repetitions)
    {
        var before = Environment.CpuUsage.UserTime;
        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            foreach (var line in lines)
            {
                GC.KeepAlive(pattern.IsMatch(line));
            }
        }

        return (Environment.CpuUsage.UserTime - before).TotalMilliseconds;
    }
}
