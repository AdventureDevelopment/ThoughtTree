namespace ThoughtTree.Client.Trial.App.Parts.Log;

public interface IClipboard
{
    public Task<ClipboardAnswer> Write(LogText text);
}
