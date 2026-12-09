namespace ThoughtTree.Client.Outline;

public static class ChildList
{
    public static int LevelBelow(int level) => level + 1;

    public static string ClassBelow(int level) => int.IsEvenInteger(LevelBelow(level)) ? "children at-even-level" : "children at-odd-level";
}
