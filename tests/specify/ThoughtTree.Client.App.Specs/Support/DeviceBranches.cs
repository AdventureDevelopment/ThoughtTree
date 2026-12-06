using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    public Device ToggleArrowOf(string title)
    {
        this.screen.Toggle(this.NodeTitled(title).Key);
        return this;
    }

    public Device CollapseAll() => this.Do(this.screen.CollapseAll);

    public Device ExpandAll() => this.Do(this.screen.ExpandAll);

    public NodeBranch BranchOf(string title) => this.NodeTitled(title).Branch;

    public int ItemsInside(string title) => this.NodeTitled(title).Inside.Value;

    private OutlineNode NodeTitled(string title) => AllNodes(this.screen.Nodes).Single(node => node.Title.Text == title);
}
