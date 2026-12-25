namespace ThoughtTree.Client.App.Diagnostics;

public sealed class AppLogControls
{
    private readonly AppLog log;
    private readonly ActionLog actions;
    private readonly PictureLog pictures;
    private readonly PageLog reports;
    private readonly IPageReports page;
    private readonly IInputCause cause;
    private readonly AppBuild build;
    private readonly ILoggedScreen screen;

    public AppLogControls(AppLog log, ActionLog actions, PictureLog pictures, PageLog reports, IPageReports page, IInputCause cause, AppBuild build, ILoggedScreen screen)
    {
        this.log = log;
        this.actions = actions;
        this.pictures = pictures;
        this.reports = reports;
        this.page = page;
        this.cause = cause;
        this.build = build;
        this.screen = screen;
    }

    public async Task StartAsync(Task pageIsReady)
    {
        this.pictures.StartWithTheFirstPictureOf(this.screen);
        if (this.build.IsAlwaysLogged())
        {
            await this.page.WatchAsync(this.reports);
        }

        await pageIsReady;
        var facts = await this.page.FactsAsync();
        if (facts.Opening is { } opening)
        {
            this.log.CountFrom(opening);
        }

        await this.log.StartAsync(previous => this.FirstLines(facts).Prepend(PageLines.Opened(previous)));
        await this.WatchAsTheLogIsKeptAsync();
        if (this.log.IsOn())
        {
            _ = this.pictures.TellWhenTheTreeIsShownAsync();
        }
    }

    public async Task StopAsync()
    {
        this.log.SwitchedOffElsewhere -= this.StopAfterTheSwitchOffElsewhere;
        this.reports.StopTheStandstillWatch();
        await this.page.UnwatchAsync();
    }

    public Task OpenedSheetAsync() => this.log.IsOn() ? Task.CompletedTask : this.cause.RememberAsync();

    public Task ClosedSheetAsync() => this.log.IsOn() ? Task.CompletedTask : this.cause.ForgetAsync();

    public async Task SwitchAsync()
    {
        switch (this.log.Keeping)
        {
            case LogKeeping.Off:
                var switching = this.actions.Caused(AppLogLines.SwitchOn);
                this.log.SwitchOn(switching, this.FirstLines(await this.page.FactsAsync()));
                await this.WatchAsTheLogIsKeptAsync();
                break;
            case LogKeeping.On:
                this.log.SwitchOff(this.actions.Caused(AppLogLines.SwitchOff));
                await this.StopAsync();
                await this.cause.RememberAsync();
                break;
            case LogKeeping.Starting:
            case LogKeeping.Always:
                break;
        }

        this.screen.Show(AppLogSheet.Of(this.log));
    }

    public void Clear()
    {
        this.log.Clear(this.actions.Caused(AppLogLines.Clear));
        this.screen.Show(AppLogSheet.Of(this.log) with { Answer = SheetAnswer.Cleared });
    }

    public async Task CopyAsync(Func<Task<CopyOutcome>> copyTheText)
    {
        this.actions.Did(AppLogLines.Copy);
        switch (await copyTheText())
        {
            case CopyOutcome.Copied:
                this.screen.TellThatTheLogWasCopied();
                break;
            case CopyOutcome.Refused:
                this.ChangeTheOpenSheet(open => open with { Answer = SheetAnswer.CopyRefused });
                break;
        }
    }

    private async Task WatchAsTheLogIsKeptAsync()
    {
        switch (this.log.Keeping)
        {
            case LogKeeping.On:
                await this.page.WatchAsync(this.reports);
                this.reports.StartTheStandstillWatch();
                this.log.SwitchedOffElsewhere += this.StopAfterTheSwitchOffElsewhere;
                break;
            case LogKeeping.Always:
                this.reports.StartTheStandstillWatch();
                break;
            case LogKeeping.Starting:
            case LogKeeping.Off:
                break;
        }
    }

    private void StopAfterTheSwitchOffElsewhere()
    {
        _ = this.StopWhileTheSheetMayBeOpenAsync();
        this.ChangeTheOpenSheet(open => open with { Keeping = this.log.Keeping });
    }

    private async Task StopWhileTheSheetMayBeOpenAsync()
    {
        await this.StopAsync();
        if (this.screen.OpenSheet is not null)
        {
            await this.cause.RememberAsync();
        }
    }

    private void ChangeTheOpenSheet(Func<AppLogSheet, AppLogSheet> change)
    {
        if (this.screen.OpenSheet is { } open)
        {
            this.screen.Show(change(open));
        }
    }

    private IEnumerable<LogLine> FirstLines(PageFacts facts) => [AppLogLines.Of(facts), AppLogLines.Of(this.build), this.screen.DescribeTheTree()];
}
