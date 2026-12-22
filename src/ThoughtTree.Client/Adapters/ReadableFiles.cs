using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Export;

namespace ThoughtTree.Client.Adapters;

public sealed class ReadableFiles : IReadableFiles
{
    private const string ModulePath = "./js/readable-files.js";

    private const string Save = "save";

    private readonly JavaScriptModule module;

    public ReadableFiles(IJSRuntime javaScript, ILogger<ReadableFiles> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public async Task<SaveOutcome> SaveAsync(ReadableFile file) =>
        await this.module.TryCallAsync(Save, file.Name.Text, file.Content.ToArray()) ? SaveOutcome.Saved : SaveOutcome.Failed;
}
