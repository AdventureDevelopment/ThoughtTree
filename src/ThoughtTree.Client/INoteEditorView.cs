using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client;

public interface INoteEditorView
{
    public Task ShowAsync(NoteEditorPlace place, Func<NoteText> currentNote);

    public void Typed(NoteText note);

    public Task<KeyboardReturn> ReopenKeyboardAsync();

    public Task UnmountAsync();
}
