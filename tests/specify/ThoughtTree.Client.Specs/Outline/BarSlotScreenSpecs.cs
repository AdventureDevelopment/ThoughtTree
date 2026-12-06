using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class BarSlotScreenSpecs(BrowserFixture browser)
{
    private const double SmallestTouchTarget = 24;

    private const double TouchTargetWithDivider = 45;

    private const double CompactTouchTargetWithDivider = 37;

    [Scenario]
    public void D_200_D_52_The_bottom_bar_keeps_four_equal_slots_with_Add_here_nearest_the_thumb()
    {
        Phone phone = default!;

        "When the app starts on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "Then the bottom bar shows four equal slots: free for More, Undo and Search, then Add here"
            .x(async () => await phone.BarShouldShowEqualSlotsAsync(
                TestIds.BottomBar,
                Phone.FreeFor(ReservedFor.More),
                Phone.FreeFor(ReservedFor.Undo),
                Phone.FreeFor(ReservedFor.Search),
                Phone.Holding(OutlineTexts.AddHere)));
    }

    [Scenario]
    public void D_200_D_54_The_editing_toolbar_keeps_ten_equal_slots_in_the_order_of_D_54()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here"
            .x(async () => await phone.TapControlAsync(OutlineTexts.AddHere));

        "Then the editing toolbar shows ten equal slots: free for text undo and redo, outdent, indent, move up, move down, free for note and tag, an empty slot and Done"
            .x(async () => await phone.BarShouldShowEqualSlotsAsync(
                TestIds.EditingToolbar,
                Phone.FreeFor(ReservedFor.TextUndo),
                Phone.FreeFor(ReservedFor.TextRedo),
                Phone.Holding(OutlineTexts.Outdent),
                Phone.Holding(OutlineTexts.Indent),
                Phone.Holding(OutlineTexts.MoveUp),
                Phone.Holding(OutlineTexts.MoveDown),
                Phone.FreeFor(ReservedFor.Note),
                Phone.FreeFor(ReservedFor.Tag),
                Phone.EmptySlot,
                Phone.Holding(OutlineTexts.Done)));
    }

    [Scenario]
    public void D_200_On_a_narrow_phone_every_button_of_the_editing_toolbar_is_still_a_touch_target()
    {
        Phone phone = default!;

        "Given the app open on a phone 360 pixels wide"
            .x(async () => phone = await Phone.OpenNarrowAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here"
            .x(async () => await phone.TapControlAsync(OutlineTexts.AddHere));

        "Then every button of the editing toolbar is at least 24 by 24 pixels"
            .x(async () => await phone.ButtonsShouldBeAtLeastAsync(TestIds.EditingToolbar, SmallestTouchTarget));
    }

    [Scenario]
    public void D_200_On_a_narrow_phone_the_bottom_bar_is_one_touch_target_high()
    {
        Phone phone = default!;

        "When the app starts on a phone 360 pixels wide"
            .x(async () => phone = await Phone.OpenNarrowAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "Then the bottom bar is no higher than one touch target of 44 pixels and its divider line"
            .x(async () => await phone.BarShouldBeAtMostAsync(TestIds.BottomBar, TouchTargetWithDivider));
    }

    [Scenario]
    public void D_200_On_a_narrow_phone_the_editing_toolbar_is_one_touch_target_high()
    {
        Phone phone = default!;

        "Given the app open on a phone 360 pixels wide"
            .x(async () => phone = await Phone.OpenNarrowAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here"
            .x(async () => await phone.TapControlAsync(OutlineTexts.AddHere));

        "Then the editing toolbar is no higher than one touch target of 44 pixels and its divider line"
            .x(async () => await phone.BarShouldBeAtMostAsync(TestIds.EditingToolbar, TouchTargetWithDivider));
    }

    [Scenario]
    public void D_200_On_a_tablet_the_bottom_bar_is_one_touch_target_high()
    {
        Phone tablet = default!;

        "When the app starts on a tablet"
            .x(async () => tablet = await Phone.OpenTabletAsync(browser))
            .Teardown(async () => await tablet.CloseAsync());

        "Then the bottom bar is no higher than one touch target of 44 pixels and its divider line"
            .x(async () => await tablet.BarShouldBeAtMostAsync(TestIds.BottomBar, TouchTargetWithDivider));
    }

    [Scenario]
    public void D_200_On_a_tablet_the_editing_toolbar_is_one_touch_target_high()
    {
        Phone tablet = default!;

        "Given the app open on a tablet"
            .x(async () => tablet = await Phone.OpenTabletAsync(browser))
            .Teardown(async () => await tablet.CloseAsync());

        "When the user taps Add here"
            .x(async () => await tablet.TapControlAsync(OutlineTexts.AddHere));

        "Then the editing toolbar is no higher than one touch target of 44 pixels and its divider line"
            .x(async () => await tablet.BarShouldBeAtMostAsync(TestIds.EditingToolbar, TouchTargetWithDivider));
    }

    [Scenario]
    public void D_200_On_a_phone_in_landscape_the_bottom_bar_is_one_compact_touch_target_high()
    {
        Phone phone = default!;

        "When the app starts on a phone in landscape"
            .x(async () => phone = await Phone.OpenInLandscapeAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "Then the bottom bar is no higher than one compact touch target of 36 pixels and its divider line"
            .x(async () => await phone.BarShouldBeAtMostAsync(TestIds.BottomBar, CompactTouchTargetWithDivider));

        "And its buttons are still at least 24 by 24 pixels"
            .x(async () => await phone.ButtonsShouldBeAtLeastAsync(TestIds.BottomBar, SmallestTouchTarget));
    }

    [Scenario]
    public void D_200_On_a_phone_in_landscape_the_editing_toolbar_is_one_compact_touch_target_high()
    {
        Phone phone = default!;

        "Given the app open on a phone in landscape"
            .x(async () => phone = await Phone.OpenInLandscapeAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here"
            .x(async () => await phone.TapControlAsync(OutlineTexts.AddHere));

        "Then the editing toolbar is no higher than one compact touch target of 36 pixels and its divider line"
            .x(async () => await phone.BarShouldBeAtMostAsync(TestIds.EditingToolbar, CompactTouchTargetWithDivider));

        "And its buttons are still at least 24 by 24 pixels"
            .x(async () => await phone.ButtonsShouldBeAtLeastAsync(TestIds.EditingToolbar, SmallestTouchTarget));
    }
}
