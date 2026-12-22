using System.Collections.Immutable;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Budgets.Support;

internal static class LinearGrowth
{
    private const double MostGrowthAgainstReference = 2;

    private const int WarmUpRuns = 2;

    private const int Runs = 5;

    private const int SmallestSize = 1_000;

    public static void Assert(Func<int, Func<object>> workloadOfSize)
    {
        var footprint = Footprint.Of(workloadOfSize(SmallestSize), SmallestSize);

        var small = Measure(SmallestSize, workloadOfSize, footprint);
        var medium = Measure(SmallestSize * 10, workloadOfSize, footprint);
        AssertGrowth(small, medium, "1,000 to 10,000 events");

        var large = Measure(SmallestSize * 100, workloadOfSize, footprint);
        AssertGrowth(medium, large, "10,000 to 100,000 events");
    }

    private static void AssertGrowth(Timing smaller, Timing larger, string sizes)
    {
        var growth = larger.Workload / smaller.Workload;
        var referenceGrowth = larger.Reference / smaller.Reference;
        (growth / referenceGrowth).ShouldBeLessThan(
            MostGrowthAgainstReference,
            $"{sizes}: {smaller.Workload:F1} ms to {larger.Workload:F1} ms ({growth:F1} times); reference {smaller.Reference:F1} ms to {larger.Reference:F1} ms ({referenceGrowth:F1} times)");
    }

    private static Timing Measure(int size, Func<int, Func<object>> workloadOfSize, Footprint footprint)
    {
        var workload = workloadOfSize(size);
        var reference = LinearReference(size, footprint);
        for (var run = 0; run < WarmUpRuns; run++)
        {
            workload();
            reference();
        }

        var fastest = new Timing(double.MaxValue, double.MaxValue);
        for (var run = 0; run < Runs; run++)
        {
            fastest = new Timing(Math.Min(fastest.Workload, Time(workload)), Math.Min(fastest.Reference, Time(reference)));
        }

        return fastest;
    }

    private static Func<object> LinearReference(int size, Footprint footprint)
    {
        var ids = Enumerable.Range(0, size).Select(index => new ItemId($"c0000000-0000-0000-0000-{index:D12}")).ToList();
        var cellsPerEntry = footprint.AllocatedBytesPerEvent / Cell.Bytes;
        var keptCellsPerEntry = Math.Min(cellsPerEntry, footprint.RetainedBytesPerEvent / Cell.Bytes);
        return () =>
        {
            var builder = ImmutableDictionary.CreateBuilder<ItemId, int>();
            Cell? kept = null;
            foreach (var id in ids)
            {
                builder[id] = 0;
                for (var cell = 0L; cell < cellsPerEntry; cell++)
                {
                    var fresh = new Cell(kept);
                    if (cell < keptCellsPerEntry)
                    {
                        kept = fresh;
                    }
                }
            }

            return (builder.ToImmutable(), kept);
        };
    }

    private static double Time(Func<object> workload)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        var start = TimeProvider.System.GetTimestamp();
        GC.KeepAlive(workload());
        return TimeProvider.System.GetElapsedTime(start).TotalMilliseconds;
    }

    private sealed record Timing(double Workload, double Reference);

    private sealed record Footprint(long AllocatedBytesPerEvent, long RetainedBytesPerEvent)
    {
        public static Footprint Of(Func<object> workload, int size)
        {
            workload();
            var heldBefore = GC.GetTotalMemory(forceFullCollection: true);
            var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
            var result = workload();
            var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
            var held = GC.GetTotalMemory(forceFullCollection: true) - heldBefore;
            GC.KeepAlive(result);
            return new Footprint(allocated / size, Math.Max(0, held) / size);
        }
    }

    private sealed class Cell(Cell? next)
    {
        public const long Bytes = 24;

        public Cell? Next { get; } = next;
    }
}
