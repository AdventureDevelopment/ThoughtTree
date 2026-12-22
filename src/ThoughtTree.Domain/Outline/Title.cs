namespace ThoughtTree.Domain.Outline;

public readonly record struct Title
{
    private readonly string? value;

    public Title(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        this.value = NormalisedText.ForTitle(value);
    }

    public static Title Empty { get; } = new("");

    public static TextLength Longest { get; } = new(1_000);

    public string Text => this.value ?? "";

    public TextLength Length() => TextLength.Of(this.Text);

    public bool Equals(Title other) => string.Equals(this.Text, other.Text, StringComparison.Ordinal);

    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(this.Text);

    public override string ToString() => this.Text;
}
