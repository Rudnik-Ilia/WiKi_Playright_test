using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace WikipediaTests.Utils;

public static partial class TextNormalizer
{
    [GeneratedRegex(@"[^\w\s]")]
    private static partial Regex PunctuationRegex();
    
    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    public static int CountUniqueWords(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        
        var normalized = PunctuationRegex().Replace(text.ToLowerInvariant(), " ");
        normalized = WhitespaceRegex().Replace(normalized, " ").Trim();
        
        var words = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return new HashSet<string>(words, StringComparer.OrdinalIgnoreCase).Count;
    }
}
