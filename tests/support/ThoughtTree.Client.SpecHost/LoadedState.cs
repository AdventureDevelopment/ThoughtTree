using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.SpecHost;

public sealed record LoadedState(string? Tree, bool IsAPreview = false)
{
    private static readonly LogWord Example = LogWord.Of(nameof(Example));

    private const string Read = "specHost.loadedState";

    public static LoadedState ReadFrom(IJSInProcessRuntime browser)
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

    public AppBuild Build => new(this.IsAPreview ? AppPlace.Preview : AppPlace.Unknown, Example, Example);

    public TreeStart StartIn(IServiceProvider services)
    {
        var tutorial = services.GetRequiredService<IStringLocalizer<TutorialTexts>>();
        var outline = services.GetRequiredService<IStringLocalizer<OutlineTexts>>();
        var tree = this.Tree is { } text ? IndentedTree.Parse(text) : TutorialTexts.Tree(tutorial);
        return new TreeStart(tree, OutlineTexts.InboxTitle(outline));
    }
}
