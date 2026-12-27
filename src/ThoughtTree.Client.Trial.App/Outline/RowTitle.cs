namespace ThoughtTree.Client.Trial.App.Outline;

public readonly record struct RowTitle(string Text)
{
    public bool IsMissing() => this.Text.Length == 0;

    public override string ToString() => $"Title of {this.Text.Length} characters";
}
