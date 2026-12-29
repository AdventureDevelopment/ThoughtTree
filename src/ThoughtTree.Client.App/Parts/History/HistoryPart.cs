using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.History;

internal sealed class HistoryPart : IAppPart
{
    public void Register(PartsRegistry parts) => parts.Hears(typeof(BackOrderSlice), typeof(FollowingWhatIsOpen), typeof(GoingBack));
}
