using Microsoft.AspNetCore.Components.Web;

namespace ThoughtTree.Client.Outline;

public static class PressedKeys
{
    private const string Enter = nameof(Enter);
    private const string F10 = nameof(F10);
    private const string Tab = nameof(Tab);
    private const string AltEnter = nameof(AltEnter);
    private const string ShiftF10 = nameof(ShiftF10);
    private const string ShiftTab = nameof(ShiftTab);

    public static BrowsingKey Browsing(KeyboardEventArgs pressed) => Named(WithChord(pressed), BrowsingKey.Other);

    public static MenuKey Menu(KeyboardEventArgs pressed) => Named(pressed.Key, MenuKey.Other);

    public static FocusKey Focus(KeyboardEventArgs pressed) => Named(pressed.Key, FocusKey.Other);

    public static EditingKey Editing(KeyboardEventArgs pressed) => Named(WithChord(pressed), EditingKey.Other);

    private static string WithChord(KeyboardEventArgs pressed) => pressed.Key switch
    {
        Enter when pressed.AltKey => AltEnter,
        F10 when pressed.ShiftKey => ShiftF10,
        Tab when pressed.ShiftKey => ShiftTab,
        var browserKey => browserKey,
    };

    private static TKey Named<TKey>(string keyName, TKey other)
        where TKey : struct, Enum =>
        Enum.GetValues<TKey>().FirstOrDefault(key => key.ToString() == keyName, other);
}
