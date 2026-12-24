namespace ThoughtTree.Client.App.Formatting;

internal sealed record HeadingSection(int Level, string Title, string Text)
{
    public override string ToString() => $"Section of level {this.Level}";
}
