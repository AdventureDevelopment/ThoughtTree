using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed class TextDecoding : ITextDecoding
{
    private const string ModulePath = "./js/text-decoding.js";

    private const string Decode = "decode";

    private readonly JavaScriptModule module;

    public TextDecoding(IJSRuntime javaScript, ILogger<TextDecoding> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public async Task<NoteText?> DecodeAsync(EncodingName encoding, ReadOnlyMemory<byte> content, DecodingFit fit) =>
        await this.module.ResultOfAsync<string?>(Decode, null, encoding.Text, content.ToArray(), fit is DecodingFit.Exact) is { } text ? new NoteText(text) : null;
}
