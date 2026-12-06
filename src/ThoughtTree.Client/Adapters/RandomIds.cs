using ThoughtTree.Client.App;

namespace ThoughtTree.Client.Adapters;

/// <summary>New random ids from the platform, the provider implementation of the id generator (ADR-034).</summary>
public sealed class RandomIds : IIdGenerator
{
#pragma warning disable RS0030
    public Guid NewId() => Guid.NewGuid();
#pragma warning restore RS0030
}
