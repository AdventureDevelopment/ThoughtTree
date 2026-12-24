namespace ThoughtTree.Client.Import;

public sealed record SheetNotice(string Title, string Text, IReadOnlyList<string> Lines)
{
    public override string ToString() => $"Notice with {this.Lines.Count} lines";
}
