using System.Text;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class FakeTextDecoding : ITextDecoding
{
    public Task<NoteText?> DecodeAsync(EncodingName encoding, ReadOnlyMemory<byte> content, DecodingFit fit) => Task.FromResult(Decoded(encoding, content, fit));

    private static NoteText? Decoded(EncodingName encoding, ReadOnlyMemory<byte> content, DecodingFit fit)
    {
        DecoderFallback fallback = fit is DecodingFit.Exact ? DecoderFallback.ExceptionFallback : new DecoderReplacementFallback("\uFFFD");
        try
        {
            var known = CodePagesEncodingProvider.Instance.GetEncoding(encoding.Text, EncoderFallback.ReplacementFallback, fallback);
            return known is null ? null : new NoteText(known.GetString(content.Span));
        }
        catch (DecoderFallbackException)
        {
            return null;
        }
    }
}
