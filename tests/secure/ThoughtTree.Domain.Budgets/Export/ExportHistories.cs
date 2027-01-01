using ThoughtTree.Domain.Budgets.Graph;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Domain.Budgets.Export;

internal static class ExportHistories
{
    public static IReadOnlyList<DomainEvent> ExportsInsteadOfArchives(int events) =>
        [.. ReferenceHistories.BranchingTree(events).Select((change, index) => index % ReferenceHistories.EventsPerCycle == ReferenceHistories.EventsPerCycle - 1
            ? new ItemExported(change.EventId, change.DeviceId, change.Clock, change.ActionId, ReferenceHistories.ItemNumber(index / ReferenceHistories.EventsPerCycle), ExportFormat.Markdown, Projector.Empty.Seen())
            : change)];
}
