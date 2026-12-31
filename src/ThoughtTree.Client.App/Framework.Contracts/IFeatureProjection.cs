using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Contracts;

public interface IFeatureProjection
{
    public void Take(EventLogChange change);
}
