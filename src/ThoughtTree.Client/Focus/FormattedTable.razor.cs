using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed partial class FormattedTable
{
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<TableRow> Rows { get; set; } = [];

    private TableRow Header => this.Rows[0];

    private IEnumerable<TableRow> Body => this.Rows.Skip(1);
}
