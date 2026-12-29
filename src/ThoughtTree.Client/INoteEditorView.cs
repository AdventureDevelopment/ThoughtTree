using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client;

public interface INoteEditorView
{
    public Task ShowAsync(NoteEditorPlace place, Func<NoteText> currentNote);

    public void Typed(NoteText note);

    public Task UnmountAsync();
}
