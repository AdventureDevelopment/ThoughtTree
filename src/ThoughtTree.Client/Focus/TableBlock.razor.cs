using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed partial class TableBlock
{
    [Parameter]
    [EditorRequired]
    public NoteBlock.Table Table { get; set; } = default!;

    private TableRow Header => this.Table.Rows[0];

    private IEnumerable<TableRow> Body => this.Table.Rows.Skip(1);
}
