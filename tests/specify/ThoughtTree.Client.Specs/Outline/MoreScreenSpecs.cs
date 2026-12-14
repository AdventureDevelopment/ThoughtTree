using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class MoreScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_201_D_79_Collapse_all_in_More_leaves_only_the_top_level_lines()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its child 'Draft' after the tutorial"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps More and chooses Collapse all"
            .x(async () =>
            {
                await phone.More.TapMoreAsync();
                await phone.More.ChooseInMoreAsync(OutlineTexts.CollapseAll);
            });

        "Then only the top-level lines show, More is closed, and 'Ideas' shows '+1'"
            .x(async () =>
            {
                await phone.ShouldShowAsync($"- {Texts.TutorialFirstLine}\n- Ideas\n{Texts.InboxLine}");
                await phone.More.ShouldShowMoreClosedAsync();
                await phone.Marks.ShouldShowInsideCountAsync("Ideas", "+1");
            });
    }

    [Scenario]
    public void D_201_D_79_Expand_all_in_More_shows_every_line()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its child 'Draft' after the tutorial, collapsed with Collapse all in More"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft");
                await phone.More.TapMoreAsync();
                await phone.More.ChooseInMoreAsync(OutlineTexts.CollapseAll);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps More and chooses Expand all"
            .x(async () =>
            {
                await phone.More.TapMoreAsync();
                await phone.More.ChooseInMoreAsync(OutlineTexts.ExpandAll);
            });

        "Then every line shows again"
            .x(async () =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - Draft"));
                await phone.Marks.ShouldShowNoInsideCountAsync("Ideas");
            });
    }

    [Scenario]
    public void D_201_More_opens_by_keyboard_the_arrow_keys_move_between_its_entries_and_Escape_closes_it()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user tabs to More and presses Enter"
            .x(async () =>
            {
                await phone.TabToControlAsync(OutlineTexts.More);
                await phone.PressAsync("Enter");
            });

        "Then Collapse all has the focus"
            .x(async () => await phone.More.ShouldFocusMenuEntryAsync(OutlineTexts.CollapseAll));

        "When the user presses the down arrow key"
            .x(async () => await phone.PressAsync("ArrowDown"));

        "Then Expand all has the focus"
            .x(async () => await phone.More.ShouldFocusMenuEntryAsync(OutlineTexts.ExpandAll));

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then More is closed and has the focus again"
            .x(async () =>
            {
                await phone.More.ShouldShowMoreClosedAsync();
                await phone.More.ShouldFocusMoreAsync();
            });
    }

    [Scenario]
    public void D_201_A_tap_outside_More_closes_it()
    {
        Phone phone = default!;

        "Given the app open on a phone with More open"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.More.TapMoreAsync();
                await phone.More.ShouldFocusMenuEntryAsync(OutlineTexts.CollapseAll);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps outside More, on the first line of the tutorial"
            .x(async () => await phone.Marks.TapThroughAsync(Texts.TutorialFirstLine));

        "Then More is closed"
            .x(async () => await phone.More.ShouldShowMoreClosedAsync());
    }

    [Scenario]
    public void D_201_More_opens_in_the_bottom_bar_s_colour_with_a_strong_border()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps More"
            .x(async () => await phone.More.TapMoreAsync());

        "Then its menu has the bottom bar's colour and a border in the strong divider colour"
            .x(async () => await phone.More.ShouldShowMoreInTheBarsColourWithAStrongBorderAsync());
    }

    [Scenario]
    public void D_201_More_opens_floating_above_the_bottom_bar_with_a_gap()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps More"
            .x(async () => await phone.More.TapMoreAsync());

        "Then its menu floats above the bottom bar with a gap between them"
            .x(async () => await phone.More.ShouldShowMoreFloatingAboveTheBarAsync());
    }

    [Scenario]
    public void D_201_More_shows_itself_pressed_while_its_menu_is_open()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps More"
            .x(async () => await phone.More.TapMoreAsync());

        "Then More shows the selection tint and is announced as expanded"
            .x(async () => await phone.More.ShouldShowMorePressedAsync());
    }

    [Scenario]
    public void D_201_More_opens_its_menu_with_a_short_fade()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps More"
            .x(async () => await phone.More.TapMoreAsync());

        "Then its menu opens with a short fade"
            .x(async () => await phone.More.ShouldOpenMoreWithMotionAsync());
    }

    [Scenario]
    public void D_201_More_opens_its_menu_without_motion_when_the_device_asks_for_reduced_motion()
    {
        Phone phone = default!;

        "Given the app open on a phone that asks for reduced motion"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.More.PreferReducedMotionAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps More"
            .x(async () => await phone.More.TapMoreAsync());

        "Then its menu opens without any motion"
            .x(async () => await phone.More.ShouldOpenMoreWithoutMotionAsync());
    }

    [Scenario]
    public void D_201_Each_entry_in_More_is_at_least_one_touch_target_high_with_its_label_at_the_start()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps More"
            .x(async () => await phone.More.TapMoreAsync());

        "Then each entry is at least one touch target high and the labels line up at the start"
            .x(async () => await phone.More.ShouldShowMoreEntriesOneTouchTargetHighWithLabelsAtTheStartAsync());
    }

    [Scenario]
    public void D_201_More_shows_the_closed_and_open_marks_of_the_outline_before_Collapse_all_and_Expand_all()
    {
        Phone phone = default!;

        "Given the app open on a phone with the line 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps More"
            .x(async () => await phone.More.TapMoreAsync());

        "Then each entry shows a mark of the same size as the mark of 'Ideas'"
            .x(async () => await phone.More.ShouldShowMoreEntriesWithMarksLikeTheLineAsync("Ideas"));
    }

    [Scenario]
    public void D_200_D_201_On_a_phone_in_light_mode_the_icon_of_More_takes_the_muted_text_colour_at_3_to_1_against_the_bar() =>
        this.IconOfMoreIsMuted(Look.PhoneLight);

    [Scenario]
    public void D_200_D_201_On_a_phone_in_dark_mode_the_icon_of_More_takes_the_muted_text_colour_at_3_to_1_against_the_bar() =>
        this.IconOfMoreIsMuted(Look.PhoneDark);

    private void IconOfMoreIsMuted(Look look)
    {
        Phone phone = default!;

        $"When the app starts in the look '{look.Name}'"
            .x(async () => phone = await Phone.OpenAsync(browser, look))
            .Teardown(async () => await phone.CloseAsync());

        "Then the icon of More is drawn in the muted text colour, at least 3 to 1 against the bar"
            .x(async () => await phone.Bars.IconOfMoreShouldBeDrawnInAsync(Tokens.TextMuted));
    }
}
