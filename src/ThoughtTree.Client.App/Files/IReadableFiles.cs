namespace ThoughtTree.Client.App.Files;

public interface IReadableFiles
{
    public Task<SaveOutcome> SaveAsync(ReadableFile file);
}
