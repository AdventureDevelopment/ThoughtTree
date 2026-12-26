using Contributions.App.General;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

/// Tags came last and touched no file of the outline, the row, the menu or another feature.
public sealed class TagsBehaviour
{
    private readonly Screen screen = new();

    [Fact]
    public void Tagging_puts_a_chip_on_the_row_and_a_second_time_takes_it_away()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("tag");
        this.screen.RowsOf(PaneId.Right).ElementAt(5).ShouldBe("  Rome #later");
        this.screen.Choose("tag");

        this.screen.RowsOf(PaneId.Right).ElementAt(5).ShouldBe("  Rome");
    }

    [Fact]
    public void A_tap_on_a_chip_filters_and_another_one_ends_it()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("tag");
        this.screen.Tap("rome", Look.Chip);
        this.screen.RowsOf(PaneId.Left).ShouldBe(["~Travel", "  Rome #later"]);
        this.screen.Tap("rome", Look.Chip);

        this.screen.RowsOf(PaneId.Left).Count().ShouldBe(8);
    }
}
