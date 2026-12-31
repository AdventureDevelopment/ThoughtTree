using System.Collections.Immutable;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class PlantedProjection : IFeatureProjection
{
    private ImmutableList<string> titles = [];

    public IReadOnlyList<string> Titles => this.titles;

    public int EventsInTheLastChange { get; private set; }

    public void Take(EventLogChange change)
    {
        this.EventsInTheLastChange = change.Replay(0, 0, (count, _) => count + 1);
        this.titles = change.Replay(this.titles, [], (read, treeEvent) => treeEvent is ItemCreated { Title: { } title } ? read.Add(title.Text) : read);
    }
}
