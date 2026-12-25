using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.Adapters;

public sealed class PageReports : IPageReports
{
    private const string ModulePath = "./js/page-reports.js";

    private const string Watch = "watch";

    private const string Unwatch = "unwatch";

    private const string NextPicture = "nextPicture";

    private const string OpeningParts = "opening";

    private const string TreeShown = "treeShown";

    private const string Facts = "facts";

    private const string MemoryInUse = "memory";

    private readonly JavaScriptModule module;
    private DotNetObjectReference<PageReportReceiver>? receiver;

    public PageReports(IJSRuntime javaScript, ILogger<PageReports> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public async Task<PageFacts> FactsAsync() =>
        await this.module.ResultOfAsync<BrowserFacts?>(Facts, null) is { } facts ? facts.ToPageFacts() : PageFacts.NotKnown;

    public PageOpening? Opening() => this.module.ResultNow<BrowserOpening>(OpeningParts)?.ToPageOpening();

    public async Task<FirstPicture?> TreeShownAsync() => (await this.module.ResultOfAsync<BrowserPicture?>(TreeShown, null))?.ToFirstPicture();

    public async Task WatchAsync(PageLog reports)
    {
        this.receiver?.Dispose();
        this.receiver = DotNetObjectReference.Create(new PageReportReceiver(reports));
        await this.module.CallAsync(Watch, this.receiver);
    }

    public async Task UnwatchAsync()
    {
        var watching = this.receiver;
        this.receiver = null;
        await this.module.CallAsync(Unwatch);
        watching?.Dispose();
    }

    public async Task<TimeSpan?> NextPictureAsync() =>
        await this.module.ResultOfAsync<double?>(NextPicture, null) is { } painting ? TimeSpan.FromMilliseconds(painting) : null;

    public ByteCount? Memory() => this.module.ResultNow<long?>(MemoryInUse) is { } bytes ? new ByteCount(bytes) : null;
}
