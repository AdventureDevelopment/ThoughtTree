namespace ThoughtTree.Client.App.Export.Formats;

internal static class ReadableDocument
{
    private const char ByteOrderMark = '\uFEFF';

    public static DocumentReading Reading(ReadOnlyMemory<byte> content)
    {
        if (content.Length > DocumentBounds.MostBytes)
        {
            return DocumentReading.Finished(new ReadDocument.BeyondDevice(DocumentBound.Bytes));
        }

        return FileText.Refused(content.Span, out var text) is { } refused ? DocumentReading.Finished(refused) : Reading(text);
    }

    public static DocumentReading Reading(string text)
    {
        var content = text.TrimStart(ByteOrderMark);
        return OpmlReader.Recognises(content) ? OpmlReader.Reading(content) : MarkdownDocument.Reading(content);
    }
}
