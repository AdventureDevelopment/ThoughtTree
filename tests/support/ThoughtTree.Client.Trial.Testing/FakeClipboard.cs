using ThoughtTree.Client.Trial.App.Parts.Log;

namespace ThoughtTree.Client.Trial.Testing;

public sealed class FakeClipboard : IClipboard
{
    public ClipboardAnswer Answer { get; set; } = ClipboardAnswer.Written;

    public string Copied { get; private set; } = "";

    public Task<ClipboardAnswer> Write(LogText text)
    {
        this.Copied = text.ToString();
        return Task.FromResult(this.Answer);
    }
}
