using ThoughtTree.Client.App.Outline;
using ThoughtTree.Contracts.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed record ImportSource(ChosenFileName File, IReadOnlyList<ReadableItem> Items, string Lead, IReadOnlyList<LeftOutDetail> LeftOut, Completeness Completeness)
{
    public ItemCount Read { get; } = new(Items.Count);

    public ImportSource InsideOneTopItem(string title)
    {
        if (this.Lead.Length == 0 && this.Items.Count(item => item.Depth == 0) == 1)
        {
            return this;
        }

        var below = this.Items.Select(item => item with { Depth = item.Depth + 1 });
        return this with { Items = [new ReadableItem(0, title, this.Lead), .. below], Lead = "" };
    }

    public ImportSource AsStored() => this with
    {
        Items = this.Items.Select(item => item with { Title = new Title(item.Title).Text, Note = new Note(item.Note).Text }).ToList(),
        Lead = new Note(this.Lead).Text,
    };

    public override string ToString() => $"{this.Items.Count} items, {this.Completeness}";
}
