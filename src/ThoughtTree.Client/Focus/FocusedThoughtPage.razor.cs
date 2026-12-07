using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Focus;

public sealed partial class FocusedThoughtPage
{
    private readonly KeyboardFocus keyboardFocus = new();
    private ElementReference backButton;
    private ElementReference titleInput;
    private ElementReference noteInput;
    private ElementReference turnButton;

    [Parameter]
    [EditorRequired]
    public FocusPage Page { get; set; } = default!;

    [Parameter]
    [EditorRequired]
    public EventCallback<Action> OnAction { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnFocusSelected { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnBack { get; set; }

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IBrowserPage Browser { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private bool IsWriting => this.Page.Writing is Writing.Title or Writing.Note;

    private bool AsksAboutPaste => this.Page.Paste is PasteQuestion.Asked;

    private string HeadingsInPaste => this.Texts[OutlineTexts.HeadingsInPaste, this.Page.HeadingsInPaste.Value];

    private string HeadingsBecomeThoughts => this.Texts[OutlineTexts.HeadingsBecomeThoughts, this.Page.Title.Text];

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        switch (this.KeyboardHolder())
        {
            case { } holder:
                await this.keyboardFocus.KeepOnAsync(holder);
                break;
            case null:
                this.keyboardFocus.Release();
                break;
        }
    }

    private ElementReference? KeyboardHolder() => (this.Page.Paste, this.Page.Writing) switch
    {
        (PasteQuestion.Asked, _) => this.turnButton,
        (PasteQuestion.NotAsked, Writing.Note) => this.noteInput,
        (PasteQuestion.NotAsked, Writing.Title) => this.titleInput,
        (PasteQuestion.NotAsked, Writing.Nothing) => null,
    };

    private Task Act(Action action) => this.OnAction.InvokeAsync(action);

    private Task StartWritingTitle() => this.Act(() => this.Screen.StartWriting(Writing.Title));

    private Task StartWritingNote() => this.Act(() => this.Screen.StartWriting(Writing.Note));

    private Task LeaveTitle() => this.Act(() => this.Screen.LeaveWriting(Writing.Title));

    private Task LeaveNote() => this.Act(() => this.Screen.LeaveWriting(Writing.Note));

    private async Task OnTitleTyped(ChangeEventArgs typed)
    {
        await this.Act(() => this.Screen.WriteTitle(new TitleText(typed.Value?.ToString() ?? "")));
        if (this.Screen.Mode is ScreenMode.Browsing)
        {
            await KeyboardFocus.MoveToAsync(this.backButton);
        }
    }

    private Task OnNoteTyped(ChangeEventArgs typed) => this.Act(() => this.Screen.WriteNote(new NoteText(typed.Value?.ToString() ?? "")));

    private Task OnPaste() => this.Act(this.Screen.PasteIntoNote);

    private Task TurnHeadingsIntoThoughts() => this.Answer(this.Screen.TurnHeadingsIntoItems);

    private Task KeepAsOneNote() => this.Answer(this.Screen.KeepAsOneNote);

    private async Task Answer(Action answer)
    {
        this.keyboardFocus.Release();
        await this.Act(answer);
    }

    private async Task OnTitleKey(KeyboardEventArgs pressed)
    {
        if (PressedKeys.Editing(pressed) is EditingKey.Escape)
        {
            await this.Act(this.Screen.CancelTitle);
            await KeyboardFocus.MoveToAsync(this.backButton);
        }
    }

    private async Task OnNoteKey(KeyboardEventArgs pressed)
    {
        if (PressedKeys.Editing(pressed) is EditingKey.Escape)
        {
            await this.Act(this.Screen.Done);
            await KeyboardFocus.MoveToAsync(this.backButton);
        }
    }

    private async Task EndWriting()
    {
        await this.Act(this.Screen.Done);
        await KeyboardFocus.MoveWithoutRingAsync(this.Browser, this.backButton);
    }

    private async Task OnPageKey(KeyboardEventArgs pressed)
    {
        if (PressedKeys.Editing(pressed) is EditingKey.Escape)
        {
            await this.OnBack.InvokeAsync();
        }
    }

    private async Task OnSheetKey(KeyboardEventArgs pressed)
    {
        if (PressedKeys.Editing(pressed) is EditingKey.Escape)
        {
            await this.KeepAsOneNote();
        }
    }
}
