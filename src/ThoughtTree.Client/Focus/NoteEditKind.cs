using System.Text.Json.Serialization;

namespace ThoughtTree.Client.Focus;

[JsonConverter(typeof(JsonStringEnumConverter<NoteEditKind>))]
public enum NoteEditKind
{
    Typed,
    Pasted,
    Moved,
    Focused,
    Blurred,
}
