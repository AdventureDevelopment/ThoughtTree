using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private NodeKey? CurrentPage => this.history.Count > 0 ? this.history.Peek() : null;

    public Device GoBack()
    {
        this.history.Pop();
        return this.ArriveAt(HistoryEntry.Page);
    }

    public Device GoForwardToThePageOf(string title)
    {
        var page = AllNodes(this.screen.Nodes).Single(node => node.Title.Text == title).Key;
        this.history.Push(page);
        this.screen.Arrive(page, HistoryEntry.Page);
        return this;
    }

    public Device GoBackFromTheSheet() => this.ArriveAt(HistoryEntry.Page);

    public Device ArriveAtTheSheetEntry() => this.ArriveAt(HistoryEntry.CaptureSheet);

    public Device GoForwardToTheSheet() => this.ArriveAtTheSheetEntry();

    private Device ArriveAt(HistoryEntry entry)
    {
        this.screen.Arrive(this.CurrentPage, entry);
        return this;
    }
}
