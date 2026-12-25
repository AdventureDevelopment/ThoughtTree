using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.Adapters;

public sealed class ChosenFiles : IChosenFiles
{
    private const string ModulePath = "./js/chosen-files.js";

    private const string Choose = "choose";

    private readonly JavaScriptModule module;

    public ChosenFiles(IJSRuntime javaScript, ILogger<ChosenFiles> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public async Task<ChosenFile> ChooseAsync(Action<ByteCount> chosen)
    {
        using var report = DotNetObjectReference.Create(new FileChoiceReport(chosen));
        var file = await this.module.ResultOfAsync(Choose, ChosenFileReport.Closed, DocumentBounds.MostBytes, report);
        return file.ToFile();
    }
}
