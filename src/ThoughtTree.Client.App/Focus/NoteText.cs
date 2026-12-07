using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Focus;

public readonly record struct NoteText
{
    private const char LineBreak = '\n';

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

    internal NoteText WithLineWhereTheHeadingWas() => this.IsEmpty() ? this : new(this.Text + LineBreak);

    internal NoteText WithoutTrailingLineBreaks() => new(this.Text.TrimEnd(LineBreak));

    internal Note ToNote() => new(this.Text);
}
