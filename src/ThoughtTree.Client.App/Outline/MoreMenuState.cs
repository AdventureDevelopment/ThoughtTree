namespace ThoughtTree.Client.App.Outline;

internal sealed record MoreMenuState
{
    private readonly int highlighted;

    private MoreMenuState(MoreMenu menu, int highlighted)
    {
        this.Menu = menu;
        this.highlighted = highlighted;
    }

    public static MoreMenuState Closed { get; } = new(MoreMenu.Closed, 0);

    public static MoreMenuState Opened { get; } = new(MoreMenu.Open, 0);

    public MoreMenu Menu { get; }

    public MoreEntry? Highlighted => this.Menu switch
    {
        MoreMenu.Open => MoreEntries.All[this.highlighted],
        MoreMenu.Closed => null,
    };

    public MoreMenuState Next() => this.MovedBy(1);

    public MoreMenuState Previous() => this.MovedBy(-1);

    private MoreMenuState MovedBy(int step)
    {
        var count = MoreEntries.All.Count;
        return new(this.Menu, (this.highlighted + step + count) % count);
    }
}
