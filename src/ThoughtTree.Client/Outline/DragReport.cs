using System.Text.Json.Serialization;

namespace ThoughtTree.Client.Outline;

[JsonConverter(typeof(JsonStringEnumConverter<DragReport>))]
public enum DragReport
{
    HoverTop,
    HoverMiddle,
    HoverBottom,
    HoverOutside,
    Rest,
    Drop,
    Cancel,
}
