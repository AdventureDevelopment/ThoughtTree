using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.SpecHost;

public sealed record LoadedState(string? Tree)
{
    private const string Read = "specHost.loadedState";

    public static TreeStart StartOf(IServiceProvider services)
    {
        var loaded = ReadFrom((IJSInProcessRuntime)services.GetRequiredService<IJSRuntime>());
        var tutorial = services.GetRequiredService<IStringLocalizer<TutorialTexts>>();
        var outline = services.GetRequiredService<IStringLocalizer<OutlineTexts>>();
        var tree = loaded.Tree is { } text ? TutorialTree.Parse(text) : TutorialTexts.Tree(tutorial);
        return new TreeStart(tree, OutlineTexts.InboxTitle(outline));
    }

    private static LoadedState ReadFrom(IJSInProcessRuntime browser)
    {
        try
        {
            return browser.Invoke<LoadedState>(Read);
        }
        catch (JSException missing)
        {
            throw SpecPageScript.Missing(missing);
        }
    }
}
