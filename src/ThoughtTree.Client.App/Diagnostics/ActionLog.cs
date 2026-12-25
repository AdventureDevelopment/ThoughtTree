namespace ThoughtTree.Client.App.Diagnostics;

public sealed class ActionLog
{
    private readonly AppLog log;
    private readonly PictureLog pictures;
    private readonly IInputCause cause;
    private LastAction? lastAction;

    public ActionLog(AppLog log, PictureLog pictures, IInputCause cause)
    {
        this.log = log;
        this.pictures = pictures;
        this.cause = cause;
    }

    internal void Did(LogLine action)
    {
        if (this.log.Keeping is LogKeeping.Off)
        {
            return;
        }

        var input = this.cause.Current();
        if (this.lastAction is { Written: { } written } before && before.IsHeldOnBy(action, input))
        {
            this.log.Repeat(written, LogCount.One);
            return;
        }

        var caused = CausedLine.By(input, action);
        this.lastAction = new LastAction(action, input?.Part, this.log.AddNow(caused.Actor, caused.Line));
        this.pictures.TellWhenDrawn();
    }

    internal CausedLine Caused(LogLine action) => CausedLine.By(this.cause.Current(), action);

    private sealed record LastAction(LogLine Action, LogWord? Part, WrittenLine? Written)
    {
        public bool IsHeldOnBy(LogLine action, UserInput? input) =>
            input is { Kind: InputKind.Key, Repeat: KeyRepeat.Held } && this.Action == action && this.Part == input.Part;
    }
}
