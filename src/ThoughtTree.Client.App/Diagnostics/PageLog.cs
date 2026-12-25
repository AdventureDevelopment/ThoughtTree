using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

public sealed class PageLog
{
    internal const string ClosedName = "app.closed";

    private static readonly LogLine Closed = LogLine.Named(LogWord.Of(ClosedName));

    private static readonly LogLine Background = LogLine.Named(LogWord.Of("app.background"));

    private static readonly LogLine Foreground = LogLine.Named(LogWord.Of("app.foreground"));

    private static readonly LogLine Rotated = LogLine.Named(LogWord.Of("app.rotated"));

    private static readonly LogLine KeyboardShown = LogLine.Named(LogWord.Of("app.keyboard-shown"));

    private static readonly LogLine KeyboardHidden = LogLine.Named(LogWord.Of("app.keyboard-hidden"));

    private static readonly LogLine Error = LogLine.Named(LogWord.Of("app.error"));

    private static readonly LogLine Edit = LogLine.Named(LogWord.Of("user.edit"));

    private static readonly LogLine Scroll = LogLine.Named(LogWord.Of("user.scroll"));

    private static readonly LogWord Landscape = LogWord.Of(nameof(Landscape));

    private static readonly LogWord Portrait = LogWord.Of(nameof(Portrait));

    private readonly AppLog log;
    private readonly ActionLog actions;
    private readonly StandstillWatch standstill;
    private KeyboardInUse keyboard = KeyboardInUse.None;
    private PageStay stay = PageStay.Open;

    public PageLog(AppLog log, ActionLog actions, TimeProvider time)
    {
        this.log = log;
        this.actions = actions;
        this.standstill = new StandstillWatch(log, time);
    }

    private enum PageStay
    {
        Open,
        Closing,
    }

    public void Arrived(UserInput input) => this.actions.Arrived(input);

    public void Passed(InputEffect effect) => this.actions.Passed(effect);

    public void Edited(InputKind by, LogWord part, TimeSpan lasted, TimeSpan? slowest)
    {
        var line = Edit.With(LogKeys.By, UserInput.KindWord(by)).With(LogKeys.On, part).With(LogKeys.Lasted, lasted);
        this.log.Add(slowest is { } answer ? line.With(LogKeys.Slowest, answer) : line);
    }

    public void Scrolled(InputKind by, LogWord part, TimeSpan lasted, TimeSpan stutter) =>
        this.log.Add(Scroll.With(LogKeys.By, UserInput.KindWord(by)).With(LogKeys.On, part).With(LogKeys.Lasted, lasted).With(LogKeys.Stutter, stutter));

    public void Left()
    {
        this.standstill.Stop();
        if (this.stay is PageStay.Open)
        {
            this.log.AddAtOnce(Background);
        }
    }

    public void Returned()
    {
        this.stay = PageStay.Open;
        this.log.Add(Foreground);
        this.StartWatching();
    }

    public void Turned(ScreenTurn turn) => this.log.Add(Rotated.With(LogKeys.To, turn switch
    {
        ScreenTurn.Landscape => Landscape,
        ScreenTurn.Portrait => Portrait,
    }));

    public void KeyboardChanged(KeyboardInUse shown)
    {
        if (shown is KeyboardInUse.OnScreen != this.keyboard is KeyboardInUse.OnScreen)
        {
            this.log.Add(shown is KeyboardInUse.OnScreen ? KeyboardShown : KeyboardHidden);
        }

        this.keyboard = shown;
    }

    public void Closing()
    {
        this.stay = PageStay.Closing;
        this.log.AddAtOnce(Closed);
    }

    public void Failed(LogWord type) => this.log.AddOrJoin(Error.With(LogKeys.Type, type), new ItemCount(1));

    internal void StartWatching()
    {
        if (this.log.IsOn())
        {
            this.standstill.Start();
        }
    }

    internal void StopWatching() => this.standstill.Stop();
}
