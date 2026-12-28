using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.General;

internal interface ITreeReading
{
    public Projector Projector { get; }

    public DeviceId Device { get; }
}
