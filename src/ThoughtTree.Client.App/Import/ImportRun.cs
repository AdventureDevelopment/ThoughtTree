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

    internal ImportRun(ItemId target, ImportPhase phase, TimeProvider time)
    {
        this.Target = target;
        this.Phase = phase;
        this.time = time;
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

    public ItemCount Done { get; private set; }

    public ItemCount Total { get; private set; }

    internal ItemId Target { get; }

    public bool ShowsItself() => this.Phase switch
    {
        ImportPhase.Choosing => false,
        ImportPhase.Reading or ImportPhase.Adding => this.taking is Taking.Longer,
        ImportPhase.Waiting or ImportPhase.Drawing => true,
    };

    public bool AddsItems() => this.Phase switch
    {
        ImportPhase.Adding or ImportPhase.Drawing => true,
        ImportPhase.Choosing or ImportPhase.Reading or ImportPhase.Waiting => false,
    };

    public bool MayBeCancelled() => this.Phase is not ImportPhase.Drawing;

    public void Cancel()
    {
        this.going = Going.Cancelled;
        this.Changed?.Invoke();
    }

    public bool IsCancelled() => this.going is Going.Cancelled;

    public override string ToString() => $"{this.Phase}, {this.Done.Value} of {this.Total.Value} items";

    internal void Read(ChosenFileName file)
    {
        this.File = file;
        this.Enter(ImportPhase.Reading);
    }

    internal void Enter(ImportPhase phase)
    {
        this.Phase = phase;
        this.Changed?.Invoke();
    }

    internal void Report(ItemCount done, ItemCount total)
    {
        this.Done = done;
        this.Total = total;
        this.taking = this.time.GetElapsedTime(this.started) >= ShownAfter ? Taking.Longer : Taking.AMoment;
        this.Changed?.Invoke();
    }
}
