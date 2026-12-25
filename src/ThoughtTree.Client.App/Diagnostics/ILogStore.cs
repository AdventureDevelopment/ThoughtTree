namespace ThoughtTree.Client.App.Diagnostics;

public interface ILogStore
{
    public Task<StoredLog> ReadAsync();

    public Task<LogWritten> WriteAsync(LogChange change);

    public Task<LogStorage> ChooseAsync(LogChoice choice);
}
