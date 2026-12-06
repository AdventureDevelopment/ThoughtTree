using ThoughtTree.Client.App;

namespace ThoughtTree.Client.Adapters;

public sealed class RandomIds : IIdGenerator
{
#pragma warning disable RS0030
    public Guid NewId() => Guid.NewGuid();
#pragma warning restore RS0030
}
