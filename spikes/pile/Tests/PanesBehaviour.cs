using Contributions.App.General;
using Contributions.Domain;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

/// Who has the keyboard, worked out from three states: the panes, the outline and the overlays.
public sealed class PanesBehaviour
{
    private static readonly ActionId Elsewhere = new("elsewhere");

    private readonly Screen screen = new();

    [Fact]
    public void A_tap_in_the_other_pane_makes_it_active_with_the_row_that_was_tapped()
    {
        this.screen.Happens(new RowFocused(PaneId.Right, new("travel")));
        this.screen.GoTo("rome");
        this.screen.Happens(new RowFocused(PaneId.Right, new("lisbon")));

        this.screen.Keyboard.ShouldBe("Right lisbon");
        this.screen.Selected().ShouldBe("rome");
    }

    [Fact]
    public void When_the_row_with_the_keyboard_goes_its_neighbour_above_takes_it()
    {
        this.screen.GoTo("lisbon");
        this.screen.Elsewhere(new Archived(Elsewhere, new("lisbon")));

        this.screen.Keyboard.ShouldBe("Left rome");
    }

    [Fact]
    public void When_a_row_goes_in_the_other_pane_the_keyboard_stays()
    {
        this.screen.Happens(new RowFocused(PaneId.Right, new("lisbon")));
        this.screen.GoTo("ideas");
        this.screen.Elsewhere(new Archived(Elsewhere, new("lisbon")));

        this.screen.Keyboard.ShouldBe("Left ideas");
        this.screen.Selected(PaneId.Right).ShouldBe("rome");
    }

    [Fact]
    public void A_row_that_goes_under_a_sheet_leaves_the_keyboard_with_the_sheet_and_then_with_what_it_stood_in()
    {
        this.screen.GoTo("lisbon");
        this.screen.Choose("export");
        this.screen.Elsewhere(new Archived(Elsewhere, new("lisbon")));
        this.screen.Keyboard.ShouldBe("export");
        this.screen.CloseOverlay("export");

        this.screen.Keyboard.ShouldBe("Left travel");
    }

    [Fact]
    public void A_collapsed_item_takes_the_keyboard_of_a_row_inside_it()
    {
        this.screen.GoTo("lisbon");
        this.screen.TapFold("travel");

        this.screen.Keyboard.ShouldBe("Left travel");
    }

    [Fact]
    public void Keyboard_in_a_search_field_is_not_taken_by_a_row_that_gets_selected()
    {
        this.screen.GoTo("notebook");
        this.screen.Happens(new KeyboardWentElsewhere(PaneId.Left));
        this.screen.Search("rome");

        this.screen.Selected().ShouldBe("rome");
        this.screen.Keyboard.ShouldBeEmpty();
    }

    [Fact]
    public void What_vanishes_with_the_keyboard_hands_it_to_the_selected_row()
    {
        this.screen.GoTo("rome");
        this.screen.Happens(new KeyboardWentElsewhere(PaneId.Left));
        this.screen.Happens(new KeyboardLost(PaneId.Left));

        this.screen.Keyboard.ShouldBe("Left rome");
    }

    [Fact]
    public void Finishing_a_title_by_leaving_it_does_not_bring_the_keyboard_back()
    {
        this.screen.OpenTitle("rome");
        this.screen.Keyboard.ShouldBe("outline Left field");
        this.screen.Press(new App.Core.Writing.Leave());
        this.screen.Keyboard.ShouldBeEmpty();
        this.screen.OpenTitle("rome");
        this.screen.Finish();

        this.screen.Keyboard.ShouldBe("Left rome");
    }
}
