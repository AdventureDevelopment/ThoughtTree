using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

public sealed class AppLogControls
{
    private static readonly LogLine Loaded = LogLine.Named(LogWord.Of("app.loaded"));

    private static readonly LogLine Device = LogLine.Named(LogWord.Of("app.device"));

    private static readonly LogLine Build = LogLine.Named(LogWord.Of("app.build"));

    private static readonly LogWord Preview = LogWord.Of(nameof(Preview));

    private static readonly LogWord Test = LogWord.Of(nameof(Test));

    private readonly AppLog log;
    private readonly PageLog reports;
    private readonly IPageReports page;
    private readonly AppBuild build;
    private readonly OutlineScreen screen;

    public AppLogControls(AppLog log, PageLog reports, IPageReports page, AppBuild build, OutlineScreen screen)
    {
        this.log = log;
        this.reports = reports;
        this.page = page;
        this.build = build;
        this.screen = screen;
    }

    public async Task StartAsync()
    {
        var facts = await this.page.FactsAsync();
        await this.log.StartAsync(this.build.Place, previous => this.About(facts).Prepend(Loaded.With(LogKeys.Previous, previous)));
        await this.WatchIfOnAsync();
    }

    public async Task StopAsync()
    {
        this.reports.StopWatching();
        await this.page.UnwatchAsync();
    }

    public async Task SwitchAsync()
    {
        this.screen.Log.Did();
        switch (this.log.Keeping)
        {
            case LogKeeping.Off:
                this.log.SwitchOn(this.About(await this.page.FactsAsync()));
                await this.WatchIfOnAsync();
                break;
            case LogKeeping.On:
                this.log.SwitchOff();
                await this.StopAsync();
                break;
            case LogKeeping.Starting:
            case LogKeeping.Always:
                break;
        }

        this.Show(LogNotice.None);
    }

    public void Clear()
    {
        this.screen.Log.Did();
        this.log.Clear();
        this.Show(LogNotice.Cleared);
    }

    public void Undo()
    {
        this.screen.Log.Did();
        this.log.UndoClearing();
        this.Show(LogNotice.None);
    }

    public void Copy() => this.screen.Log.Did();

    public void TellTheOutcome(CopyOutcome outcome)
    {
        switch (outcome)
        {
            case CopyOutcome.Copied:
                this.screen.TellThatTheLogWasCopied();
                break;
            case CopyOutcome.Refused when this.screen.AppLogSheet is { } open:
                this.screen.Show(open with { Notice = LogNotice.CopyRefused });
                break;
            case CopyOutcome.Refused:
                break;
        }
    }

    private static LogWord WordOf(AppPlace place) => place switch
    {
        AppPlace.Unknown => LogWord.Unknown,
        AppPlace.Preview => Preview,
        AppPlace.TestSite => Test,
    };

    private async Task WatchIfOnAsync()
    {
        if (this.log.IsOn())
        {
            await this.page.WatchAsync(this.reports);
            this.reports.StartWatching();
        }
    }

    private void Show(LogNotice notice) => this.screen.Show(AppLogSheet.Of(this.log, notice));

    private IEnumerable<LogLine> About(PageFacts facts) =>
    [
        Device.With(LogKeys.Platform, facts.Platform).With(LogKeys.Screen, facts.Screen).With(LogKeys.Browser, facts.Browser),
        Build.With(LogKeys.Environment, WordOf(this.build.Place)).With(LogKeys.Build, this.build.Commit).With(LogKeys.Runs, this.build.Runs),
        ScreenLines.Of(this.screen.Shape()),
    ];
}
