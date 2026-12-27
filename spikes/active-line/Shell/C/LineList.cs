using LineSpike.App.C.Writing;
using LineSpike.App.General;
using LineSpike.Shell.General;

namespace LineSpike.Shell.C;

public abstract class LineList : Smart<(IReadOnlyList<Row>? Rows, HeldLine? Line)>
{
    protected RowKeys Keys { get; } = new();

    protected override void Changed((IReadOnlyList<Row>? Rows, HeldLine? Line) now) => this.Keys.Shown(now.Rows);

    protected override bool Same((IReadOnlyList<Row>? Rows, HeldLine? Line) before, (IReadOnlyList<Row>? Rows, HeldLine? Line) now) =>
        before.Line == now.Line && (before.Rows is null || now.Rows is null ? before.Rows is null && now.Rows is null : before.Rows.SequenceEqual(now.Rows));
}
