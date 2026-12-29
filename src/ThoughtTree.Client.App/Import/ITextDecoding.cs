using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public interface ITextDecoding
{
    public Task<NoteText?> DecodeAsync(EncodingName encoding, ReadOnlyMemory<byte> content, DecodingFit fit);
}
