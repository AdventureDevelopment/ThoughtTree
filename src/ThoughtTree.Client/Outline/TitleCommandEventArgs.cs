using System.Text.Json.Serialization;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed class TitleCommandEventArgs : EventArgs
{
    [JsonConverter(typeof(JsonStringEnumConverter<TitleCommand>))]
    public TitleCommand Command { get; set; }

    public string Text { get; set; } = "";

    public int Anchor { get; set; }

    public int Head { get; set; }

    public EditorChange Change => TitleFormatting.Toggle(new TitleText(this.Text), this.Command, new TextRange(new TextPosition(this.Anchor), new TextPosition(this.Head)));
}
