using System.Text;

namespace Portfolio.Core.Rules;

public static class Slug
{
    public const int MaxLength = 80;

    public static string From(string? text)
    {
        var result = new StringBuilder();
        foreach (var c in text ?? "")
        {
            var letter = Plain(char.ToLowerInvariant(c));
            if (letter is (>= 'a' and <= 'z') or (>= '0' and <= '9'))
            {
                result.Append(letter);
            }
            else if (result.Length > 0 && result[^1] != '-')
            {
                result.Append('-');
            }

            if (result.Length == MaxLength)
            {
                break;
            }
        }

        return result.ToString().Trim('-');
    }

    public static bool IsValid(string? slug) => !string.IsNullOrEmpty(slug) && From(slug) == slug;

    private static char Plain(char c) => c switch
    {
        'ë' or 'é' or 'è' or 'ê' => 'e',
        'ç' or 'č' or 'ć' => 'c',
        'á' or 'à' or 'â' or 'ä' or 'ã' or 'å' => 'a',
        'í' or 'ì' or 'î' or 'ï' or 'ı' => 'i',
        'ó' or 'ò' or 'ô' or 'ö' or 'õ' or 'ø' => 'o',
        'ú' or 'ù' or 'û' or 'ü' => 'u',
        'ñ' => 'n',
        'š' or 'ş' => 's',
        'ž' => 'z',
        'đ' => 'd',
        'ğ' => 'g',
        _ => c
    };
}
