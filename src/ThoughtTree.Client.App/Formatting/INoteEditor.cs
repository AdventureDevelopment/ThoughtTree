namespace ThoughtTree.Client.App.Formatting;

public interface INoteEditor
{
    public Task ChangeAsync(EditorChange change);

    public Task UndoTypingAsync();

    public Task RedoTypingAsync();
}
