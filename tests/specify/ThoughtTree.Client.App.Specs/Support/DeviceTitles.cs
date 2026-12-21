using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private TextRange titleSelection;

    public string TitleWithSelection => WithSelectionMarks(this.EditedTitle.Text, this.titleSelection);

    private TitleText EditedTitle => AllNodes(this.screen.Nodes).Single(node => node.State == NodeState.Editing).Title;

    public Device SelectInTitle(string marked)
    {
        this.titleSelection = Unmarked(marked).Selection;
        return this;
    }

    public Device FormatTitle(TitleCommand command)
    {
        var title = this.EditedTitle.Text;
        var change = TitleFormatting.Toggle(this.EditedTitle, command, this.titleSelection);
        this.Type(title[..change.From.Offset] + change.Inserted.Text + title[change.To.Offset..]);
        this.titleSelection = change.Selection;
        return this;
    }
}
