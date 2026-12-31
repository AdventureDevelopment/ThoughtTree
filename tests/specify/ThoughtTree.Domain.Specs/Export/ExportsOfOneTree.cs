using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Domain.Specs.Outline;
using ThoughtTree.Testing.Export;

namespace ThoughtTree.Domain.Specs.Export;

internal sealed class ExportsOfOneTree
{
    private readonly FollowedExports exports = new();

    public void Receive(params Log[] logs) => this.exports.Receive(logs.SelectMany(received => received.Events));

    public ExportFormat? LastFormatOf(string item) => this.exports.Past.LatestExportOf(Log.Id(item))?.Format;

    public bool HasExportFrom(string device) => this.exports.Past.HasExportFrom(new DeviceId(device));
}
