using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneRows
{
    private const string SolidDivider = "solid";

    private const string KeyAttribute = "data-key";

    private const string LinkStyle = "link-text";

    private readonly PageCore core;

    internal PhoneRows(PageCore core) => this.core = core;

    public async Task<string> KeyOfAsync(string title) => await this.core.OwnNode(title).GetAttributeAsync(KeyAttribute) ?? "";

    public async Task TapNoteUnderAsync(string title) => await this.core.TapThenWaitForNextFrameAsync(this.NoteUnder(title));

    public async Task ShouldShowNoteUnderAsync(string title, string note) =>
        await Assertions.Expect(this.NoteUnder(title)).ToHaveTextAsync(note, new() { UseInnerText = true });

    public async Task ShouldShowTitleWithElementsAsync(string title, params string[] elements) =>
        (await this.core.OwnNode(title).GetByTestId(TestIds.ItemTitle).EvaluateAsync<string[]>(OutlinePageScripts.ElementsInside)).ShouldBe(elements);

    public async Task ShouldShowTheLinkAsItsTextUnderAsync(string title, string linkText)
    {
        await Assertions.Expect(this.NoteUnder(title).GetByRole(AriaRole.Link)).ToHaveCountAsync(0);
        await Assertions.Expect(this.NoteUnder(title).GetByText(linkText, new() { Exact = true })).ToHaveClassAsync(LinkStyle);
    }

    public async Task ShouldShowNoteWithElementsUnderAsync(string title, params string[] elements) =>
        (await this.NoteUnder(title).EvaluateAsync<string[]>(OutlinePageScripts.ElementsInside)).ShouldBe(elements);

    public async Task ShouldShowNoteOnOneLineCutWithEllipsisUnderAsync(string title, string text)
    {
        await this.ShouldShowNoteUnderAsync(title, text);
        var note = await this.NoteUnder(title).EvaluateAsync<LinesShown>(OutlinePageScripts.LinesOf);
        note.ShouldBe(new LinesShown { Lines = 1, IsCutWithEllipsis = true });
    }

    public async Task ShouldShowTitleBesideItsMarkAndTheNoteUnderItAsync(string title)
    {
        var parts = await this.core.OwnNode(title).EvaluateAsync<NodeWithNote>(OutlinePageScripts.PartsOfNodeWithNote, PageCore.OutlineIds);
        parts.ShouldBe(new NodeWithNote { IsTitleBesideMark = true, IsNoteUnderTitle = true });
    }

    public async Task ShouldTintTheEditedLineWithTheAccentCaretAsync()
    {
        var line = await this.core.Page.EvaluateAsync<EditedLine>(OutlinePageScripts.EditedLine, PageCore.OutlineIds);
        line.LineBackground.ShouldNotBe(line.OutlineBackground);
        line.FieldBackground.ShouldBe(PageCore.TransparentColour);
        line.FieldBorder.ShouldBe(PageCore.NoStyle);
        line.FieldOutline.ShouldBe(PageCore.NoStyle);
        line.Caret.ShouldBe(line.Accent);
    }

    public async Task ShouldShowTitleOnLinesAsync(string title, int lines) =>
        (await this.core.LookUntilAsync(() => this.core.Page.EvaluateAsync<int?>(OutlinePageScripts.LinesOfTitle, new { ids = PageCore.OutlineIds, title }), lines)).ShouldBe(lines);

    public async Task ShouldShowNoTitleWithLineBreakAsync() =>
        (await this.core.Page.EvaluateAsync<string[]>(OutlinePageScripts.TitlesWithLineBreak, PageCore.OutlineIds)).ShouldBeEmpty();

    public async Task ShouldShowEveryTitleInFullAsync() =>
        (await this.core.Page.EvaluateAsync<string[]>(OutlinePageScripts.ClippedTitles, PageCore.OutlineIds)).ShouldBeEmpty();

    public async Task ShouldTintLineAcrossTheOutlineAsync(string title)
    {
        var line = await this.core.Page.EvaluateAsync<LineBox?>(OutlinePageScripts.LineOfTitle, new { ids = PageCore.OutlineIds, title });
        line.ShouldNotBeNull(PageCore.NoItemWithTitle(title));
        line.Start.ShouldBe(0, PageCore.SubPixel);
        line.Width.ShouldBe(line.OutlineWidth, PageCore.SubPixel);
        line.Divider.ShouldBe(SolidDivider);
        line.LineBackground.ShouldNotBe(line.OutlineBackground);
    }

    private ILocator NoteUnder(string title) =>
        this.core.Page.GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true }).GetByTestId(TestIds.NodeNote).First;

    private sealed record NodeWithNote
    {
        public bool IsTitleBesideMark { get; init; }

        public bool IsNoteUnderTitle { get; init; }
    }

    private sealed record LineBox
    {
        public double Start { get; init; }

        public double Width { get; init; }

        public double OutlineWidth { get; init; }

        public string LineBackground { get; init; } = "";

        public string OutlineBackground { get; init; } = "";

        public string Divider { get; init; } = "";
    }

    private sealed record EditedLine
    {
        public string LineBackground { get; init; } = "";

        public string OutlineBackground { get; init; } = "";

        public string FieldBackground { get; init; } = "";

        public string FieldBorder { get; init; } = "";

        public string FieldOutline { get; init; } = "";

        public string Caret { get; init; } = "";

        public string Accent { get; init; } = "";
    }
}
