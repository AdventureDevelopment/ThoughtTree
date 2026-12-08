using Microsoft.AspNetCore.Components.Web;

namespace ThoughtTree.Client.Outline;

public static class PressedKeys
{
    private const string F10 = nameof(F10);

    public static BrowsingKey Browsing(KeyboardEventArgs pressed) => (Named(pressed.Key, BrowsingKey.Other), pressed.Key) switch
    {
        (BrowsingKey.Enter, _) when pressed.AltKey => BrowsingKey.AltEnter,
        (BrowsingKey.Other, F10) when pressed.ShiftKey => BrowsingKey.ShiftF10,
        (var key, _) => key,
    };

    public static MenuKey Menu(KeyboardEventArgs pressed) => Named(pressed.Key, MenuKey.Other);

    public static FocusKey Focus(KeyboardEventArgs pressed) => Named(pressed.Key, FocusKey.Other);

    public static EditingKey Editing(KeyboardEventArgs pressed)
    {
        var key = Named(pressed.Key, EditingKey.Other);
        var isShiftTab = key is EditingKey.Tab && pressed.ShiftKey;
        return isShiftTab ? EditingKey.ShiftTab : key;
    }

    private static TKey Named<TKey>(string browserKey, TKey other)
        where TKey : struct, Enum =>
        Enum.GetValues<TKey>().FirstOrDefault(key => key.ToString() == browserKey, other);
}
