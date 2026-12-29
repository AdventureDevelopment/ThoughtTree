using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Import;

public interface ITextDecoding
{
    public Task<NoteText?> DecodeAsync(EncodingName encoding, ReadOnlyMemory<byte> content, DecodingFit fit);
}
