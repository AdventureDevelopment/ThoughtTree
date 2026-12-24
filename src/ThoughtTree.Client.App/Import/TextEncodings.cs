using System.Globalization;

namespace ThoughtTree.Client.App.Import;

internal static class TextEncodings
{
    private const string Traditional = "Hant";

    public static IReadOnlyList<TextEncoding> All { get; } = Enum.GetValues<TextEncoding>();

    public static EncodingName NameOf(TextEncoding encoding) => new(encoding switch
    {
        TextEncoding.WesternEuropean => "windows-1252",
        TextEncoding.CentralEuropean => "windows-1250",
        TextEncoding.Cyrillic => "windows-1251",
        TextEncoding.Greek => "windows-1253",
        TextEncoding.Turkish => "windows-1254",
        TextEncoding.Baltic => "windows-1257",
        TextEncoding.Hebrew => "windows-1255",
        TextEncoding.Arabic => "windows-1256",
        TextEncoding.Japanese => "shift_jis",
        TextEncoding.ChineseSimplified => "gb18030",
        TextEncoding.ChineseTraditional => "big5",
        TextEncoding.Korean => "euc-kr",
    });

    public static TextEncoding UsualFor(CultureInfo language) => language.TwoLetterISOLanguageName switch
    {
        "bs" or "cs" or "hr" or "hu" or "pl" or "ro" or "sk" or "sl" or "sq" => TextEncoding.CentralEuropean,
        "be" or "bg" or "kk" or "mk" or "ru" or "sr" or "uk" => TextEncoding.Cyrillic,
        "el" => TextEncoding.Greek,
        "az" or "tr" => TextEncoding.Turkish,
        "et" or "lt" or "lv" => TextEncoding.Baltic,
        "he" => TextEncoding.Hebrew,
        "ar" or "fa" or "ur" => TextEncoding.Arabic,
        "ja" => TextEncoding.Japanese,
        "zh" => IsTraditional(language) ? TextEncoding.ChineseTraditional : TextEncoding.ChineseSimplified,
        "ko" => TextEncoding.Korean,
        _ => TextEncoding.WesternEuropean,
    };

    private static bool IsTraditional(CultureInfo language) =>
        language.Name.Contains(Traditional, StringComparison.OrdinalIgnoreCase) || language.Name is "zh-TW" or "zh-HK" or "zh-MO";
}
