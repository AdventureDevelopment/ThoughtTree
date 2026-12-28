namespace ThoughtTree.Client.App.Formats;

internal sealed record ReadableItem(int Depth, string Title, string Note)
{
    public override string ToString() => $"Item at depth {this.Depth}";
}
