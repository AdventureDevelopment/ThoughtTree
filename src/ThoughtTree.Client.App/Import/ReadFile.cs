using ThoughtTree.Client.App.Formats;

namespace ThoughtTree.Client.App.Import;

internal sealed record ReadFile(ReadDocument Document, RecognisedFormat Format, FileEncoding Encoding, ByteCount Size);
