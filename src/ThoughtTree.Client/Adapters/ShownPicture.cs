using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.Adapters;

public sealed class ShownPicture : IShownPicture
{
    private const string ModulePath = "./js/shown-picture.js";

    private const string Next = "next";

    private readonly JavaScriptModule module;

    public ShownPicture(IJSRuntime javaScript, ILogger<ShownPicture> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public Task NextAsync() => this.module.CallAsync(Next);
}
