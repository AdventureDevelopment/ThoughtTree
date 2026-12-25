using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed record LongInputReport(string By, string Part, double Lasted, double? Slowest, double? Stutter)
{
    public InputKind Kind() => Enum.Parse<InputKind>(this.By, ignoreCase: true);
}
