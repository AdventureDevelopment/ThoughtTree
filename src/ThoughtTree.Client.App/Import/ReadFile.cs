using ThoughtTree.Contracts.Export;

namespace ThoughtTree.Client.App.Import;

internal sealed record ReadFile(ReadDocument Document, FileEncoding Encoding, ByteCount Size);
