using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed partial class NoteEditor : INoteEditor, INoteEditorView
{
    private const string Import = "import";

    private const string ModulePath = "./js/note-editor.js";

    private const string Mount = "mount";

    private const string Show = "show";

    private const string Change = "change";

    private const string UndoTyping = "undoTyping";

    private const string RedoTyping = "redoTyping";

    private const string Unmount = "unmount";

    private const string ReopenKeyboard = "reopenKeyboard";

    private readonly IJSRuntime javaScript;
    private readonly ILogger<NoteEditor> log;
    private IJSObjectReference? module;
    private ElementReference? host;
    private NodeKey? item;
    private NoteText shown = NoteText.Empty;
    private Task mounting = Task.CompletedTask;

    public NoteEditor(IJSRuntime javaScript, ILogger<NoteEditor> log)
    {
        this.javaScript = javaScript;
        this.log = log;
    }

    public async Task ShowAsync(NoteEditorPlace place, Func<NoteText> currentNote)
    {
        if (this.host?.Id != place.Host.Id || this.item != place.Item)
        {
            this.host = place.Host;
            this.item = place.Item;
            var mounted = currentNote();
            this.shown = mounted;
            var texts = new { label = place.Texts.Label, placeholder = place.Texts.Placeholder, picture = place.Texts.Picture };
            this.mounting = this.CallAsync(Mount, place.Host, place.Reader, mounted.Text, texts);
            await this.mounting;
            return;
        }

        await this.mounting;
        if (currentNote() is var note && note != this.shown)
        {
            this.shown = note;
            await this.CallAsync(Show, place.Host, note.Text);
        }
    }

    public void Typed(NoteText note) => this.shown = note;

    public Task ChangeAsync(EditorChange change) => this.host is { } shownIn
        ? this.CallAsync(Change, shownIn, change.From.Offset, change.To.Offset, change.Inserted.Text, change.Selection.Anchor.Offset, change.Selection.Head.Offset)
        : Task.CompletedTask;

    public Task UndoTypingAsync() => this.host is { } shownIn ? this.CallAsync(UndoTyping, shownIn) : Task.CompletedTask;

    public Task RedoTypingAsync() => this.host is { } shownIn ? this.CallAsync(RedoTyping, shownIn) : Task.CompletedTask;

    public async Task<KeyboardReturn> ReopenKeyboardAsync()
    {
        if (this.host is not { } shownIn)
        {
            return KeyboardReturn.Usable;
        }

        try
        {
            this.module ??= await this.javaScript.InvokeAsync<IJSObjectReference>(Import, ModulePath);
            return await this.module.InvokeAsync<bool>(ReopenKeyboard, shownIn) ? KeyboardReturn.Usable : KeyboardReturn.Closed;
        }
        catch (JSException failure)
        {
            this.LogFailedCall(ReopenKeyboard, failure.Message);
            return KeyboardReturn.Usable;
        }
    }

    public async Task UnmountAsync()
    {
        if (this.host is { } shownIn)
        {
            this.host = null;
            this.item = null;
            await this.CallAsync(Unmount, shownIn);
        }
    }

    private async Task CallAsync(string function, params object[] arguments)
    {
        try
        {
            this.module ??= await this.javaScript.InvokeAsync<IJSObjectReference>(Import, ModulePath);
            await this.module.InvokeVoidAsync(function, arguments);
        }
        catch (JSException failure)
        {
            this.LogFailedCall(function, failure.Message);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The note editor call {Call} failed: {Reason}")]
    private partial void LogFailedCall(string call, string reason);
}
