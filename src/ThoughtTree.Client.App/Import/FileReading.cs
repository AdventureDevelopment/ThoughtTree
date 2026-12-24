using System.Globalization;
using System.Text;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Contracts.Export;

namespace ThoughtTree.Client.App.Import;

internal sealed class FileReading
{
    private const string BetweenSamples = " | ";

    private const string BetweenShownWords = " · ";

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

        return await this.ReadAsAsync(TextEncodings.UsualFor(language), content, request, ChoiceList.Folded);
    }

    public async Task<ReadFile?> ReadAsAsync(TextEncoding encoding, ReadOnlyMemory<byte> content, ImportRun request, ChoiceList list)
    {
        var samples = SampleWords.In(content.Span);
        var choices = new List<EncodingChoice>();
        foreach (var candidate in TextEncodings.All)
        {
            var words = await this.TextIn(candidate, samples);
            choices.Add(new EncodingChoice(candidate, new NoteText(words.Replace(BetweenSamples, BetweenShownWords, StringComparison.Ordinal))));
        }

        var read = await this.InSlicesAsync(ReadableDocument.Reading(await this.TextIn(encoding, content)), request);
        return read is null ? null : new ReadFile(read, FileEncoding.GuessedAs(encoding, choices, list), new ByteCount(content.Length));
    }

    private async Task<string> TextIn(TextEncoding encoding, ReadOnlyMemory<byte> content) =>
        await this.decoding.DecodeAsync(TextEncodings.NameOf(encoding), content, DecodingFit.Replacing) is { } text ? text.Text : Encoding.UTF8.GetString(content.Span);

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
                request.Report(ItemCount.None, ItemCount.None);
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
