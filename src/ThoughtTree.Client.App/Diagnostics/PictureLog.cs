namespace ThoughtTree.Client.App.Diagnostics;

public sealed class PictureLog
{
    private readonly AppLog log;
    private readonly IPagePictures page;
    private ILoggedScreen? screen;
    private NextPicture nextPicture = NextPicture.NotAsked;
    private LogCount rowsOfTheFirstPicture = LogCount.None;

    public PictureLog(AppLog log, IPagePictures page)
    {
        this.log = log;
        this.page = page;
    }

    private enum NextPicture
    {
        NotAsked,
        Awaited,
    }

    private LogCount ShownRows => this.screen?.ShownRows() ?? LogCount.None;

    internal LogSize? Memory() => this.log.IsOn() ? this.page.Memory() : null;

    internal void StartWithTheFirstPictureOf(ILoggedScreen shown)
    {
        this.screen = shown;
        this.rowsOfTheFirstPicture = this.ShownRows;
    }

    internal void TellWhenDrawn()
    {
        if (this.nextPicture is NextPicture.NotAsked && this.log.Keeping is not LogKeeping.Off)
        {
            this.nextPicture = NextPicture.Awaited;
            _ = this.TellTheNextPictureAsync();
        }
    }

    internal async Task TellWhenTheTreeIsShownAsync()
    {
        if (await this.page.TreeShownAsync().ConfigureAwait(false) is { } first)
        {
            this.log.TellAt(first.At, OpeningLines.Shown(this.rowsOfTheFirstPicture, first.Page));
        }
    }

    private async Task TellTheNextPictureAsync()
    {
        var painting = await this.page.NextPictureAsync().ConfigureAwait(false);
        this.nextPicture = NextPicture.NotAsked;
        if (painting is { } sinceFinished)
        {
            this.log.TellBefore(sinceFinished, PageLines.Finish);
        }

        this.log.Tell(PageLines.Drawn(this.ShownRows));
    }
}
