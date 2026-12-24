namespace ThoughtTree.Client.App.Export.Formats;

internal sealed record LeftOutDetail(string Kind, int Items)
{
    public override string ToString() => $"Detail of {this.Items} items";
}
