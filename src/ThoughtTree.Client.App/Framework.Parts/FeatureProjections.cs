using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Parts;

public sealed class FeatureProjections : IHandOutStoredEvents
{
    private readonly IEnumerable<IFeatureProjection> projections;

    public FeatureProjections(IEnumerable<IFeatureProjection> projections)
    {
        this.projections = projections;
    }

    public void HandOut(StoredEvents events)
    {
        foreach (var projection in this.projections)
        {
            projection.Take(events);
        }
    }
}
