namespace ThoughtTree.Client.Trial.App.Parts.Logging;

public interface IClipboard
{
    public Task<ClipboardAnswer> Write(LogText text);
}
