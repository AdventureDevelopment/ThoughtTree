namespace ThoughtTree.Client.App.Diagnostics;

public sealed class FeatureLog
{
    private readonly AppLog log;
    private readonly ActionLog actions;
    private readonly PictureLog pictures;

    public FeatureLog(AppLog log, ActionLog actions, PictureLog pictures)
    {
        this.log = log;
        this.actions = actions;
        this.pictures = pictures;
    }

    internal void Did(LogLine action) => this.actions.Did(action);

    internal void Tell(LogLine line) => this.log.Tell(line);

    internal void TellNow(LogLine line) => this.log.AddNow(LogActor.App, line);

    internal void TellCounted(LogLine line, LogCount times) => this.log.TellCounted(line, times);

    internal void TellWhenDrawn() => this.pictures.TellWhenDrawn();

    internal LogSize? Memory() => this.pictures.Memory();

    internal AppLogSheet Sheet() => AppLogSheet.Of(this.log);
}
