using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.App.Parts.Overlays;

public sealed record SheetShown(SheetName? Sheet)
{
    public bool IsOpen() => this.Sheet is not null;

    public PlaceName Content => PlaceName.Of(this.Sheet.GetValueOrDefault());

    public ElementId Element => ElementId.Of(this.Sheet.GetValueOrDefault());

    public UserEvent WhenClosed() => new SheetClosed(this.Sheet.GetValueOrDefault());
}
