using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Parts;

public sealed class FeatureProjections : IHandOutEventLogChanges
{
    private readonly IEnumerable<IFeatureProjection> projections;

    public FeatureProjections(IEnumerable<IFeatureProjection> projections)
    {
        this.projections = projections;
    }

    public void HandOut(EventLogChange change)
    {
        foreach (var projection in this.projections)
        {
            projection.Take(change);
        }
    }
}
