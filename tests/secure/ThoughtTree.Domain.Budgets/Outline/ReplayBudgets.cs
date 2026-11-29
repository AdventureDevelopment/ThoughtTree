using System.Collections.Immutable;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Domain.Budgets.Outline;

/// <summary>
/// PF6: ten times more events grow the time at most twice as much as ten times more entries grow it for a linear reference:
/// an immutable dictionary filled through its builder, the way a projection run fills the tree, that also allocates per
/// entry as much memory as the workload allocates per event at 1,000 events and keeps as much of it alive. Both cross the
/// point where garbage collection starts together, and the reference runs alternately with each workload, so the
/// machine's speed, its caches and the collector cancel out (architecture.md section 8).
/// </summary>
[Trait("Intent", "Secure")]
public sealed class ReplayBudgets
{
    private const double MostGrowthAgainstReference = 2;

    private const int WarmUpRuns = 2;

    private const int Runs = 5;

    private const int SmallestSize = 1_000;

    [Fact]
    public void PF6_a_full_replay_grows_about_linearly() =>
        AssertLinear(size =>
        {
            var history = ReferenceHistories.BranchingTree(size);
            return () => Projection.Replay(history);
        });

    [Fact]
    public void PF6_items_added_one_after_another_under_one_parent_grow_about_linearly() =>
        AssertLinear(size =>
        {
            var history = ReferenceHistories.WideParent(size);
            return () => Projection.Replay(history);
        });

    [Fact]
    public void PF6_a_projector_taking_events_one_at_a_time_grows_about_linearly() =>
        AssertLinear(size =>
        {
            var history = ReferenceHistories.BranchingTree(size);
            return () => Projector.Empty.TakingOneAtATime(history);
        });

    [Fact]
    public void PF6_a_sync_batch_of_late_events_grows_about_linearly() =>
        AssertLinear(size =>
        {
            var (applied, late) = ReferenceHistories.SyncAfterOfflineWork(size);
            var before = Projector.Empty.AddRange(applied);
            return () => before.AddRange(late);
        });

    [Fact]
    public void PF6_fails_on_a_quadratic_workload() =>
        Should.Throw<ShouldAssertException>(() => AssertLinear(QuadraticWorkload));

    private static Func<object> QuadraticWorkload(int size) => () =>
    {
        var sum = 0L;
        for (var outer = 0; outer < size; outer++)
        {
            for (var inner = 0; inner < outer; inner++)
            {
                sum += inner;
            }
        }

        return sum;
    };

    private static void AssertLinear(Func<int, Func<object>> workloadOfSize)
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

    /// <summary>What one run of a workload allocates and keeps alive per event, measured once at the smallest size.</summary>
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

    /// <summary>The reference's unit of allocation: a small object linked to the one before, like a node of a persistent collection.</summary>
    private sealed class Cell(Cell? next)
    {
        public const long Bytes = 24;

        public Cell? Next { get; } = next;
    }
}
