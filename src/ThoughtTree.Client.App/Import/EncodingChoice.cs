using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record EncodingChoice(TextEncoding Encoding, NoteText Words)
{
    public override string ToString() => $"{this.Encoding}";
}
