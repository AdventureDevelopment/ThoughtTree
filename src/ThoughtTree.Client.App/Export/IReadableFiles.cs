namespace ThoughtTree.Client.App.Export;

public interface IReadableFiles
{
    public Task<SaveOutcome> SaveAsync(ReadableFile file);
}
