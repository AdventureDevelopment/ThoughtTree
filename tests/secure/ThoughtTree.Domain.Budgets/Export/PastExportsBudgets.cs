using ThoughtTree.Domain.Budgets.Support;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Graph;
using ThoughtTree.Testing.Export;

namespace ThoughtTree.Domain.Budgets.Export;

[Trait("Intent", "Secure")]
public sealed class PastExportsBudgets
{
    [Fact]
    public void PF6_past_exports_taking_events_one_at_a_time_grow_about_linearly() =>
        LinearGrowth.Assert(size =>
        {
            var history = ExportHistories.ExportsInsteadOfArchives(size);
            return () => TakingOneAtATime(history);
        });

    [Fact]
    public void PF6_past_exports_starting_over_grow_about_linearly() =>
        LinearGrowth.Assert(size =>
        {
            var log = Projector.Empty.AddRange(ExportHistories.ExportsInsteadOfArchives(size));
            return () => FollowedExports.StartingOver(log);
        });

    private static PastExports TakingOneAtATime(IReadOnlyList<DomainEvent> history)
    {
        var exports = new FollowedExports();
        foreach (var domainEvent in history)
        {
            exports.Receive(domainEvent);
        }

        return exports.Past;
    }
}
