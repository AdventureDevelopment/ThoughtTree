using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Domain.Specs.Outline;

namespace ThoughtTree.Domain.Specs.Export;

internal sealed class ExportsOfOneTree
{
    private Projector log = Projector.Empty;
    private PastExports past = PastExports.Empty;

    public void Receive(params Log[] logs)
    {
        var before = this.log;
        this.log = before.AddRange(logs.SelectMany(received => received.Events));
        this.past = this.past.After(this.log.StoredSince(before));
    }

    public ExportFormat? LastFormatOf(string item) => this.past.LatestExportOf(Log.Id(item))?.Format;

    public bool HasExportFrom(string device) => this.past.HasExportFrom(new DeviceId(device));
}
