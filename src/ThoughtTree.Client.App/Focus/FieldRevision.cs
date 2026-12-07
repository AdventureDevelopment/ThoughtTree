namespace ThoughtTree.Client.App.Focus;

public readonly record struct FieldRevision(int Number)
{
    public static FieldRevision First { get; } = new(0);

    public FieldRevision Next() => new(this.Number + 1);
}
