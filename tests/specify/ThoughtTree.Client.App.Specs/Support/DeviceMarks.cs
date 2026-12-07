using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    public Device TapArrowOf(string title)
    {
        this.screen.Toggle(this.NodeTitled(title).Key);
        return this;
    }

    public Mark MarkOf(string title) => this.NodeTitled(title).Mark;

    public int ItemsInside(string title) => this.NodeTitled(title).Inside.Value;

    private OutlineNode NodeTitled(string title) => AllNodes(this.screen.Nodes).Single(node => node.Title.Text == title);
}
