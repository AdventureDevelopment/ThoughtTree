using LambdaTale;
using ThoughtTree.Client.Diagnostics;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class AppLogScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_205_The_keyboard_opens_the_log_from_More_and_Escape_closes_it()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given the app open on a phone"
            .x(async () => log = new PhoneAppLog(phone = await Phone.OpenAsync(browser)))
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens More and presses the up arrow and Enter"
            .x(async () =>
            {
                await phone.More.TapMoreAsync();
                await phone.PressAsync("ArrowUp");
                await phone.PressAsync("Enter");
            });

        "Then the sheet has the keyboard and shows the log off"
            .x(async () =>
            {
                await log.ShouldHaveTheKeyboardAsync();
                await log.ShouldBeOffAsync();
            });

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then the sheet is closed"
            .x(async () => await log.ShouldBeGoneAsync());
    }

    [Scenario]
    public void D_205_Taps_are_logged_with_the_test_id_and_the_row_of_the_part()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given a phone with 'Ideas' and its child 'Draft' alone in the tree, and the log switched on"
            .x(async () =>
            {
                log = new PhoneAppLog(phone = await Phone.OpenWithTreeAsync(browser, "Ideas\n  Draft"));
                await log.SwitchOnAndCloseAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user collapses 'Ideas' and opens the log"
            .x(async () =>
            {
                await phone.Marks.TapArrowOfAsync("Ideas");
                await log.OpenAsync();
            });

        "Then the log has the tap, what it did and how many rows are shown"
            .x(async () =>
            {
                await log.ShouldHoldLinesLikeAsync(@"user\.toggle by=tap on=mark-arrow row=\d+");
                await log.ShouldHoldAsync("app.collapsed items=1");
                await log.ShouldHoldAsync("app.finished");
                await log.ShouldHoldAsync("app.drawn rows=2");
            });
    }

    [Scenario]
    public void D_205_A_tap_on_an_empty_place_is_logged_as_without_effect()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given a preview open on a phone"
            .x(async () => log = new PhoneAppLog(phone = await Phone.OpenInAPreviewAsync(browser)))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the tree's name and opens the log"
            .x(async () =>
            {
                await phone.TapTheTreeNameAsync();
                await log.OpenAsync();
            });

        "Then the log says that nothing took the tap"
            .x(async () => await log.ShouldHoldAsync("user.tap-without-effect by=tap on=tree-name"));
    }

    [Scenario]
    public void D_205_The_app_s_own_jump_is_not_logged_as_a_scroll_of_the_user()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given a preview at the end of the outline, where the wheel moved nothing before Collapse all moved the outline to its start"
            .x(async () =>
            {
                log = new PhoneAppLog(phone = await Phone.OpenInAPreviewAsync(browser));
                await phone.ScrollTheOutlineToTheEndAsync();
                await phone.TurnTheWheelDownAsync();
                await phone.More.TapMoreAsync();
                await phone.More.ChooseInMoreAsync(OutlineTexts.CollapseAll);
                await phone.LetScrollingEndAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then it has no scroll of the user"
            .x(async () =>
            {
                await log.ShouldHoldAsync("user.choose by=tap on=collapse-all");
                await log.ShouldNotHoldAsync("user.scroll");
            });
    }

    [Scenario]
    public void D_205_The_app_s_own_click_that_opens_the_picker_is_not_logged_as_the_user_s()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given a preview in which the user chose a file twice"
            .x(async () =>
            {
                log = new PhoneAppLog(phone = await Phone.OpenInAPreviewAsync(browser));
                var import = new PhoneImport(phone);
                await import.ChooseFileForAsync("Tutorial", "first.md", "# First");
                await phone.PressAsync("Escape");
                await import.ChooseFileForAsync("Tutorial", "second.md", "# Second");
                await phone.PressAsync("Escape");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then no line names an unknown part"
            .x(async () =>
            {
                await log.ShouldHoldAsync("import.choose.start");
                await log.ShouldNotHoldAsync("on=unknown");
            });
    }

    [Scenario]
    public void D_205_Typing_leaves_one_line_and_nothing_of_the_text()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given a preview open on a phone"
            .x(async () => log = new PhoneAppLog(phone = await Phone.OpenInAPreviewAsync(browser)))
            .Teardown(async () => await phone.CloseAsync());

        "When the user writes 'Marmalade' and opens the log"
            .x(async () =>
            {
                await phone.WriteAsync("Marmalade");
                await log.OpenAsync();
            });

        "Then the log has one line for the writing"
            .x(async () => await log.ShouldHoldLinesLikeAsync(@"user\.edit by=(key|touch) on=item-title lasted=[\d.]+s"));

        "And nothing of what was written"
            .x(async () => await log.ShouldNotHoldAsync("marmalade"));
    }

    [Scenario]
    public void D_205_After_a_reload_the_log_shows_what_was_before()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given a preview in which the user opened and closed More"
            .x(async () =>
            {
                log = new PhoneAppLog(phone = await Phone.OpenInAPreviewAsync(browser));
                await log.OpenAsync();
                await log.CloseAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user reloads the page and opens the log"
            .x(async () =>
            {
                await phone.ReloadAsync();
                await log.OpenAsync();
            });

        "Then the lines before the reload are there, and the new loading knows that the page was closed"
            .x(async () => await log.ShouldHoldLinesLikeAsync(@"app\.opened previous=none[\s\S]+user\.close-sheet[\s\S]+app\.closed\n\n0\.000 app\.opened previous=closed"));
    }

    [Scenario]
    public void D_205_The_log_shows_what_the_opening_of_the_page_consisted_of()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given a preview"
            .x(async () => log = new PhoneAppLog(phone = await Phone.OpenInAPreviewAsync(browser)))
            .Teardown(async () => await phone.CloseAsync());

        "When the user reloads the page and opens the log"
            .x(async () =>
            {
                await phone.ReloadAsync();
                await log.OpenAsync();
            });

        "Then it has the first answer, the files, the start of the app and the first picture with the tree"
            .x(async () =>
            {
                await log.ShouldHoldLinesLikeAsync(@"\n\n0\.000 app\.opened[\s\S]+\n\d+\.\d{3} app\.first-answer\n\d+\.\d{3} app\.files-fetched from=(network|cache|both)\n");
                await log.ShouldHoldLinesLikeAsync(@"\n\n0\.000 app\.opened[\s\S]+\n\d+\.\d{3} app\.started\n");
                await log.ShouldHoldLinesLikeAsync(@"\n\n0\.000 app\.opened[\s\S]+\n\d+\.\d{3} app\.tree-shown rows=\d+\n");
            });
    }

    [Scenario]
    public void D_205_Copy_takes_the_text_as_the_user_changed_it()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given the log of a preview open, with its text changed to 'only this'"
            .x(async () =>
            {
                log = new PhoneAppLog(phone = await Phone.OpenInAPreviewAsync(browser));
                await log.OpenAsync();
                await log.ReplaceTheTextAsync("only this");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Copy"
            .x(async () => await log.CopyAsync());

        "Then the changed text is copied, the sheet is closed, and a message says that nothing was sent"
            .x(async () =>
            {
                await log.ShouldAnnounceTheCopyAsync();
                await log.ShouldBeGoneAsync();
                await log.ShouldHaveCopiedAsync("only this");
            });
    }

    [Scenario]
    public void D_205_Where_the_browser_refuses_the_text_is_selected()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given the log of a preview open"
            .x(async () =>
            {
                log = new PhoneAppLog(phone = await Phone.OpenInAPreviewAsync(browser));
                await log.OpenAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Copy in a browser that refuses the clipboard"
            .x(async () => await log.CopyInABrowserThatRefusesAsync());

        "Then the sheet says so, with the whole text selected"
            .x(async () =>
            {
                await log.ShouldSayAsync(AppLogTexts.CopyRefused);
                await log.ShouldHaveTheTextSelectedAsync();
            });
    }

    [Scenario]
    public void D_205_Where_the_browser_stops_keeping_the_log_one_line_and_the_sheet_say_so()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given a preview in a browser that no longer stores anything"
            .x(async () =>
            {
                log = new PhoneAppLog(phone = await Phone.OpenInAPreviewAsync(browser));
                await log.RefuseTheStorageOnceStoredAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens the log a second time"
            .x(async () =>
            {
                await log.OpenAsync();
                await log.CloseAsync();
                await log.OpenAsync();
            });

        "Then the sheet says that nothing is kept, and the log has one error"
            .x(async () =>
            {
                await log.ShouldSayAsync(AppLogTexts.NotKept);
                await log.ShouldHoldOnceAsync("app.error type=");
            });
    }

    [Scenario]
    public void D_205_Clear_and_Undo_in_the_sheet()
    {
        Phone phone = default!;
        PhoneAppLog log = default!;

        "Given the log of a preview open"
            .x(async () =>
            {
                log = new PhoneAppLog(phone = await Phone.OpenInAPreviewAsync(browser));
                await log.OpenAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Clear log"
            .x(async () => await log.ClearAsync());

        "Then the sheet says that it is cleared, and the lines are gone"
            .x(async () =>
            {
                await log.ShouldSayAsync(AppLogTexts.Cleared);
                await log.ShouldNotHoldAsync("user.open-more");
            });

        "When the user taps Undo"
            .x(async () => await log.UndoAsync());

        "Then the lines are back"
            .x(async () => await log.ShouldHoldAsync("user.open-more"));
    }
}
