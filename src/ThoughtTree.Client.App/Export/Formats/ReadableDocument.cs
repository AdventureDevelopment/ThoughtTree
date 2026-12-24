namespace ThoughtTree.Client.App.Export.Formats;

internal static class ReadableDocument
{
    internal const int PartsPerStep = 50;

    public static IEnumerable<ReadDocument?> Reading(ReadOnlyMemory<byte> content)
    {
        if (content.Length > DocumentBounds.MostBytes)
        {
            return [new ReadDocument.BeyondDevice(DocumentBound.Bytes)];
        }

        return FileText.Refused(content.Span, out var text) is { } refused ? [refused] : Reading(text);
    }

    public static IEnumerable<ReadDocument?> Reading(string text) => OpmlReader.Recognises(text) ? OpmlDocument.Reading(text) : MarkdownDocument.Reading(text);

    internal static ReadDocument Result(IEnumerable<ReadDocument?> reading) => reading.OfType<ReadDocument>().Single();
}
