using ThoughtTree.Client.App;

namespace ThoughtTree.Client.App.Specs.Support;

/// <summary>Hands out ids 1, 2, 3 and so on, so a spec is repeatable (ADR-034).</summary>
public sealed class CountingIds : IIdGenerator
{
    private int issued;

    public Guid NewId() => new($"00000000-0000-0000-0000-{++this.issued:D12}");
}
