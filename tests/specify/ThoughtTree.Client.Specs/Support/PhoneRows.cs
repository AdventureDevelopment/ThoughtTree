using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    public async Task TapNoteUnderAsync(string title) => await this.TapThenWaitForNextFrameAsync(this.NoteUnder(title));

    public async Task ShouldShowNoteUnderAsync(string title, string note) => await Assertions.Expect(this.NoteUnder(title)).ToHaveTextAsync(note);

    public async Task ShouldShowNoteOnOneLineCutWithEllipsisUnderAsync(string title, string text)
    {
        await this.ShouldShowNoteUnderAsync(title, text);
        var note = await this.NoteUnder(title).EvaluateAsync<NoteLine>(OutlinePageScripts.LineOfNote);
        note.ShouldBe(new NoteLine { Lines = 1, IsCutWithEllipsis = true });
    }

    public async Task ShouldShowTitleBesideItsMarkAndTheNoteUnderItAsync(string title)
    {
        var parts = await this.OwnNode(title).EvaluateAsync<NodeWithNote>(OutlinePageScripts.PartsOfNodeWithNote, OutlineIds);
        parts.ShouldBe(new NodeWithNote { IsTitleBesideMark = true, IsNoteUnderTitle = true });
    }

    private ILocator NoteUnder(string title) =>
        this.page.GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true }).GetByTestId(TestIds.NodeNote).First;

    private sealed record NoteLine
    {
        public int Lines { get; init; }

        public bool IsCutWithEllipsis { get; init; }
    }

    private sealed record NodeWithNote
    {
        public bool IsTitleBesideMark { get; init; }

        public bool IsNoteUnderTitle { get; init; }
    }
}
