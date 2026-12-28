using ThoughtTree.Client.App.Files;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed record Exported(ItemCount Items, ReadableFileName File) : IWorkEnded
{
    public ScreenMessage Message => new ExportMessage(this.Items, this.File);
}
