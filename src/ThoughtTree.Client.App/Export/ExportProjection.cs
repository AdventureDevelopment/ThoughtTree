using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed class ExportProjection : IFeatureProjection
{
    internal PastExports Past { get; private set; } = PastExports.Empty;

    public void Take(StoredEvents events) => this.Past = this.Past.After(events);
}
