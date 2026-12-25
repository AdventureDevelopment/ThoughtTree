using ThoughtTree.Client.App.Export.Formats;

namespace ThoughtTree.Client.App.Import;

internal sealed record ReadFile(ReadDocument Document, RecognisedFormat Format, FileEncoding Encoding, ByteCount Size);
