namespace ThoughtTree.Contracts.Export;

public sealed record LeftOutDetail(string Kind, int Items)
{
    public override string ToString() => $"Detail of {this.Items} items";
}
