using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Focus;

public sealed partial class FocusPage : IAsyncDisposable
{
    private ElementReference backButton;
    private ElementReference focusContent;
    private ElementReference noteEditor;
    private ElementReference noteReader;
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

    [Inject]
    private NoteFormatting Formatting { get; set; } = default!;

    [Inject]
    private INoteEditorView Editor { get; set; } = default!;

    private bool HasNote => !this.View.Note.IsEmpty();

    private WritingLook Look => WritingLook.Of(this.View.Writing);

    private KeyboardHold TitleHold => this.View is { Paste: PasteQuestion.NotAsked, Writing: Writing.Title } ? KeyboardHold.Held : KeyboardHold.Free;

    private NoteEditorTexts EditorTexts => new(this.Texts[OutlineTexts.Note], this.Texts[OutlineTexts.WriteANote], this.Texts[OutlineTexts.Picture]);

    private bool AsksAboutPaste => this.View.Paste is PasteQuestion.Asked;

    private string PasteQuestionTitle => this.Texts[OutlineTexts.HeadingsInPaste, this.View.HeadingsInPaste.Value];

    private string PasteQuestionText => this.Texts[OutlineTexts.HeadingsBecomeThoughts, this.PlainTitle];

    private string PlainTitle => this.View.Title.WithoutMarkers().Text;

    public async ValueTask DisposeAsync()
    {
        this.Formatting.StopWriting();
        await this.Editor.UnmountAsync();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await this.Editor.ShowAsync(new NoteEditorPlace(this.noteEditor, this.noteReader, this.View.Key, this.EditorTexts), () => this.View.Note);
        await this.KeepKeyboardAsync();
    }

    private static Task OnEscape(KeyboardEventArgs pressed, Func<Task> escape) => PressedKeys.Focus(pressed) switch
    {
        FocusKey.Escape => escape(),
        FocusKey.Other => Task.CompletedTask,
    };

    private Task KeepKeyboardAsync() => (this.View.Paste, this.View.Writing) switch
    {
        (PasteQuestion.Asked, _) => this.Keyboard.KeepOnAsync(this.turnButton),
        (PasteQuestion.NotAsked, Writing.Note) => this.Keyboard.KeepInsideAsync(this.noteEditor),
        (PasteQuestion.NotAsked, Writing.Title) => this.Keyboard.KeepInsideAsync(this.focusContent),
        (PasteQuestion.NotAsked, Writing.Nothing) => this.Keyboard.LeaveOntoAsync(this.backButton, this.focusContent, this.noteEditor),
    };

    private Task Act(Action action) => this.OnAction.InvokeAsync(action);

    private Task StartWritingTitle() => this.Act(() => this.Screen.StartWriting(Writing.Title));

    private Task LeaveTitle() => this.Act(() => this.Screen.LeaveWriting(Writing.Title));

    private Task OnNoteEdited(NoteEditEventArgs edited) => this.Act(() => edited.ApplyTo(this.Screen, this.Formatting, this.Editor));

    private Task OnNoteCommand(NoteCommandEventArgs command) => this.ApplyFormat(command.Command);

    private Task ApplyFormat(FormattingCommand command) => this.Formatting.ApplyAsync(command, this.View.Note);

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
