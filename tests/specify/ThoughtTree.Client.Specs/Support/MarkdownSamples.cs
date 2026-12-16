namespace ThoughtTree.Client.Specs.Support;

public static class MarkdownSamples
{
    public static IReadOnlyList<string> All { get; } =
    [
        "We keep **what** we *connect*, ~~not~~ `git` too.",
        "***Both*** and **bold *inside***",
        "snake_case_name and 2*3*4 and \\*escaped\\*",
        "- Own words\n  - out loud\n- Later",
        "1. Read\n2. Write",
        "> Writing is thinking.",
        "See [the talk](https://example.org/talk) and ![a chart](https://example.org/c.png).",
        "| When | How |\n| --- | --- |\n| Same day | **Own** words |",
        "Part one\n\n---\n\nPart two",
        "First line\nsecond line",
    ];
}
