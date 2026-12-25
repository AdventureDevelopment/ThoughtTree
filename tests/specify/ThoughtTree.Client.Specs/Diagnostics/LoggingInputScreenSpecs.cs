using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-042")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class LoggingInputScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_205_Taps_are_logged_with_the_test_id_and_the_row_of_the_part()
    {
        PhoneAppLog log = default!;

        "Given a phone with 'Ideas' and its child 'Draft' alone in the tree, the log switched on and 'Ideas' collapsed"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenWithTreeAsync(browser, "Ideas\n  Draft");
                await log.SwitchOnAndCloseAsync();
                await log.Phone.Marks.TapArrowOfAsync("Ideas");
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the log has the tap, what it did and how many rows are shown"
            .x(async () =>
            {
                await log.ShouldHoldLinesLikeAsync(@"user\.item\.toggle by=tap on=mark-arrow row=\d+");
                await log.ShouldHoldAsync("app.item.collapse items=1");
                await log.ShouldHoldAsync("app.page.finish");
                await log.ShouldHoldAsync("app.page.draw rows=2");
            });
    }

    [Scenario]
    public void D_205_A_tap_on_an_empty_place_is_logged_as_without_effect()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user tapped the tree's name"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.Phone.TapTheTreeNameAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the log says that nothing took the tap"
            .x(async () => await log.ShouldHoldAsync("user.page.tap-without-effect by=tap on=tree-name"));
    }

    [Scenario]
    public void D_205_The_app_s_own_jump_is_not_logged_as_a_scroll_of_the_user()
    {
        PhoneAppLog log = default!;

        "Given a preview at the end of the outline, where the wheel moved nothing before Collapse all moved the outline to its start"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.Phone.ScrollTheOutlineToTheEndAsync();
                await log.Phone.TurnTheWheelDownAsync();
                await log.Phone.More.TapMoreAsync();
                await log.Phone.More.ChooseInMoreAsync(OutlineTexts.CollapseAll);
                await log.Phone.LetScrollingEndAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then it has no scroll of the user"
            .x(async () =>
            {
                await log.ShouldHoldAsync("user.outline.collapse-all by=tap on=collapse-all");
                await log.ShouldNotHoldAsync("user.page.scroll");
            });
    }

    [Scenario]
    public void D_205_The_app_s_own_click_that_opens_the_picker_is_not_logged_as_the_user_s()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user chose a file twice"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                var import = new PhoneImport(log.Phone);
                await import.ChooseFileForAsync("Tutorial", "first.md", "# First");
                await log.Phone.PressAsync("Escape");
                await import.ChooseFileForAsync("Tutorial", "second.md", "# Second");
                await log.Phone.PressAsync("Escape");
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then no line names an unknown part"
            .x(async () =>
            {
                await log.ShouldHoldAsync("app.import.choose.start");
                await log.ShouldNotHoldAsync("on=unknown");
            });
    }

    [Scenario]
    public void D_205_Typing_leaves_one_line_and_nothing_of_the_text()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user wrote 'Marmalade'"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.Phone.WriteAsync("Marmalade");
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the log has one line for the writing"
            .x(async () => await log.ShouldHoldLinesLikeAsync(@"user\.page\.write by=(key|touch) on=item-title lasted=[\d.]+s"));

        "And nothing of what was written"
            .x(async () => await log.ShouldNotHoldAsync("marmalade"));
    }

    [Scenario]
    public void D_205_A_tap_that_puts_the_caret_into_a_field_is_the_cause_of_the_writing_and_never_without_effect()
    {
        PhoneAppLog log = default!;

        "Given a preview with Focus on 'Ideas', whose title the user tapped twice and then its note"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft\nReading\nTravel");
                await log.Phone.Focus.FocusOnAsync("Ideas");
                await log.Phone.PressAsync("Escape");
                await log.Phone.Focus.TapFocusTitleAsync();
                await log.Phone.Focus.TapFocusTitleAsync();
                await log.Phone.PressAsync("Escape");
                await log.Phone.Note.TapTheReadNoteAtItsStartAsync();
                await log.Phone.Note.WaitForTheToolbarAsync();
                await log.Phone.PressAsync("Escape");
                await log.Phone.PressAsync("Escape");
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then both have the tap, and no tap is without effect"
            .x(async () =>
            {
                await log.ShouldHoldLinesLikeAsync(@"user\.focus\.write by=tap on=focus-title[\s\S]+user\.focus\.write by=tap on=");
                await log.ShouldNotHoldAsync("tap-without-effect");
            });
    }

    [Scenario]
    public void D_205_A_long_press_and_letting_go_are_the_causes_of_a_drag()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user dragged 'Travel' above 'Reading'"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft\nReading\nTravel");
                await log.Phone.Drag.HoldAsync("Travel");
                await log.Phone.Drag.DragToTopOfAsync("Reading");
                await log.Phone.Drag.LetGoAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the lift has the finger, the drop has the drag, and neither is a tap without effect"
            .x(async () =>
            {
                await log.ShouldHoldLinesLikeAsync(@"user\.item\.lift by=tap on=\S+ row=4[\s\S]+user\.item\.drop by=drag on=\S+ row=4");
                await log.ShouldNotHoldAsync("tap-without-effect");
            });
    }

    [Scenario]
    public void D_205_Escape_is_the_cause_that_ends_a_drag()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user lifted 'Travel' and pressed Escape"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft\nReading\nTravel");
                await log.Phone.Drag.HoldAsync("Travel");
                await log.Phone.PressAsync("Escape");
                await log.Phone.Drag.LetGoAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the cancelling has the key"
            .x(async () => await log.ShouldHoldAsync("user.item.cancel by=key"));
    }

    [Scenario]
    public void D_205_A_held_arrow_key_is_one_line_with_its_number()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user held the down arrow for five rows"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft\nReading\nTravel");
                await log.Phone.SelectAsync("Ideas");
                await log.Phone.HoldAsync("ArrowDown", repeats: 4);
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the log has one line that counts them"
            .x(async () => await log.ShouldHoldLinesLikeAsync(@"user\.outline\.select-below by=key on=\S+( waited=\S+)? count=5"));
    }

    [Scenario]
    public void D_205_A_paste_is_the_cause_of_what_it_brings()
    {
        PhoneAppLog log = default!;

        "Given a preview with a text pasted into the note of 'Ideas'"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft\nReading\nTravel");
                await log.Phone.Focus.FocusOnAsync("Ideas");
                await log.Phone.Note.WaitForTheToolbarAsync();
                await log.Phone.PasteAsync("From elsewhere");
                await log.Phone.PressAsync("Escape");
                await log.Phone.PressAsync("Escape");
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the paste has its cause and the log nothing of the text"
            .x(async () =>
            {
                await log.ShouldHoldAsync("user.note.paste by=paste");
                await log.ShouldNotHoldAsync("elsewhere");
            });
    }

    [Scenario]
    public void D_205_Scrolling_with_the_wheel_is_one_line()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user turned the wheel"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.Phone.TurnTheWheelDownAsync();
                await log.Phone.LetScrollingEndAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the log has the scroll with how long it lasted"
            .x(async () => await log.ShouldHoldLinesLikeAsync(@"user\.page\.scroll by=wheel on=\S+ lasted=\S+s stutter=\S+s"));
    }

    [Scenario]
    public void D_205_After_a_scroll_with_the_finger_nothing_the_app_does_itself_has_the_finger_as_its_cause()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user scrolled with the finger and then went back in the browser"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.Phone.Focus.FocusOnAsync("Tutorial");
                await log.Phone.PressAsync("Escape");
                await log.Phone.Drag.SwipeAndRestTheFingerAsync();
                await log.Phone.GoBackInTheBrowserAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then going back stands without a cause"
            .x(async () => await log.ShouldHoldLinesLikeAsync(@"app\.page\.arrive\n"));
    }

    [Scenario]
    public void D_205_Scrolling_with_the_finger_is_one_line()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user swiped over the outline"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, string.Join('\n', Enumerable.Range(1, 40).Select(number => $"Item {number}")));
                await log.Phone.Drag.SwipeAndRestTheFingerAsync();
                await log.Phone.LetScrollingEndAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the log has the scroll with how long it lasted"
            .x(async () => await log.ShouldHoldLinesLikeAsync(@"user\.page\.scroll by=touch on=\S+ lasted=\S+s stutter=\S+s"));
    }

    [Scenario]
    public void D_205_The_first_tap_after_the_start_has_its_cause()
    {
        PhoneAppLog log = default!;

        "Given a preview, loaded where scripts asked for late come slowly, in which the user tapped a mark as soon as the outline was ready"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft");
                await log.ReloadWhereALateScriptIsSlowAsync();
                await log.Phone.Marks.TapArrowOfAsync("Ideas");
            })
            .Teardown(async () => await log.CloseTheSlowPageAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the tap is the cause of what it did"
            .x(async () => await log.ShouldHoldAsync("user.item.toggle by=tap on=mark-arrow row=1"));
    }

    [Scenario]
    public void D_205_A_tap_on_the_read_note_is_never_without_effect()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user tapped the read note of 'Ideas' five times"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft");
                await log.Phone.Focus.FocusOnAsync("Ideas");
                await log.Phone.PressAsync("Escape");
                for (var tap = 0; tap < 5; tap++)
                {
                    await log.Phone.Note.TapTheReadNoteAtItsStartAsync();
                    await log.Phone.Note.WaitForTheToolbarAsync();
                    await log.Phone.PressAsync("Escape");
                }

                await log.Phone.PressAsync("Escape");
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then each tap is the cause of the writing it started"
            .x(async () =>
            {
                await log.ShouldHoldLinesLikeAsync(@"(user\.focus\.write by=tap on=note-reader[\s\S]+){5}");
                await log.ShouldNotHoldAsync("tap-without-effect");
            });
    }

    [Scenario]
    public void D_205_The_tap_that_opens_Focus_is_the_cause_of_the_writing_also_when_the_editor_comes_late()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user opened Focus on 'Ideas' for the first time and the note editor came slowly"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft");
                await log.ReloadWhereTheNoteEditorIsSlowAsync();
                await log.Phone.Focus.FocusOnAsync("Ideas");
                await log.Phone.Note.ShouldWriteTheNoteAsync("");
                await log.Phone.PressAsync("Escape");
                await log.Phone.PressAsync("Escape");
            })
            .Teardown(async () => await log.CloseTheSlowPageAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the writing has that tap"
            .x(async () => await log.ShouldHoldAsync("user.focus.write by=tap on=open-focus"));
    }

    [Scenario]
    public void D_205_Arriving_after_the_app_s_own_step_back_has_no_cause()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user left Focus with Back, then with Escape"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft");
                await log.Phone.Focus.FocusOnAsync("Ideas");
                await log.Phone.TapControlAsync(OutlineTexts.Back);
                await log.Phone.ShouldShowTheOutlineAsync();
                await log.Phone.Focus.FocusOnAsync("Ideas");
                await log.Phone.PressAsync("Escape");
                await log.Phone.PressAsync("Escape");
                await log.Phone.ShouldShowTheOutlineAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the steps back have their cause and the arrivals have none"
            .x(async () =>
            {
                await log.ShouldHoldLinesLikeAsync(@"user\.focus\.go-back by=tap[\s\S]+app\.page\.arrive\n[\s\S]+user\.focus\.go-back by=key[\s\S]+app\.page\.arrive\n");
                await log.ShouldNotHoldAsync("user.page.arrive");
            });
    }
}
