using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Focus;

public sealed partial class FocusPage
{
    private ElementReference backButton;
    private ElementReference titleInput;
    private ElementReference noteInput;
    private ElementReference turnButton;

    [Parameter]
    [EditorRequired]
    public FocusView View { get; set; } = default!;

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
    private KeyboardFocus Keyboard { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private bool IsWriting => this.Screen.Mode is ScreenMode.Writing;

    private bool AsksAboutPaste => this.View.Paste is PasteQuestion.Asked;

    private string PasteQuestionTitle => this.Texts[OutlineTexts.HeadingsInPaste, this.View.HeadingsInPaste.Value];

    private string PasteQuestionText => this.Texts[OutlineTexts.HeadingsBecomeThoughts, this.View.Title.Text];

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        switch (this.KeyboardHolder())
        {
            case { } holder:
                await this.Keyboard.KeepOnAsync(holder);
                break;
            case null:
                this.Keyboard.Release();
                break;
        }
    }

    private static Task OnEscape(KeyboardEventArgs pressed, Func<Task> escape) => PressedKeys.Focus(pressed) switch
    {
        FocusKey.Escape => escape(),
        FocusKey.Other => Task.CompletedTask,
    };

    private ElementReference? KeyboardHolder() => (this.View.Paste, this.View.Writing) switch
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
        var entry = TitleEntry.Typing;
        await this.Act(() => entry = this.Screen.WriteTitle(new TitleText(typed.Value?.ToString() ?? "")));
        switch (entry)
        {
            case TitleEntry.Confirmed:
                await this.Keyboard.MoveToAsync(this.backButton);
                break;
            case TitleEntry.Typing:
                break;
        }
    }

    private Task OnNoteTyped(ChangeEventArgs typed) => this.Act(() => this.Screen.WriteNote(new NoteText(typed.Value?.ToString() ?? "")));

    private Task OnPaste() => this.Act(this.Screen.PasteIntoNote);

    private Task TurnHeadingsIntoItems() => this.Act(this.Screen.TurnHeadingsIntoItems);

    private Task KeepAsOneNote() => this.Act(this.Screen.KeepAsOneNote);

    private Task OnTitleKey(KeyboardEventArgs pressed) => OnEscape(pressed, this.CancelTitle);

    private Task OnNoteKey(KeyboardEventArgs pressed) => OnEscape(pressed, this.LeaveNoteOntoBack);

    private Task OnPageKey(KeyboardEventArgs pressed) => OnEscape(pressed, this.OnBack.InvokeAsync);

    private Task OnSheetKey(KeyboardEventArgs pressed) => OnEscape(pressed, this.KeepAsOneNote);

    private async Task CancelTitle()
    {
        await this.Act(this.Screen.CancelTitle);
        await this.Keyboard.MoveToAsync(this.backButton);
    }

    private async Task LeaveNoteOntoBack()
    {
        await this.Act(this.Screen.Done);
        await this.Keyboard.MoveToAsync(this.backButton);
    }

    private async Task EndWriting()
    {
        await this.Act(this.Screen.Done);
        await this.Keyboard.MoveWithoutRingAsync(this.backButton);
    }
}
