using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed class ImportRun
{
    private static readonly TimeSpan ShownAfter = TimeSpan.FromMilliseconds(500);

    private readonly TimeProvider time;
    private readonly long started;
    private Going going = Going.On;
    private Taking taking = Taking.AMoment;

    internal ImportRun(ItemId target, ImportPhase phase, TimeProvider time, ImportLog log)
    {
        this.Target = target;
        this.Phase = phase;
        this.time = time;
        this.Log = log;
        this.started = time.GetTimestamp();
    }

    public event Action? Changed;

    private enum Going
    {
        On,
        Cancelled,
    }

    private enum Taking
    {
        AMoment,
        Longer,
    }

    public ImportPhase Phase { get; private set; }

    public ChosenFileName File { get; private set; }

    public ItemProgress Progress { get; private set; } = ItemProgress.None;

    internal ItemId Target { get; }

    internal ImportLog Log { get; }

    public bool ShowsItself() => this.Phase switch
    {
        ImportPhase.Choosing or ImportPhase.ReadingAgain => false,
        ImportPhase.Reading or ImportPhase.Adding => this.taking is Taking.Longer,
        ImportPhase.Waiting => true,
    };

    public bool AddsItems() => this.Phase switch
    {
        ImportPhase.Adding => true,
        ImportPhase.Choosing or ImportPhase.Reading or ImportPhase.ReadingAgain or ImportPhase.Waiting => false,
    };

    public void Cancel()
    {
        this.going = Going.Cancelled;
        this.Log.Cancel();
        this.Changed?.Invoke();
    }

    public bool IsCancelled() => this.going is Going.Cancelled;

    public override string ToString() => $"{this.Phase}, {this.Progress}";

    internal void StartReading(ChosenFileName file)
    {
        this.File = file;
        this.Enter(ImportPhase.Reading);
    }

    internal void Enter(ImportPhase phase)
    {
        this.Phase = phase;
        this.Changed?.Invoke();
    }

    internal void Add(ItemProgress progress)
    {
        this.Progress = progress;
        this.GoOn();
    }

    internal void GoOn()
    {
        this.taking = this.time.GetElapsedTime(this.started) >= ShownAfter ? Taking.Longer : Taking.AMoment;
        this.Changed?.Invoke();
    }
}
