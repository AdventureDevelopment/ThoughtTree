namespace ThoughtTree.Client.Trial.App.Outline;

public readonly record struct RowLevel(int Number)
{
    public static RowLevel Top { get; } = new(1);

    public RowLevel Below() => new(this.Number + 1);

    public bool IsOdd() => int.IsOddInteger(this.Number);
}
