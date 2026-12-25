using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed record InputReport(string By, string Part, int? Row, double Waited, bool Repeated)
{
    public InputKind Kind() => Enum.Parse<InputKind>(this.By, ignoreCase: true);
}
