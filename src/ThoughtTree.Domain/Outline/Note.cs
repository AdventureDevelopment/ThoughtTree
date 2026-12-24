namespace ThoughtTree.Domain.Outline;

public readonly record struct Note
{
    private readonly string? value;

    public Note(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        this.value = NormalisedText.ForNote(value);
    }

    public static Note Empty { get; } = new("");

    public static TextLength Longest { get; } = new(50_000);

    public string Text => this.value ?? "";

    public TextLength Length() => TextLength.Of(this.Text);

    public bool Equals(Note other) => string.Equals(this.Text, other.Text, StringComparison.Ordinal);

    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(this.Text);

    public override string ToString() => this.Text;
}
