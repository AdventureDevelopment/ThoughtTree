namespace ThoughtTree.Client.App.Diagnostics;

public sealed class ActionLog
{
    private readonly AppLog log;
    private readonly PictureLog pictures;
    private UserInput? input;
    private LastAction? lastAction;

    public ActionLog(AppLog log, PictureLog pictures)
    {
        this.log = log;
        this.pictures = pictures;
    }

    internal void Did(LogLine action)
    {
        if (this.log.Keeping is LogKeeping.Off)
        {
            return;
        }

        var taken = this.input;
        if (this.lastAction is { Written: { } written } before && before.IsHeldOnBy(action, taken))
        {
            this.input = null;
            this.log.Repeat(written, LogCount.One);
            return;
        }

        var caused = this.Caused(action);
        this.lastAction = new LastAction(action, this.log.AddNow(caused.Actor, caused.Line));
        this.pictures.TellWhenDrawn();
    }

    internal CausedLine Caused(LogLine action)
    {
        var taken = this.input;
        this.input = null;
        return taken is null ? new CausedLine(LogActor.App, action) : new CausedLine(LogActor.User, taken.DescribeIn(action));
    }

    internal void Arrived(UserInput arrived) => this.input = arrived;

    internal void Passed(InputEffect effect)
    {
        if (this.input is { Kind: InputKind.Tap or InputKind.Click } passed && effect is InputEffect.UpToTheApp)
        {
            this.log.AddNow(LogActor.User, passed.DescribeIn(PageLines.TapWithoutEffect));
        }

        this.input = null;
    }

    private sealed record LastAction(LogLine Action, WrittenLine? Written)
    {
        public bool IsHeldOnBy(LogLine action, UserInput? input) => input is { Repeat: KeyRepeat.Held } && this.Action == action;
    }
}
