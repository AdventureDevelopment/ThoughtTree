using ThoughtTree.Client.App.Files;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed record WrittenBranch(ItemCount Items, ReadableFile File);
