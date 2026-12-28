using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record HeadingQuestion(ItemCount Headings, ImportPlan Turned, ImportPlan Kept, HeadingChoice Chosen)
{
    public ImportPlan PlanOf(HeadingChoice choice) => choice switch
    {
        HeadingChoice.TurnIntoItems => this.Turned,
        HeadingChoice.KeepAsOneNote => this.Kept,
    };
}
