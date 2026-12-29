using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.General;

public sealed record OfferedLook(CommandName Command, BarIconShape Icon, FeatureText Text, string TestId);
