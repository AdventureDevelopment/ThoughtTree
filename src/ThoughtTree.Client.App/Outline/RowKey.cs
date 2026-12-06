namespace ThoughtTree.Client.App.Outline;

public readonly record struct RowKey(string Value)
{
    public override string ToString() => this.Value;
}
