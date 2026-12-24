namespace ThoughtTree.Contracts.Formatting;

public sealed record HeadingSection(int Level, string Title, string Text)
{
    public override string ToString() => $"Section of level {this.Level}";
}
