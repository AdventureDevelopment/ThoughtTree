namespace ThoughtTree.Client.Outline;

public static class Drawings
{
    public const string Plus = "M12 5v14M5 12h14";

    public const string Outdent = "M5 5v14M19 12H9M13 8l-4 4 4 4";

    public const string Indent = "M19 5v14M5 12h10M11 8l4 4-4 4";

    public const string MoveUp = "M12 19V5M6 11l6-6 6 6";

    public const string MoveDown = "M12 5v14M6 13l6 6 6-6";

    public const string Done = "M5 12.5l4.5 4.5L19 7.5";

    public const string Focus = "M14 4h6v6M20 4l-7 7M10 20H4v-6M4 20l7-7";

    public const string OpenLink = "M14 4h6v6M20 4l-9 9M18 14v6H4V6h6";

    public const string Back = "M19 12H5M11 6l-6 6l6 6";

    public const string Capture = "M4 13v6h16v-6M4 13l2-6h2M20 13l-2-6h-2M4 13h4.5l1 2h5l1-2H20M12 3v8M9 8l3 3 3-3";

    public const string Export = "M12 15V4M8 8l4-4 4 4M5 13v6h14v-6";

    public const string Import = "M12 4v11M8 11l4 4 4-4M5 13v6h14v-6";

    public const string Close = "M6 6l12 12M18 6L6 18";

    public const string More = "M5 12a1 1 0 1 0 2 0a1 1 0 1 0-2 0M11 12a1 1 0 1 0 2 0a1 1 0 1 0-2 0M17 12a1 1 0 1 0 2 0a1 1 0 1 0-2 0";

    public const string LogLines = "M2 4h14M2 9h14M2 14h9";

    public const string CollapsedMark = "M4 2l11 7-11 7z";

    public const string ExpandedMark = "M2 4h14l-7 11z";

    public const string Dot = "M6.4 9a2.6 2.6 0 1 0 5.2 0a2.6 2.6 0 1 0-5.2 0";
}
