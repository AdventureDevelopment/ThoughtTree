using System.Buffers;
using System.Text;
using System.Text.RegularExpressions;

namespace ThoughtTree.Client.App.Export.Formats;

internal static partial class FileText
{
    private const string EncodingGroup = "name";

    private const int LongestXmlDeclaration = 200;

    private const byte EscapeOfJapaneseEncodings = 0x1B;

    private static readonly SearchValues<byte> BinaryControls =
        SearchValues.Create(Enumerable.Range(0, ' ').Select(value => (byte)value).Except([.. "\t\n\v\f\r"u8, EscapeOfJapaneseEncodings]).ToArray());

    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    private static readonly string[] NamesOfUtf8 = ["utf-8", "utf8", "us-ascii", "ascii"];

    private static readonly string[] NamesThatDoNotHelp = [.. NamesOfUtf8, "utf-16"];

    public static ReadDocument? Refused(ReadOnlySpan<byte> content, out string text)
    {
        text = "";
        if (Utf16Of(content) is { } utf16)
        {
            text = utf16.GetString(content[utf16.Preamble.Length..]);
            return null;
        }

        if (content.ContainsAny(BinaryControls))
        {
            return new ReadDocument.NeitherFormat();
        }

        if (content.ContainsAnyInRange((byte)0x80, (byte)0xFF) && DeclaredIn(content) is { } declared && !NamesThatDoNotHelp.Contains(declared, StringComparer.OrdinalIgnoreCase))
        {
            return new ReadDocument.OtherEncoding(declared);
        }

        try
        {
            text = WithoutHalfALetterAtTheEnd(content);
            return null;
        }
        catch (DecoderFallbackException)
        {
            return new ReadDocument.OtherEncoding(null);
        }
    }

    [GeneratedRegex($"""^<\?xml\s[^>]*?encoding\s*=\s*["'](?<{EncodingGroup}>[A-Za-z][A-Za-z0-9._-]*)["']""")]
    private static partial Regex XmlDeclaration();

    private static Encoding? Utf16Of(ReadOnlySpan<byte> content) =>
        content.StartsWith(Encoding.Unicode.Preamble) ? Encoding.Unicode
        : content.StartsWith(Encoding.BigEndianUnicode.Preamble) ? Encoding.BigEndianUnicode
        : null;

    private static string? DeclaredIn(ReadOnlySpan<byte> content)
    {
        var start = Encoding.Latin1.GetString(content[..Math.Min(content.Length, LongestXmlDeclaration)]);
        return XmlDeclaration().Match(start) is { Success: true } declaration ? declaration.Groups[EncodingGroup].Value : null;
    }

    private static string WithoutHalfALetterAtTheEnd(ReadOnlySpan<byte> content)
    {
        var decoder = Utf8.GetDecoder();
        var characters = new char[Utf8.GetMaxCharCount(content.Length)];
        return new string(characters, 0, decoder.GetChars(content, characters, flush: false));
    }
}
