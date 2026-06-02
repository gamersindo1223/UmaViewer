namespace Gallop.Live.Cutt
{
    // Port of the game's blink-light enums (dump.cs:960296 / 960308).
    // Lives in Gallop.Live.Cutt next to LightBlendMode/ColorType so the timeline key
    // data (LiveTimelineKeyBlinkLightData) and the runtime driver share one definition.

    // How each light in a blink group is staggered over time.
    public enum BlinkLightPattern
    {
        None = 0,
        Random = 1,
        Ascend = 2,
        Descend = 3,
        Max = 4
    }

    // How a light's colour is chosen from the authored colour0/colour1 palette.
    public enum BlinkLightColorType
    {
        Blend = 0,
        Ascend = 1,
        Descend = 2,
        Switch = 3,
        Max = 4
    }
}
