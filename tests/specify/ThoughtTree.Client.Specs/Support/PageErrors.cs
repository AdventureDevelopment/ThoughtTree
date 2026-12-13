using System.Net;
using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

internal sealed class PageErrors
{
    private const string ToolsOfDebugBuilds = "/_framework/dotnet-browser-tools/";

    private readonly IPage page;
    private readonly List<string> errors = [];

    public PageErrors(IPage page)
    {
        this.page = page;
        page.Console += this.RecordConsoleError;
        page.PageError += this.RecordPageError;
        page.Response += this.RecordFailure;
    }

    public PageCondition Condition => this.errors.Count == 0 ? PageCondition.Usable : PageCondition.Broken;

    public void StopRecording()
    {
        this.page.Console -= this.RecordConsoleError;
        this.page.PageError -= this.RecordPageError;
        this.page.Response -= this.RecordFailure;
    }

    public void ShouldBeNone() => this.errors.ShouldBeEmpty();

    private static bool IsFromToolsOfDebugBuilds(string url) => url.Contains(ToolsOfDebugBuilds, StringComparison.Ordinal);

    private void RecordPageError(object? sender, string error) => this.errors.Add(error);

    private void RecordFailure(object? sender, IResponse response)
    {
        if (!response.Ok && response.Status != (int)HttpStatusCode.NotModified && !IsFromToolsOfDebugBuilds(response.Url))
        {
            this.errors.Add($"{response.Status} {response.Url}");
        }
    }

    private void RecordConsoleError(object? sender, IConsoleMessage message)
    {
        if (message.Type == "error" && !IsFromToolsOfDebugBuilds(message.Location))
        {
            this.errors.Add(message.Text);
        }
    }
}
