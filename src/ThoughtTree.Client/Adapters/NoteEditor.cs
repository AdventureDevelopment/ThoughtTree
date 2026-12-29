using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed class NoteEditor : INoteEditor, INoteEditorView
{
    private const string ModulePath = "./js/note-editor.js";

    private const string Mount = "mount";

    private const string Show = "show";

    private const string Change = "change";

    private const string UndoTyping = "undoTyping";

    private const string RedoTyping = "redoTyping";

    private const string Unmount = "unmount";

    private readonly JavaScriptModule module;
    private NoteEditorPlace? mountedIn;
    private NoteText shown = NoteText.Empty;
    private Task mounting = Task.CompletedTask;

    public NoteEditor(IJSRuntime javaScript, ILogger<NoteEditor> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public async Task ShowAsync(NoteEditorPlace place, Func<NoteText> currentNote)
    {
        if (!IsMountedIn(this.mountedIn, place))
        {
            this.mountedIn = place;
            var mounted = currentNote();
            this.shown = mounted;
            var texts = new { label = place.Texts.Label, placeholder = place.Texts.Placeholder, picture = place.Texts.Picture };
            this.mounting = this.module.CallAsync(Mount, place.Host, place.Reader, mounted.Text, texts);
            await this.mounting;
            return;
        }

        await this.mounting;
        if (currentNote() is var note && note != this.shown)
        {
            this.shown = note;
            await this.module.CallAsync(Show, place.Host, note.Text);
        }
    }

    public void Typed(NoteText note) => this.shown = note;

    public Task ChangeAsync(EditorChange change) => this.mountedIn is { } mounted
        ? this.module.CallAsync(Change, mounted.Host, change.From.Offset, change.To.Offset, change.Inserted.Text, change.Selection.Anchor.Offset, change.Selection.Head.Offset)
        : Task.CompletedTask;

    public Task UndoTypingAsync() => this.mountedIn is { } mounted ? this.module.CallAsync(UndoTyping, mounted.Host) : Task.CompletedTask;

    public Task RedoTypingAsync() => this.mountedIn is { } mounted ? this.module.CallAsync(RedoTyping, mounted.Host) : Task.CompletedTask;

    public async Task UnmountAsync()
    {
        if (this.mountedIn is { } mounted)
        {
            this.mountedIn = null;
            await this.module.CallAsync(Unmount, mounted.Host);
        }
    }

    private static bool IsMountedIn(NoteEditorPlace? mounted, NoteEditorPlace place) =>
        mounted is { } current && current.Host.Id == place.Host.Id && current.Item == place.Item;
}
