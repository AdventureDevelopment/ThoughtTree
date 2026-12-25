using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed class BrowserClipboard : IClipboard
{
    private const string ModulePath = "./js/clipboard.js";

    private const string CopyTextOf = "copyTextOf";

    private const string ShowTheEnd = "showTheEnd";

    private readonly JavaScriptModule module;

    public BrowserClipboard(IJSRuntime javaScript, ILogger<BrowserClipboard> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public async Task<CopyOutcome> CopyTextOfAsync(ElementReference field) =>
        await this.module.ResultOfAsync(CopyTextOf, false, field) ? CopyOutcome.Copied : CopyOutcome.Refused;

    public Task ShowTheEndOfAsync(ElementReference field) => this.module.CallAsync(ShowTheEnd, field);
}
