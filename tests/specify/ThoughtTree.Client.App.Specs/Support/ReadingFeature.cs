using System.Collections.Immutable;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class ReadingFeature
{
    public int EventsInTheLastChange { get; private set; }

    public void AddTo(IFeatureStates states) => states.Keep(new TitlesRead([]), this.CountAndRead);

    public IEventLogFollower CountingFrom(IEventLogFollower follower) => new CountingFollower(this, follower);

    private TitlesRead CountAndRead(TitlesRead read, TreeEvent treeEvent)
    {
        this.EventsInTheLastChange++;
        return read.After(treeEvent);
    }

    internal sealed record TitlesRead(ImmutableList<string> Titles)
    {
        public TitlesRead After(TreeEvent treeEvent) => treeEvent is ItemCreated { Title: { } title } ? new(this.Titles.Add(title.Text)) : this;
    }

    private sealed class CountingFollower : IEventLogFollower
    {
        private readonly ReadingFeature reading;
        private readonly IEventLogFollower follower;

        public CountingFollower(ReadingFeature reading, IEventLogFollower follower)
        {
            this.reading = reading;
            this.follower = follower;
        }

        public void Follow(Projector log)
        {
            this.reading.EventsInTheLastChange = 0;
            this.follower.Follow(log);
        }
    }
}
