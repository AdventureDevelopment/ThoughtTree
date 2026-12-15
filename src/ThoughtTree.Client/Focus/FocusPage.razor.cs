using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Focus;

public sealed partial class FocusPage : IAsyncDisposable
{
    private ElementReference backButton;
    private ElementReference titleInput;
    private ElementReference noteInput;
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

    [Inject]
    private IPageVisibility Visibility { get; set; } = default!;

    private bool HasNote => !this.View.Note.IsEmpty();

    private string WritingNoteMark => this.View.Writing switch
    {
        Writing.Note => Aria.True,
        Writing.Title or Writing.Nothing => Aria.False,
    };

    private string? EditorHidden => this.View.Writing switch
    {
        Writing.Note => null,
        Writing.Title or Writing.Nothing => Aria.True,
    };

    private NoteEditorTexts EditorTexts => new(this.Texts[OutlineTexts.Note], this.Texts[OutlineTexts.WriteANote], this.Texts[OutlineTexts.Picture]);

    public async ValueTask DisposeAsync()
    {
        this.Formatting.StopWriting();
        await this.Visibility.UnwatchAsync();
        await this.Editor.UnmountAsync();
    }

    private bool WritesTheNote => this.View is { Paste: PasteQuestion.NotAsked, Writing: Writing.Note };

    private bool AsksAboutPaste => this.View.Paste is PasteQuestion.Asked;

    private string PasteQuestionTitle => this.Texts[OutlineTexts.HeadingsInPaste, this.View.HeadingsInPaste.Value];

    private string PasteQuestionText => this.Texts[OutlineTexts.HeadingsBecomeThoughts, this.View.Title.Text];

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await this.Visibility.WatchAsync(this.OnPageVisibilityChanged);
        }

        await this.Editor.ShowAsync(new NoteEditorPlace(this.noteInput, this.noteReader, this.View.Key, this.EditorTexts), () => this.View.Note);
        switch (this.KeyboardHolder())
        {
            case { } editor when this.WritesTheNote:
                await this.Keyboard.KeepInsideAsync(editor);
                break;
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

    private Task OnPageVisibilityChanged(PageVisibility visibility) => visibility switch
    {
        PageVisibility.Hidden => this.InvokeAsync(() => this.Act(this.Screen.LeavePage)),
        PageVisibility.Visible => this.InvokeAsync(this.ReturnToPage),
    };

    private async Task ReturnToPage()
    {
        var wroteTheNote = this.WritesTheNote;
        var keyboard = await this.Editor.ReopenKeyboardAsync();
        await this.Act(() => this.Screen.ReturnToPage(keyboard));
        if (wroteTheNote && !this.WritesTheNote)
        {
            await this.Keyboard.MoveWithoutRingAsync(this.backButton);
        }
    }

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
