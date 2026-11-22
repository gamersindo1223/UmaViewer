using System;
using System.Globalization;

/// <summary>Viewer selector labels only; does not change CharaEntry.GetName or author translations.</summary>
public static class CharacterSelectionLabel
{
    public static string Format(CharaEntry character)
        => character == null ? string.Empty : Format(character.Id, character);

    public static string Format(int characterId, CharaEntry character, string fallbackName = null)
    {
        // UmaViewerMain reads Name from master chara/text data and EnName from its already-loaded
        // translation table. Missing translations stay missing; the UI never synthesizes aliases.
        string name = character?.GetName();
        if (string.IsNullOrWhiteSpace(name)) name = character?.Name;
        if (string.IsNullOrWhiteSpace(name)) name = fallbackName;
        string id = "[" + characterId.ToString(CultureInfo.InvariantCulture) + "]";
        return string.IsNullOrWhiteSpace(name) ? id : id + " " + name;
    }

    public static bool Matches(CharaEntry character, string query)
        => character != null && Matches(character.Id, character, null, query);

    public static bool Matches(int characterId, CharaEntry character, string fallbackName, string query)
    {
        string term = (query ?? string.Empty).Trim();
        return Contains(Format(characterId, character, fallbackName), term)
            || Contains(character?.Name, term) || Contains(character?.EnName, term)
            || Contains(fallbackName, term);
    }

    static bool Contains(string value, string query)
        => value != null && value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
}
