namespace ThoughtTree.Client.Trial.App.Core;

public readonly record struct DraftText
{
    private const char LineBreak = '\n';

    private readonly string? text;

    public DraftText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static DraftText Empty { get; } = new("");

    public string Text => this.text ?? "";

    public bool IsBlank() => string.IsNullOrWhiteSpace(this.Text);

    public bool EndsLineAfter(DraftText before)
    {
        var lines = this.Text.Split(LineBreak);
        return lines.Length == 2 && before.Text.EndsWith(lines[1], StringComparison.Ordinal);
    }

    public DraftText WithoutLineBreak() => new(this.Text.Replace($"{LineBreak}", "", StringComparison.Ordinal));

    public DraftText OnOneLine() => new(this.Text.Replace(LineBreak, ' '));

    public bool Equals(DraftText other) => string.Equals(this.Text, other.Text, StringComparison.Ordinal);

    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(this.Text);

    public override string ToString() => $"Draft of {this.Text.Length} characters";
}
