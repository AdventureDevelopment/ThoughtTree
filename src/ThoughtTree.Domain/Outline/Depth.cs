namespace ThoughtTree.Domain.Outline;

public readonly record struct Depth(int Levels)
{
    public static Depth TopLevel { get; } = new(0);

    public Depth Below() => new(this.Levels + 1);
}
