using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record ListedBranch(TitleText Title, ItemCount Items)
{
    public override string ToString() => $"{this.Items.Value} items listed in a note";
}
