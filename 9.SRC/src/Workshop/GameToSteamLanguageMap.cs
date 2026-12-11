using System;
using System.Collections.Generic;

namespace CharacterModIsolation;

/// <summary>
/// Maps the game's three-letter language codes to Steam UGC language codes.
/// The mapping is explicit because the two systems do not share identifiers.
/// </summary>
internal static class GameToSteamLanguageMap
{
    private static readonly Dictionary<string, string> SteamLanguages =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["eng"] = "english",
            ["ara"] = "arabic",
            ["zhs"] = "schinese",
            ["zht"] = "tchinese",
            ["deu"] = "german",
            ["esp"] = "latam",
            ["fra"] = "french",
            ["ind"] = "indonesian",
            ["ita"] = "italian",
            ["jpn"] = "japanese",
            ["kor"] = "koreana",
            ["pol"] = "polish",
            ["ptb"] = "brazilian",
            ["rus"] = "russian",
            ["spa"] = "spanish",
            ["tha"] = "thai",
            ["tur"] = "turkish",
        };

    public static bool TryGet(string? gameLanguage, out string steamLanguage)
    {
        if (!string.IsNullOrWhiteSpace(gameLanguage) &&
            SteamLanguages.TryGetValue(gameLanguage.Trim(), out var mapped))
        {
            steamLanguage = mapped;
            return true;
        }

        steamLanguage = string.Empty;
        return false;
    }
}
