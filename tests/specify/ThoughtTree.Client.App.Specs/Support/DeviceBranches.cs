using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    public Device ToggleArrowOf(string title)
    {
        this.screen.Toggle(this.NodeTitled(title).Key);
        return this;
    }

    public Device CollapseAll() => this.ChooseInMore(MoreEntry.CollapseAll);

    public Device ExpandAll() => this.ChooseInMore(MoreEntry.ExpandAll);

    public Device OpenMore() => this.Do(this.screen.OpenMore);

    public Device CloseMore() => this.Do(this.screen.CloseMore);

    public Device NextInMore() => this.Do(this.screen.FocusNextMoreEntry);

    public Device PreviousInMore() => this.Do(this.screen.FocusPreviousMoreEntry);

    public MoreMenu More => this.screen.More;

    public MoreEntry FocusedInMore => this.screen.FocusedMoreEntry;

    private Device ChooseInMore(MoreEntry entry)
    {
        this.screen.OpenMore();
        this.screen.Choose(entry);
        return this;
    }

    public NodeBranch BranchOf(string title) => this.NodeTitled(title).Branch;

    public int ItemsInside(string title) => this.NodeTitled(title).Inside.Value;

    private OutlineNode NodeTitled(string title) => AllNodes(this.screen.Nodes).Single(node => node.Title.Text == title);
}
