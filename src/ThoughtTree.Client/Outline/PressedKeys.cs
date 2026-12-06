using Microsoft.AspNetCore.Components.Web;

namespace ThoughtTree.Client.Outline;

public static class PressedKeys
{
    public static BrowsingKey Browsing(KeyboardEventArgs pressed) => Named(pressed.Key, BrowsingKey.Other);

    public static EditingKey Editing(KeyboardEventArgs pressed) => Named(pressed.Key, EditingKey.Other) switch
    {
        EditingKey.Tab when pressed.ShiftKey => EditingKey.ShiftTab,
        var key => key,
    };

    private static TKey Named<TKey>(string browserKey, TKey other)
        where TKey : struct, Enum =>
        Enum.GetValues<TKey>().FirstOrDefault(key => key.ToString() == browserKey, other);
}
