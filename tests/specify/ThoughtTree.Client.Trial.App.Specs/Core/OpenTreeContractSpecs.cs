using LambdaTale;
using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.Testing;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.App.Specs.Core;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-088")]
public abstract class OpenTreeContractSpecs
{
    private IOpenTree openTree = default!;

    private ItemId item;

    private Task stored = Task.CompletedTask;

    [Scenario]
    public void An_added_event_is_in_the_tree_before_the_call_returns()
    {
        "Given an open tree"
            .x(async () => this.openTree = await this.OpenTree());

        "When an item is added"
            .x(() => this.stored = this.AddItem());

        "Then the tree has it, stored or not"
            .x(() => this.openTree.Tree.Find(this.item).ShouldNotBeNull());

        "And storing comes to an end"
            .x(async () => await this.stored);
    }

    [Scenario]
    public void An_added_event_is_told_once_as_the_user_s_own_before_the_call_returns()
    {
        var told = new List<TreeChanged>();

        "Given an open tree somebody listens to"
            .x(async () =>
            {
                this.openTree = await this.OpenTree();
                this.openTree.Changed += told.Add;
            });

        "When an item is added"
            .x(() => this.stored = this.AddItem());

        "Then the change was told once, as the user's own"
            .x(() => told.Select(change => change.Origin).ShouldBe([ChangeOrigin.Own]));

        "And it came with the tree it led to"
            .x(() => told[0].Tree.Find(this.item).ShouldNotBeNull());
    }

    [Scenario]
    public void Stamps_of_one_run_follow_each_other()
    {
        var stamps = new List<Stamp>();

        "Given an open tree"
            .x(async () => this.openTree = await this.OpenTree());

        "When three stamps are taken"
            .x(() => stamps.AddRange(this.openTree.Stamps().Take(3)));

        "Then each is later than the one before"
            .x(() => stamps.Zip(stamps.Skip(1)).ShouldAllBe(pair => pair.First.Clock.Value < pair.Second.Clock.Value));
    }

    protected abstract Task<IOpenTree> OpenTree();

    private Task AddItem()
    {
        this.item = this.openTree.NewItemId();
        var place = OutlineCommands.EndOf(this.openTree.Tree, null);
        return this.openTree.Add([OutlineCommands.Create(this.openTree.Stamps().First(), this.item, place, new Title("Paper"))]);
    }
}

[Trait("Intent", "Specify")]
public sealed class FakeOpenTreeSpecs : OpenTreeContractSpecs
{
    protected override Task<IOpenTree> OpenTree() => Task.FromResult<IOpenTree>(FakeOpenTree.With("My ideas"));
}
