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
    [Scenario]
    public void D_200_D_52_The_bottom_bar_keeps_three_equal_slots_then_Add_here_nearest_the_thumb()
    {
        Phone phone = default!;

        "When the app starts on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "Then the bottom bar shows three equal slots, More and then free for Undo and Search, then Add here on its own"
            .x(async () => await phone.Bars.BarShouldShowEqualSlotsThenEndButtonAsync(
                TestIds.BottomBar,
                PhoneBars.Holding(OutlineTexts.More),
                PhoneBars.FreeFor(ReservedFor.Undo),
                PhoneBars.FreeFor(ReservedFor.Search),
                PhoneBars.Holding(OutlineTexts.AddHere)));
    }

    [Scenario]
    public void D_200_D_54_The_editing_toolbar_keeps_nine_equal_slots_then_Done_in_the_order_of_D_54()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here"
            .x(async () => await phone.TapControlAsync(OutlineTexts.AddHere));

        "Then the editing toolbar shows nine equal slots, free for text undo and redo, outdent, indent, move up, move down, free for note and tag and an empty slot, then Done on its own"
            .x(async () => await phone.Bars.BarShouldShowEqualSlotsThenEndButtonAsync(
                TestIds.EditingToolbar,
                PhoneBars.FreeFor(ReservedFor.TextUndo),
                PhoneBars.FreeFor(ReservedFor.TextRedo),
                PhoneBars.Holding(OutlineTexts.Outdent),
                PhoneBars.Holding(OutlineTexts.Indent),
                PhoneBars.Holding(OutlineTexts.MoveUp),
                PhoneBars.Holding(OutlineTexts.MoveDown),
                PhoneBars.FreeFor(ReservedFor.Note),
                PhoneBars.FreeFor(ReservedFor.Tag),
                PhoneBars.EmptySlot,
                PhoneBars.Holding(OutlineTexts.Done)));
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
            .x(async () => await phone.Bars.ButtonsShouldBeAtLeastAsync(TestIds.EditingToolbar, Accessibility.SmallestTarget));
    }

    [Scenario]
    public void D_200_On_a_narrow_phone_the_bottom_bar_is_one_touch_target_high() =>
        this.BottomBarIsOneTouchTargetHigh(Devices.NarrowPhone, Tokens.TouchTarget);

    [Scenario]
    public void D_200_On_a_narrow_phone_the_editing_toolbar_is_one_touch_target_high() =>
        this.EditingToolbarIsOneTouchTargetHigh(Devices.NarrowPhone, Tokens.TouchTarget);

    [Scenario]
    public void D_200_On_a_tablet_the_bottom_bar_is_one_touch_target_high() =>
        this.BottomBarIsOneTouchTargetHigh(Devices.TabletInLandscape, Tokens.TouchTarget);

    [Scenario]
    public void D_200_On_a_tablet_the_editing_toolbar_is_one_touch_target_high() =>
        this.EditingToolbarIsOneTouchTargetHigh(Devices.TabletInLandscape, Tokens.TouchTarget);

    [Scenario]
    public void D_200_On_a_phone_in_landscape_the_bottom_bar_is_one_compact_touch_target_high() =>
        this.BottomBarIsOneTouchTargetHigh(Devices.NarrowPhoneInLandscape, Tokens.TouchTargetCompact);

    [Scenario]
    public void D_200_On_a_phone_in_landscape_the_editing_toolbar_is_one_compact_touch_target_high() =>
        this.EditingToolbarIsOneTouchTargetHigh(Devices.NarrowPhoneInLandscape, Tokens.TouchTargetCompact);

    [Scenario]
    public void D_200_On_a_narrow_phone_Add_here_and_Done_stay_at_the_thumbs_end() =>
        this.EndButtonsStayAtTheThumbsEnd(Devices.NarrowPhone, Locales.English);

    [Scenario]
    public void D_200_On_a_narrow_phone_in_German_Add_here_and_Done_stay_at_the_thumbs_end() =>
        this.EndButtonsStayAtTheThumbsEnd(Devices.NarrowPhone, Locales.German);

    [Scenario]
    public void D_200_On_a_phone_in_landscape_Add_here_and_Done_stay_at_the_thumbs_end() =>
        this.EndButtonsStayAtTheThumbsEnd(Devices.NarrowPhoneInLandscape, Locales.English);

    [Scenario]
    public void D_200_On_a_phone_in_landscape_in_German_Add_here_and_Done_stay_at_the_thumbs_end() =>
        this.EndButtonsStayAtTheThumbsEnd(Devices.NarrowPhoneInLandscape, Locales.German);

    [Scenario]
    public void D_200_On_a_tablet_Add_here_and_Done_stay_at_the_thumbs_end() =>
        this.EndButtonsStayAtTheThumbsEnd(Devices.TabletInLandscape, Locales.English);

    [Scenario]
    public void D_200_On_a_tablet_in_German_Add_here_and_Done_stay_at_the_thumbs_end() =>
        this.EndButtonsStayAtTheThumbsEnd(Devices.TabletInLandscape, Locales.German);

    [Scenario]
    public void D_200_On_a_narrow_phone_in_German_the_plus_of_Add_here_stays_large() =>
        this.PlusOfAddHereStaysLarge(Devices.NarrowPhone);

    [Scenario]
    public void D_200_On_a_phone_in_landscape_in_German_the_plus_of_Add_here_stays_large() =>
        this.PlusOfAddHereStaysLarge(Devices.NarrowPhoneInLandscape);

    [Scenario]
    public void D_200_On_a_412_pixel_phone_in_German_with_text_at_115_percent_the_label_of_Add_here_stays_on_one_line() =>
        this.LabelOfAddHereStaysOnOneLine(Devices.WidePhone, 115);

    [Scenario]
    public void D_200_On_a_412_pixel_phone_in_German_with_text_at_130_percent_the_label_of_Add_here_stays_on_one_line() =>
        this.LabelOfAddHereStaysOnOneLine(Devices.WidePhone, 130);

    [Scenario]
    public void D_200_On_a_360_pixel_phone_in_German_with_text_at_115_percent_the_label_of_Add_here_stays_on_one_line() =>
        this.LabelOfAddHereStaysOnOneLine(Devices.NarrowPhone, 115);

    [Scenario]
    public void D_200_On_a_360_pixel_phone_in_German_with_text_at_130_percent_the_label_of_Add_here_stays_on_one_line() =>
        this.LabelOfAddHereStaysOnOneLine(Devices.NarrowPhone, 130);

    [Scenario]
    public void D_200_On_a_412_pixel_phone_in_German_with_text_at_130_percent_the_plus_of_Add_here_is_an_icon_of_its_token_size() =>
        this.PlusOfAddHereIsAnIcon(Devices.WidePhone, 130);

    [Scenario]
    public void D_200_On_a_360_pixel_phone_in_German_with_text_at_130_percent_the_plus_of_Add_here_is_an_icon_of_its_token_size() =>
        this.PlusOfAddHereIsAnIcon(Devices.NarrowPhone, 130);

    [Scenario]
    public void D_200_On_a_360_pixel_phone_in_English_every_bar_icon_has_one_size_and_line_weight() =>
        this.EveryBarIconHasOneSizeAndLineWeight(Devices.NarrowPhone, Locales.English);

    [Scenario]
    public void D_200_On_a_360_pixel_phone_in_German_every_bar_icon_has_one_size_and_line_weight() =>
        this.EveryBarIconHasOneSizeAndLineWeight(Devices.NarrowPhone, Locales.German);

    [Scenario]
    public void D_200_On_a_412_pixel_phone_in_English_every_bar_icon_has_one_size_and_line_weight() =>
        this.EveryBarIconHasOneSizeAndLineWeight(Devices.WidePhone, Locales.English);

    [Scenario]
    public void D_200_On_a_412_pixel_phone_in_German_every_bar_icon_has_one_size_and_line_weight() =>
        this.EveryBarIconHasOneSizeAndLineWeight(Devices.WidePhone, Locales.German);

    [Scenario]
    public void D_200_On_a_tablet_in_English_every_bar_icon_has_one_size_and_line_weight() =>
        this.EveryBarIconHasOneSizeAndLineWeight(Devices.TabletInLandscape, Locales.English);

    [Scenario]
    public void D_200_On_a_tablet_in_German_every_bar_icon_has_one_size_and_line_weight() =>
        this.EveryBarIconHasOneSizeAndLineWeight(Devices.TabletInLandscape, Locales.German);

    [Scenario]
    public void D_200_On_a_320_pixel_phone_in_English_with_text_at_100_percent_both_bars_reflow_without_scrolling() =>
        this.BothBarsReflowWithoutScrolling(Locales.English, 100);

    [Scenario]
    public void D_200_On_a_320_pixel_phone_in_English_with_text_at_130_percent_both_bars_reflow_without_scrolling() =>
        this.BothBarsReflowWithoutScrolling(Locales.English, 130);

    [Scenario]
    public void D_200_On_a_320_pixel_phone_in_German_with_text_at_100_percent_both_bars_reflow_without_scrolling() =>
        this.BothBarsReflowWithoutScrolling(Locales.German, 100);

    [Scenario]
    public void D_200_On_a_320_pixel_phone_in_German_with_text_at_130_percent_both_bars_reflow_without_scrolling() =>
        this.BothBarsReflowWithoutScrolling(Locales.German, 130);

    private void BothBarsReflowWithoutScrolling(string locale, int textSizePercent)
    {
        Phone phone = default!;

        $"Given the app open on a phone 320 pixels wide set to '{locale}' with the text at {textSizePercent} percent"
            .x(async () => phone = await Phone.OpenOnAsync(browser, Devices.SmallestPhone, locale, PageSettings.WithTextSize(textSizePercent)))
            .Teardown(async () => await phone.CloseAsync());

        "Then neither the page nor the bottom bar scrolls sideways"
            .x(async () => await phone.Bars.BarShouldFitWithoutScrollingAsync(TestIds.BottomBar));

        "And the label of Add here stays on one line, whole inside its button and the bottom bar"
            .x(async () => await phone.Bars.AddHereLabelShouldStayOnOneLineAndWholeAsync());

        "And every button of the bottom bar is at least 24 by 24 pixels"
            .x(async () => await phone.Bars.ButtonsShouldBeAtLeastAsync(TestIds.BottomBar, Accessibility.SmallestTarget));

        "When the user taps Add here"
            .x(async () => await phone.TapControlAsync(OutlineTexts.AddHere));

        "Then neither the page nor the editing toolbar scrolls sideways"
            .x(async () => await phone.Bars.BarShouldFitWithoutScrollingAsync(TestIds.EditingToolbar));

        "And every button of the editing toolbar is at least 24 by 24 pixels"
            .x(async () => await phone.Bars.ButtonsShouldBeAtLeastAsync(TestIds.EditingToolbar, Accessibility.SmallestTarget));
    }

    [Scenario]
    public void D_200_On_a_phone_in_light_mode_the_toolbar_icons_take_the_muted_text_colour_at_3_to_1_against_the_bar() =>
        this.ToolbarIconsAreMuted(Look.PhoneLight);

    [Scenario]
    public void D_200_On_a_phone_in_dark_mode_the_toolbar_icons_take_the_muted_text_colour_at_3_to_1_against_the_bar() =>
        this.ToolbarIconsAreMuted(Look.PhoneDark);

    private void ToolbarIconsAreMuted(Look look)
    {
        Phone phone = default!;

        $"Given the app open in the look '{look.Name}'"
            .x(async () => phone = await Phone.OpenAsync(browser, look))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here"
            .x(async () => await phone.TapControlAsync(OutlineTexts.AddHere));

        "Then every icon of the editing toolbar, Done included, is drawn in the muted text colour, at least 3 to 1 against the bar"
            .x(async () => await phone.Bars.EveryBarIconShouldBeDrawnInAsync(TestIds.EditingToolbar, Tokens.TextMuted));

        "And every icon of the editing toolbar keeps the size and line weight of the plus of Add here"
            .x(async () => await phone.Bars.EveryBarIconShouldMatchThePlusAsync(TestIds.EditingToolbar));
    }

    private void EveryBarIconHasOneSizeAndLineWeight(string device, string locale)
    {
        Phone phone = default!;

        $"Given the app open on the device '{device}' set to '{locale}'"
            .x(async () => phone = await Phone.OpenOnAsync(browser, device, locale))
            .Teardown(async () => await phone.CloseAsync());

        "Then the plus of Add here is an icon of the large symbol size, its lines as thick as the stem of the title text"
            .x(async () => await phone.Bars.EveryBarIconShouldMatchThePlusAsync(TestIds.BottomBar));

        "When the user taps Add here"
            .x(async () => await phone.TapControlAsync(OutlineTexts.AddHere));

        "Then every button of the editing toolbar shows an icon of the same size, its lines as thick as the stem of the title text, centred on one line"
            .x(async () => await phone.Bars.EveryBarIconShouldMatchThePlusAsync(TestIds.EditingToolbar));
    }

    private void LabelOfAddHereStaysOnOneLine(string device, int textSizePercent)
    {
        Phone phone = default!;

        $"When the app starts on the phone '{device}' set to German with the text at {textSizePercent} percent"
            .x(async () => phone = await Phone.OpenOnAsync(browser, device, Locales.German, PageSettings.WithTextSize(textSizePercent)))
            .Teardown(async () => await phone.CloseAsync());

        "Then the label of Add here stays on one line, whole inside its button and the bottom bar"
            .x(async () => await phone.Bars.AddHereLabelShouldStayOnOneLineAndWholeAsync());
    }

    private void PlusOfAddHereIsAnIcon(string device, int textSizePercent)
    {
        Phone phone = default!;

        $"When the app starts on the phone '{device}' set to German with the text at {textSizePercent} percent"
            .x(async () => phone = await Phone.OpenOnAsync(browser, device, Locales.German, PageSettings.WithTextSize(textSizePercent)))
            .Teardown(async () => await phone.CloseAsync());

        "Then the plus of Add here is drawn as an icon at least as large as the large symbol size, with lines as thick as the stem of the title text, inside its button"
            .x(async () => await phone.Bars.AddHereIconShouldBeAnIconOfItsTokenSizeAsync());
    }

    private void BottomBarIsOneTouchTargetHigh(string device, string touchTargetToken)
    {
        Phone phone = default!;

        $"When the app starts on the device '{device}'"
            .x(async () => phone = await Phone.OpenOnAsync(browser, device, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        $"Then the bottom bar is no higher than one touch target ('{touchTargetToken}') and its divider line"
            .x(async () => await phone.Bars.BarShouldBeOneTouchTargetHighAsync(TestIds.BottomBar, touchTargetToken));

        "And its buttons are still at least 24 by 24 pixels"
            .x(async () => await phone.Bars.ButtonsShouldBeAtLeastAsync(TestIds.BottomBar, Accessibility.SmallestTarget));
    }

    private void EditingToolbarIsOneTouchTargetHigh(string device, string touchTargetToken)
    {
        Phone phone = default!;

        $"Given the app open on the device '{device}'"
            .x(async () => phone = await Phone.OpenOnAsync(browser, device, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here"
            .x(async () => await phone.TapControlAsync(OutlineTexts.AddHere));

        $"Then the editing toolbar is no higher than one touch target ('{touchTargetToken}') and its divider line"
            .x(async () => await phone.Bars.BarShouldBeOneTouchTargetHighAsync(TestIds.EditingToolbar, touchTargetToken));

        "And its buttons are still at least 24 by 24 pixels"
            .x(async () => await phone.Bars.ButtonsShouldBeAtLeastAsync(TestIds.EditingToolbar, Accessibility.SmallestTarget));
    }

    private void EndButtonsStayAtTheThumbsEnd(string device, string locale)
    {
        Phone phone = default!;

        $"Given the app open on the device '{device}' set to '{locale}'"
            .x(async () => phone = await Phone.OpenOnAsync(browser, device, locale))
            .Teardown(async () => await phone.CloseAsync());

        "Then Add here sits whole at the thumb's end of the bottom bar"
            .x(async () => await phone.Bars.EndButtonShouldSitWholeAtTheThumbsEndAsync(TestIds.BottomBar));

        "When the user taps Add here"
            .x(async () => await phone.TapControlAsync(OutlineTexts.AddHere));

        "Then Done sits whole at the thumb's end of the editing toolbar"
            .x(async () => await phone.Bars.EndButtonShouldSitWholeAtTheThumbsEndAsync(TestIds.EditingToolbar));
    }

    private void PlusOfAddHereStaysLarge(string device)
    {
        Phone phone = default!;

        $"When the app starts on the device '{device}' set to German"
            .x(async () => phone = await Phone.OpenOnAsync(browser, device, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then the plus of Add here is at least the large symbol size and fully inside its button"
            .x(async () => await phone.Bars.AddHereIconShouldBeAtLeastItsTokenSizeAsync());
    }
}
