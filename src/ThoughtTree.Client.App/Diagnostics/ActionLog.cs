using System.Runtime.CompilerServices;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

public sealed class ActionLog
{
    private static readonly LogWord User = LogWord.Of(nameof(User));

    private static readonly LogWord App = LogWord.Of(nameof(App));

    private static readonly LogWord TapWithoutEffect = LogWord.Of(nameof(TapWithoutEffect));

    private static readonly LogLine Finished = LogLine.Named(LogWord.Of("app.finished"));

    private static readonly LogLine Drawn = LogLine.Named(LogWord.Of("app.drawn"));

    private const string AsyncEnding = "Async";

    private static readonly ItemCount Once = new(1);

    private readonly IPageReports page;
    private UserInput? input;
    private Held? held;
    private Func<ItemCount> shownRows = () => ItemCount.None;
    private NextPicture nextPicture = NextPicture.NotAsked;

    public ActionLog(AppLog log, IPageReports page)
    {
        this.Lines = log;
        this.page = page;
    }

    private enum NextPicture
    {
        NotAsked,
        Awaited,
    }

    internal AppLog Lines { get; }

    internal ByteCount? Memory => this.Lines.IsOn() ? this.page.Memory() : null;

    public void Did([CallerMemberName] string command = "")
    {
        if (this.Lines.Keeping is LogKeeping.Off)
        {
            return;
        }

        var name = LogWord.Of(command.EndsWith(AsyncEnding, StringComparison.Ordinal) ? command[..^AsyncEnding.Length] : command);
        var taken = this.input;
        this.input = null;
        if (taken is { Repeat: KeyRepeat.Held } && this.held is { Line: { } line } before && before.Command == name)
        {
            this.Lines.Repeat(line, Once);
            return;
        }

        var written = this.Lines.AddAtOnce(taken is null ? LogLine.Named(name.Under(App)) : taken.DescribeIn(LogLine.Named(name.Under(User))));
        this.held = new Held(name, written);
        _ = this.TellWhenDrawnAsync();
    }

    internal ItemCount ShownRows() => this.shownRows();

    internal void CountRowsWith(Func<ItemCount> rows) => this.shownRows = rows;

    internal void Arrived(UserInput arrived) => this.input = arrived;

    internal void Passed(InputEffect effect)
    {
        if (this.input is { Kind: InputKind.Tap or InputKind.Click } passed && effect is InputEffect.UpToTheApp)
        {
            this.Lines.AddAtOnce(passed.DescribeIn(LogLine.Named(TapWithoutEffect.Under(User))));
        }

        this.input = null;
    }

    internal void TellWhenDrawn() => _ = this.TellWhenDrawnAsync();

    internal async Task TellWhenDrawnAsync()
    {
        if (this.nextPicture is NextPicture.Awaited || this.Lines.Keeping is LogKeeping.Off)
        {
            return;
        }

        this.nextPicture = NextPicture.Awaited;
        var painting = await this.page.NextPictureAsync().ConfigureAwait(false);
        this.nextPicture = NextPicture.NotAsked;
        if (painting is { } sinceFinished)
        {
            this.Lines.AddBefore(sinceFinished, Finished);
        }

        this.Lines.Add(Drawn.With(LogKeys.Rows, this.shownRows()));
    }

    internal async Task TellWhenTheTreeIsShownAsync(ItemCount rows)
    {
        if (await this.page.TreeShownAsync().ConfigureAwait(false) is { } first)
        {
            this.Lines.AddAt(first.At, OpeningLines.Shown(rows, first.Page));
        }
    }

    private sealed record Held(LogWord Command, WrittenLine? Line);
}
