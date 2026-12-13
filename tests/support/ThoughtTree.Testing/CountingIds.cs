using ThoughtTree.Client.App;

namespace ThoughtTree.Testing;

public sealed class CountingIds : IIdGenerator
{
    private int issued;

    public Guid NewId() => new($"00000000-0000-0000-0000-{++this.issued:D12}");
}
