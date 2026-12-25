namespace ThoughtTree.Client.App.Diagnostics;

public interface ILogStore
{
    public Task<StoredLog> ReadAsync();

    public Task<LogStorage> WriteAsync(LogChange change);
}
