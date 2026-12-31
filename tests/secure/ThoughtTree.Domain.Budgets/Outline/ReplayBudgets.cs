using ThoughtTree.Domain.Budgets.Support;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Domain.Budgets.Outline;

[Trait("Intent", "Secure")]
public sealed class ReplayBudgets
{
    [Fact]
    public void PF6_a_full_replay_grows_about_linearly() =>
        LinearGrowth.Assert(size =>
        {
            var history = ReferenceHistories.BranchingTree(size);
            return () => Projection.Replay(history);
        });

    [Fact]
    public void PF6_items_added_one_after_another_under_one_parent_grow_about_linearly() =>
        LinearGrowth.Assert(size =>
        {
            var history = ReferenceHistories.WideParent(size);
            return () => Projection.Replay(history);
        });

    [Fact]
    public void PF6_a_projector_taking_events_one_at_a_time_grows_about_linearly() =>
        LinearGrowth.Assert(size =>
        {
            var history = ReferenceHistories.BranchingTree(size);
            return () => Projector.Empty.TakingOneAtATime(history);
        });

    [Fact]
    public void PF6_a_sync_batch_of_late_events_grows_about_linearly() =>
        LinearGrowth.Assert(size =>
        {
            var (applied, late) = ReferenceHistories.SyncAfterOfflineWork(size);
            var before = Projector.Empty.AddRange(applied);
            return () => before.AddRange(late);
        });

    [Fact]
    public void PF6_past_exports_taking_events_one_at_a_time_grow_about_linearly() =>
        LinearGrowth.Assert(size =>
        {
            var history = ReferenceHistories.ExportsInsteadOfArchives(size);
            return () => TakingOneAtATime(history);
        });

    [Fact]
    public void PF6_past_exports_starting_over_grow_about_linearly() =>
        LinearGrowth.Assert(size =>
        {
            var log = Projector.Empty.AddRange(ReferenceHistories.ExportsInsteadOfArchives(size));
            return () => PastExports.Empty.After(log.ChangeSince(Projector.Empty));
        });

    [Fact]
    public void PF6_fails_on_a_quadratic_workload() =>
        Should.Throw<ShouldAssertException>(() => LinearGrowth.Assert(QuadraticWorkload));

    private static PastExports TakingOneAtATime(IReadOnlyList<TreeEvent> history)
    {
        var log = Projector.Empty;
        var past = PastExports.Empty;
        foreach (var treeEvent in history)
        {
            var before = log;
            log = before.Add(treeEvent);
            past = past.After(log.ChangeSince(before));
        }

        return past;
    }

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
}
