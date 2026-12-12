using ThoughtTree.Client.App.Capture;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    public Device GoForwardToThePageOf(string title)
    {
        var page = AllNodes(this.screen.Nodes).Single(node => node.Title.Text == title).Key;
        this.history.Push(page);
        this.screen.ShowFocus(page, HistoryEntry.Page);
        return this;
    }
}
