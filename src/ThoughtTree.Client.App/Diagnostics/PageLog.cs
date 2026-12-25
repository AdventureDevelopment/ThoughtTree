namespace ThoughtTree.Client.App.Diagnostics;

public sealed class PageLog
{
    private readonly AppLog log;
    private readonly ActionLog actions;
    private readonly StandstillWatch standstill;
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

    public void Edited(InputKind by, LogWord part, TimeSpan lasted, TimeSpan? slowest) => this.log.Add(LogActor.User, PageLines.Written(by, part, lasted, slowest));

    public void Scrolled(InputKind by, LogWord part, TimeSpan lasted, TimeSpan stutter) => this.log.Add(LogActor.User, PageLines.Scrolled(by, part, lasted, stutter));

    public void Left()
    {
        this.standstill.Stop();
        if (this.stay is PageStay.Open)
        {
            this.log.AddNow(LogActor.App, PageLines.Leave);
        }
    }

    public void Returned()
    {
        this.stay = PageStay.Open;
        this.log.Tell(PageLines.Return);
        this.StartTheStandstillWatch();
    }

    public void Turned(ScreenTurn turn) => this.log.Tell(PageLines.Turned(turn));

    public void Closing()
    {
        this.stay = PageStay.Closing;
        this.log.AddNow(LogActor.App, PageLines.Close);
    }

    public void Failed(LogWord type) => this.log.TellCounted(PageLines.Failed(type), LogCount.One);

    internal void StartTheStandstillWatch()
    {
        if (this.log.IsOn())
        {
            this.standstill.Start();
        }
    }

    internal void StopTheStandstillWatch() => this.standstill.Stop();
}
