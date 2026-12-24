using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed record OpenedFile(ItemId Target, ChosenFileName Name, ReadFile Read, HeadingChoice Headings)
{
    public override string ToString() => $"Opened file, {this.Read.Document}";
}
