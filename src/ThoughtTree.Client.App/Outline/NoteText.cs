using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public readonly record struct NoteText
{
    private readonly string? text;

    public NoteText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static NoteText Empty { get; } = new("");

    public string Text => this.text ?? "";

    public bool IsEmpty() => this.Text.Length == 0;

    public override string ToString() => this.Text;

    internal static NoteText From(Note note) => new(note.Text);

    internal NoteText FirstLineWithText() => new(NoteLines.Of(this.Text).FirstOrDefault(line => !string.IsNullOrWhiteSpace(line)) ?? "");

    internal NoteText WithEmptyLastLine() => this.IsEmpty() ? this : new(this.Text + NoteLines.Break);

    internal NoteText WithoutTrailingLineBreaks() => new(this.Text.TrimEnd(NoteLines.Break));

    internal Note ToNote() => new(this.Text);
}
