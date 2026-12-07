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
    private ElementReference headingInput;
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

    private bool AsksAboutPaste => this.Page.Paste is PasteQuestion.Asked;

    private string HeadingsInPaste => this.Texts[OutlineTexts.HeadingsInPaste, this.Page.HeadingsInPaste.Value];

    private string HeadingsBecomeThoughts => this.Texts[OutlineTexts.HeadingsBecomeThoughts, this.Page.Heading.Text];

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        switch (this.KeyboardHolder())
        {
            case { } holder:
                await this.keyboardFocus.KeepOnAsync(holder);
                break;
            case null when this.keyboardFocus.Released() is { } formerField:
                await this.Browser.LeaveFieldAsync(formerField);
                break;
            case null:
                break;
        }
    }

    private ElementReference? KeyboardHolder() => (this.Page.Paste, this.Page.Writing) switch
    {
        (PasteQuestion.Asked, _) => this.turnButton,
        (PasteQuestion.NotAsked, Writing.Note) => this.noteInput,
        (PasteQuestion.NotAsked, Writing.Heading) => this.headingInput,
        (PasteQuestion.NotAsked, Writing.Nothing) => null,
    };

    private Task Act(Action action) => this.OnAction.InvokeAsync(action);

    private Task StartWritingHeading() => this.Act(() => this.Screen.StartWriting(Writing.Heading));

    private Task StartWritingNote() => this.Act(() => this.Screen.StartWriting(Writing.Note));

    private Task LeaveHeading() => this.Act(() => this.Screen.LeaveWriting(Writing.Heading));

    private Task LeaveNote() => this.Act(() => this.Screen.LeaveWriting(Writing.Note));

    private Task OnHeadingTyped(ChangeEventArgs typed) => this.Act(() => this.Screen.WriteHeading(new TitleText(typed.Value?.ToString() ?? "")));

    private Task OnNoteTyped(ChangeEventArgs typed) => this.Act(() => this.Screen.WriteNote(new NoteText(typed.Value?.ToString() ?? "")));

    private Task OnPaste() => this.Act(this.Screen.PasteIntoNote);

    private Task TurnHeadingsIntoThoughts() => this.Answer(this.Screen.TurnHeadingsIntoThoughts);

    private Task KeepAsOneNote() => this.Answer(this.Screen.KeepAsOneNote);

    private async Task Answer(Action answer)
    {
        this.keyboardFocus.Release();
        await this.Act(answer);
    }

    private async Task OnHeadingKey(KeyboardEventArgs pressed)
    {
        if (PressedKeys.Editing(pressed) is EditingKey.Escape)
        {
            await this.Act(this.Screen.CancelHeading);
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
