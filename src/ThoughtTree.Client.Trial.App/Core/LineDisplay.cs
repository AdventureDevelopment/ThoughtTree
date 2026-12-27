using Fluxor;

namespace ThoughtTree.Client.Trial.App.Core;

public sealed class LineDisplay(IState<OpenLine> openLine) : Display<LineShown>
{
    private static readonly LineShown Nothing = new(new LineName(""), DraftText.Empty);

    private readonly IState<OpenLine> openLine = openLine;

    protected override LineShown WorkOut() => this.openLine.Value.Line is { } line ? new LineShown(line.Name, line.Draft) : Nothing;
}
