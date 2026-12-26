using System.Diagnostics;
using AppStore.Shared;
using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Microsoft.JSInterop;

namespace AppStore.Components;

public sealed record Timing(string Event, double MedianMicroseconds, double P90Microseconds, double PaneDraws);

/// Called by the harness: time per event, as runs of many events, because the browser's clock is coarse.
public sealed class Measurement(IRunningApp app)
{
    private readonly IRunningApp app = app;

    [JSInvokable]
    public Timing[] Run(int runs, int eventsPerRun)
    {
        var item = new ItemId("seed-3");
        var count = 0;
        this.app.User.BeginWriting(PaneId.Left, new ItemId("seed-2"));
        return
        [
            Time("tick", runs, eventsPerRun, () => this.app.User.Tick(PaneId.Left, item)),
            Time("typed letter", runs, eventsPerRun, () => this.app.User.Type($"Title {++count}")),
            Time("renamed elsewhere (tree event)", runs, eventsPerRun, () =>
                _ = this.app.Tree.Write(Origin.OtherDevice, _ => [new Renamed(new("elsewhere"), item, $"Title {++count}")])),
        ];
    }

    /// Milliseconds until every row but one is gone from both panes.
    [JSInvokable]
    public async Task<double> ArchiveAllButOne()
    {
        var items = this.app.Tree.Tree.Outline().Skip(1).Select(row => row.Item.Id).ToList();
        var started = Stopwatch.GetTimestamp();
        await this.app.Tree.Write(Origin.OtherDevice, _ => [.. items.Select(item => new Archived(new("elsewhere"), item))]);
        await Task.Yield();
        return Stopwatch.GetElapsedTime(started).TotalMilliseconds;
    }

    private static Timing Time(string name, int runs, int eventsPerRun, Action happens)
    {
        for (var warmUp = 0; warmUp < eventsPerRun; warmUp++)
        {
            happens();
        }

        var drawsBefore = Pane.Renders;
        var times = new List<double>();
        for (var run = 0; run < runs; run++)
        {
            var started = Stopwatch.GetTimestamp();
            for (var next = 0; next < eventsPerRun; next++)
            {
                happens();
            }

            times.Add(Stopwatch.GetElapsedTime(started).TotalMicroseconds / eventsPerRun);
        }

        times.Sort();
        return new Timing(name, times[runs / 2], times[runs * 9 / 10], (double)(Pane.Renders - drawsBefore) / (runs * eventsPerRun));
    }
}
