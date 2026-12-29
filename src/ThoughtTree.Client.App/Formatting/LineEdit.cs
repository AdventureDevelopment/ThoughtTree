using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Formatting;

internal sealed record LineEdit(int At, int Removed, string Inserted)
{
    public static LineEdit None(NoteLine line) => new(line.Start, 0, "");

    public int Map(int position) =>
        position < this.At ? position
        : position >= this.At + this.Removed ? position + this.Inserted.Length - this.Removed
        : this.At + this.Inserted.Length;
}
