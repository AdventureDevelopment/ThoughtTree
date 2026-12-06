namespace ThoughtTree.Client.App.Outline;

public readonly record struct NodeKey(string Value)
{
    public override string ToString() => this.Value;
}
