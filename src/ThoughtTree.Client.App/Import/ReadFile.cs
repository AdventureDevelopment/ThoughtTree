using ThoughtTree.Client.App.Export.Formats;

namespace ThoughtTree.Client.App.Import;

internal sealed record ReadFile(ReadDocument Document, FileEncoding Encoding, ByteCount Size);
