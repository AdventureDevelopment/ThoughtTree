using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

public sealed class AppLogControls
{
    private static readonly LogLine Opened = LogLine.Named(LogWord.Of("app.opened"));

    private static readonly LogLine Device = LogLine.Named(LogWord.Of("app.device"));

    private static readonly LogLine Build = LogLine.Named(LogWord.Of("app.build"));

    private static readonly LogWord Preview = LogWord.Of(nameof(Preview));

    private static readonly LogWord Test = LogWord.Of(nameof(Test));

    private readonly AppLog log;
    private readonly PageLog reports;
    private readonly IPageReports page;
    private readonly AppBuild build;
    private readonly OutlineScreen screen;
    private ItemCount rowsOfTheFirstPicture = ItemCount.None;

    public AppLogControls(AppLog log, PageLog reports, IPageReports page, AppBuild build, OutlineScreen screen)
    {
        this.log = log;
        this.reports = reports;
        this.page = page;
        this.build = build;
        this.screen = screen;
    }

    public async Task WatchFromTheFirstPictureAsync()
    {
        this.rowsOfTheFirstPicture = this.screen.Log.ShownRows();
        if (this.build.IsAlwaysLogged())
        {
            await this.page.WatchAsync(this.reports);
        }
    }

    public async Task StartAsync()
    {
        var facts = await this.page.FactsAsync();
        await this.log.StartAsync(previous => this.About(facts).Prepend(Opened.With(LogKeys.Previous, previous)), this.page.Opening);
        await this.WatchIfOnAsync();
        if (this.log.IsOn())
        {
            _ = this.screen.Log.TellWhenTheTreeIsShownAsync(this.rowsOfTheFirstPicture);
        }
    }

    public async Task StopAsync()
    {
        this.log.SwitchedOffElsewhere -= this.StopAfterTheSwitchOffElsewhere;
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

        this.Show();
    }

    public void Clear()
    {
        this.screen.Log.Did();
        this.log.Clear();
        this.screen.Show(AppLogSheet.Of(this.log) with { Answer = SheetAnswer.Cleared });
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
                this.screen.Show(open with { Answer = SheetAnswer.CopyRefused });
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
        switch (this.log.Keeping)
        {
            case LogKeeping.On:
                await this.page.WatchAsync(this.reports);
                this.reports.StartWatching();
                this.log.SwitchedOffElsewhere += this.StopAfterTheSwitchOffElsewhere;
                break;
            case LogKeeping.Always:
                this.reports.StartWatching();
                break;
            case LogKeeping.Starting:
            case LogKeeping.Off:
                break;
        }
    }

    private void StopAfterTheSwitchOffElsewhere()
    {
        _ = this.StopAsync();
        this.screen.TellThatTheLogWasSwitchedOff(this.log.Keeping);
    }

    private void Show() => this.screen.Show(AppLogSheet.Of(this.log));

    private IEnumerable<LogLine> About(PageFacts facts) =>
    [
        Device.With(LogKeys.Platform, facts.Platform).With(LogKeys.Screen, facts.Screen).With(LogKeys.Browser, facts.Browser),
        Build.With(LogKeys.Environment, WordOf(this.build.Place)).With(LogKeys.Build, this.build.Commit).With(LogKeys.Runs, this.build.Runs),
        ScreenLines.Of(this.screen.Shape()),
    ];
}
