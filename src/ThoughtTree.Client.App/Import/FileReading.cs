using System.Globalization;
using System.Text;
using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.Markdown;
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
        if (await this.InSlicesAsync(ReadableDocument.Reading(content), request) is not { } reading)
        {
            return null;
        }

        if (reading.Result.Accept(new DecodingNeed()) is not { } bytes)
        {
            return new ReadFile(reading.Result, reading.Format, FileEncoding.Unicode, new ByteCount(content.Length));
        }

        if (bytes.Named is { } name && await this.decoding.DecodeAsync(name, content, DecodingFit.Exact) is { } text)
        {
            var read = await this.InSlicesAsync(ReadableDocument.Reading(text.Text), request);
            return read is null ? null : new ReadFile(read.Result, read.Format, FileEncoding.NamedBy(name), new ByteCount(content.Length));
        }

        return await this.ReadAsAsync(TextEncodings.UsualFor(language), await this.ChoicesForAsync(content), content, request, ChoiceList.Folded);
    }

    public async Task<ReadFile?> ReadAsAsync(TextEncoding encoding, IReadOnlyList<EncodingChoice> choices, ReadOnlyMemory<byte> content, ImportRun request, ChoiceList list)
    {
        var read = await this.InSlicesAsync(ReadableDocument.Reading(await this.TextIn(encoding, content)), request);
        return read is null ? null : new ReadFile(read.Result, read.Format, FileEncoding.GuessedAs(encoding, choices, list), new ByteCount(content.Length));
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

    private async Task<DocumentReading?> InSlicesAsync(DocumentReading reading, ImportRun request)
    {
        var slices = new ImportSlices(this.time);
        while (reading.GoOn())
        {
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

        return reading;
    }
}
