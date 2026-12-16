using System.Text.Json.Serialization;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed class NoteCommandEventArgs : EventArgs
{
    [JsonConverter(typeof(JsonStringEnumConverter<FormattingCommand>))]
    public FormattingCommand Command { get; set; }
}
