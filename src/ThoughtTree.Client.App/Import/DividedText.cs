using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record DividedText(LongText Text, TitleText Title, ItemCount Parts)
{
    public override string ToString() => $"{this.Text} divided into {this.Parts.Value} parts";
}
