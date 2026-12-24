using System.Globalization;
using System.Text;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed class FileReading
{
    private readonly ITextDecoding decoding;
    private readonly TimeProvider time;

    public FileReading(ITextDecoding decoding, TimeProvider time)
    {
        this.decoding = decoding;
        this.time = time;
    }

    public async Task<ReadFile?> ReadAsync(ReadOnlyMemory<byte> content, ImportRun request, CultureInfo language)
    {
        if (await this.InSlicesAsync(ReadableDocument.Reading(content), request) is not { } document)
        {
            return null;
        }

        if (!document.NeedsDecoding())
        {
            return new ReadFile(document, FileEncoding.Unicode, new ByteCount(content.Length));
        }

        if (document.NamedEncoding is { } name && await this.decoding.DecodeAsync(new EncodingName(name), content, DecodingFit.Exact) is { } text)
        {
            var read = await this.InSlicesAsync(ReadableDocument.Reading(text.Text), request);
            return read is null ? null : new ReadFile(read, FileEncoding.NamedBy(new EncodingName(name)), new ByteCount(content.Length));
        }

        return await this.ReadAsAsync(TextEncodings.UsualFor(language), await this.ChoicesForAsync(content), content, request, ChoiceList.Folded);
    }

    public async Task<ReadFile?> ReadAsAsync(TextEncoding encoding, IReadOnlyList<EncodingChoice> choices, ReadOnlyMemory<byte> content, ImportRun request, ChoiceList list)
    {
        var read = await this.InSlicesAsync(ReadableDocument.Reading(await this.TextIn(encoding, content)), request);
        return read is null ? null : new ReadFile(read, FileEncoding.GuessedAs(encoding, choices, list), new ByteCount(content.Length));
    }

    private static string AsUtf8ForABrowserWithoutTheEncoding(ReadOnlyMemory<byte> content) => Encoding.UTF8.GetString(content.Span);

    private async Task<IReadOnlyList<EncodingChoice>> ChoicesForAsync(ReadOnlyMemory<byte> content)
    {
        var samples = SampleWords.In(content.Span);
        var choices = new List<EncodingChoice>();
        foreach (var candidate in TextEncodings.All)
        {
            choices.Add(new EncodingChoice(candidate, new NoteText(SampleWords.AsShown(await this.TextIn(candidate, samples)))));
        }

        return choices;
    }

    private async Task<string> TextIn(TextEncoding encoding, ReadOnlyMemory<byte> content) =>
        await this.decoding.DecodeAsync(TextEncodings.NameOf(encoding), content, DecodingFit.Replacing) is { } text ? text.Text : AsUtf8ForABrowserWithoutTheEncoding(content);

    private async Task<ReadDocument?> InSlicesAsync(IEnumerable<ReadDocument?> reading, ImportRun request)
    {
        var slices = new ImportSlices(this.time);
        foreach (var step in reading)
        {
            if (step is not null)
            {
                return step;
            }

            if (slices.IsOver())
            {
                request.GoOn();
                await slices.LetThePageDrawAsync();
            }

            if (request.IsCancelled())
            {
                return null;
            }
        }

        return null;
    }
}
