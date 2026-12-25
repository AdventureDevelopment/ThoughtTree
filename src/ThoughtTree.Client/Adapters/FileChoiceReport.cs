using Microsoft.JSInterop;
using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.Adapters;

public sealed class FileChoiceReport
{
    private readonly Action<ByteCount> chosen;

    public FileChoiceReport(Action<ByteCount> chosen) => this.chosen = chosen;

    [JSInvokable]
    public void Chosen(long size) => this.chosen(new ByteCount(size));
}
