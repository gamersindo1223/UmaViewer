using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Native support-gacha sky selection. Values 1 and 2 both select the night stage.</summary>
public enum SupportGachaSky
{
    Normal = 0,
    Night = 1,
    NightAlt = 2
}

/// <summary>
/// An explicit local support-card presentation selection. It never asks the game to draw,
/// spend currency or read account state; the caller chooses every result.
/// </summary>
public sealed class SupportGachaPreviewRequest
{
    public IReadOnlyList<SupportGachaCard> Results { get; }
    public int DrawCount => Results.Count;
    public bool IsElevenPlus { get; }
    public SupportGachaSky Sky { get; }
    public bool StepUp { get; }
    public bool IsNight => Sky == SupportGachaSky.Night || Sky == SupportGachaSky.NightAlt;

    public SupportGachaPreviewRequest(IEnumerable<SupportGachaCard> results,
        SupportGachaSky sky = SupportGachaSky.Normal, bool stepUp = false)
    {
        var cards = results?.ToArray() ?? throw new ArgumentNullException(nameof(results));
        if (cards.Length != 1 && cards.Length != 10 && cards.Length != 11)
            throw new ArgumentException("Choose one, ten or eleven support cards.", nameof(results));
        if (cards.Any(card => card == null))
            throw new ArgumentException("Every support result slot needs a card.", nameof(results));
        if (cards.Any(card => card.Rarity < 1 || card.Rarity > 3))
            throw new ArgumentException("Support rarities are 1 (R), 2 (SR) and 3 (SSR).", nameof(results));
        if (cards.Select(card => card.Id).Distinct().Count() != cards.Length)
            throw new ArgumentException("The same support card cannot fill two result slots.", nameof(results));
        if (!Enum.IsDefined(typeof(SupportGachaSky), sky))
            throw new ArgumentOutOfRangeException(nameof(sky));
        Results = Array.AsReadOnly(cards);
        IsElevenPlus = cards.Length == 11;
        Sky = sky;
        StepUp = stepUp;
    }

    public static SupportGachaPreviewRequest Single(SupportGachaCard card,
        SupportGachaSky sky = SupportGachaSky.Normal, bool stepUp = false)
        => new SupportGachaPreviewRequest(new[] { card }, sky, stepUp);

    public static SupportGachaPreviewRequest Ten(IEnumerable<SupportGachaCard> cards,
        SupportGachaSky sky = SupportGachaSky.Normal, bool stepUp = false)
    {
        var results = cards?.ToArray() ?? throw new ArgumentNullException(nameof(cards));
        if (results.Length != 10) throw new ArgumentException("A ten-pull needs ten support cards.", nameof(cards));
        return new SupportGachaPreviewRequest(results, sky, stepUp);
    }

    public static SupportGachaPreviewRequest Eleven(IEnumerable<SupportGachaCard> cards,
        SupportGachaSky sky = SupportGachaSky.Normal, bool stepUp = false)
    {
        var results = cards?.ToArray() ?? throw new ArgumentNullException(nameof(cards));
        if (results.Length != 11) throw new ArgumentException("An eleven-pull needs eleven support cards.", nameof(cards));
        return new SupportGachaPreviewRequest(results, sky, stepUp);
    }

    public SupportGachaPreviewRequest WithSky(SupportGachaSky sky)
        => new SupportGachaPreviewRequest(Results, sky, StepUp);

    public SupportGachaPreviewRequest WithStepUp(bool stepUp)
        => new SupportGachaPreviewRequest(Results, Sky, stepUp);
}