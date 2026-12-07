using Microsoft.AspNetCore.Components.Web;

namespace ThoughtTree.Client.Outline;

public static class PressedKeys
{
    public static BrowsingKey Browsing(KeyboardEventArgs pressed) => Named(pressed.Key, BrowsingKey.Other);

    public static MenuKey Menu(KeyboardEventArgs pressed) => Named(pressed.Key, MenuKey.Other);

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
