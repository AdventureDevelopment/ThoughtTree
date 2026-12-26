using System.Text.Json.Serialization;

namespace AppStore.Own;

[JsonSerializable(typeof(PaneState))]
[JsonSerializable(typeof(WritingState))]
[JsonSerializable(typeof(KeyboardState))]
public sealed partial class OwnSavedJson : JsonSerializerContext;
