using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    public MoreMenu More => this.screen.More;

    public MoreEntry? HighlightedInMore => this.screen.HighlightedMoreEntry;

    public Device CollapseAll() => this.ChooseInMore(MoreEntry.CollapseAll);

    public Device ExpandAll() => this.ChooseInMore(MoreEntry.ExpandAll);

    public Device OpenMore() => this.Do(this.screen.OpenMore);

    public Device CloseMore() => this.Do(this.screen.CloseMore);

    public Device NextInMore() => this.Do(this.screen.HighlightNextEntry);

    public Device PreviousInMore() => this.Do(this.screen.HighlightPreviousEntry);

    public Device NextInMenu() => this.Do(this.screen.HighlightNextEntry);

    public Device PreviousInMenu() => this.Do(this.screen.HighlightPreviousEntry);

    private Device ChooseInMore(MoreEntry entry)
    {
        this.screen.OpenMore();
        this.screen.Choose(entry);
        return this;
    }
}
