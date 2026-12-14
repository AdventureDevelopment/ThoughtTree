namespace ThoughtTree.Client.App.Specs.Support;

public static class AttackStrings
{
    public static IReadOnlyList<string> All { get; } =
    [
        "<script>alert(1)</script>",
        "<img src=x onerror=alert(1)>",
        "<a href=\"https://evil.example\">x</a>",
        "<style>body{display:none}</style>",
        "<iframe src=https://evil.example></iframe>",
        "[click](javascript:alert(1))",
        "[click](JAVASCRIPT:alert(1))",
        "[click](data:text/html;base64,PHNjcmlwdD4=)",
        "[click](vbscript:msgbox)",
        "[click](//evil.example)",
        "[click](https://example.org\"onmouseover=alert(1))",
        "![x](javascript:alert(1))",
        "<https://example.org>",
    ];

    public static string ReadAsText { get; } =
        "<p>&lt;script&gt;alert(1)&lt;/script&gt;</p>"
        + "<p>&lt;img src=x onerror=alert(1)&gt;</p>"
        + "<p>&lt;a href=&quot;https://evil.example&quot;&gt;x&lt;/a&gt;</p>"
        + "<p>&lt;style&gt;body{display:none}&lt;/style&gt;</p>"
        + "<p>&lt;iframe src=https://evil.example&gt;&lt;/iframe&gt;</p>"
        + string.Concat(Enumerable.Repeat("<p>click</p>", 6))
        + "<p><picture-placeholder address=\"javascript:alert(1)\">x</picture-placeholder></p>"
        + "<p>&lt;https://example.org&gt;</p>";
}
