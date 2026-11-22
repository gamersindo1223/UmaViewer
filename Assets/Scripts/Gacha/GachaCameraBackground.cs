using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using UnityEngine;

// Native gacha underlay colour (docs/GACHA_BACKGROUND_CLEAR_VERIFICATION.md).
// RaceSkillCutInHelper creates a solid-clear background camera at depth5
// (CreateBackgroundOrthoCamera 0x4B96150 / CutInHelper 0x4B767E0, clearFlags2) and a
// depth-only motion camera at depth6 (0x4B97960, clearFlags3). The background camera keeps
// the engine Camera reset colour unless AlterUpdate_CameraBackGround 0x4F87E30 writes one.
public static class GachaCameraBackground
{
    // The engine default is read from a freshly constructed Camera, not embedded: the native
    // camera never receives another colour, and the viewer template's chroma green must not leak.
    public static Color EngineDefault()
    {
        var probe = new GameObject("Gacha underlay default probe") { hideFlags = HideFlags.HideAndDontSave };
        try { return probe.AddComponent<Camera>().backgroundColor; }
        finally
        {
            if (Application.isPlaying) Object.Destroy(probe); else Object.DestroyImmediate(probe);
        }
    }

    // AlterUpdate_CameraBackGround 0x4F87E30: no upload when the track is empty or has no
    // current key (the caller keeps its previous colour); otherwise a clamped RGBA lerp
    // toward the next key using destination interpolation, or the current key's colour.
    public static bool TryEvaluate(TimelineKeyCameraBackGroundDataList list, float localTime, out Color color)
    {
        color = default;
        var keys = list?.thisList;
        if (keys == null || keys.Count == 0) return false;
        int index = GachaTimelineMath.Find(keys, GachaTimelineMath.Frame(localTime));
        if (index < 0) return false;
        var current = keys[index];
        color = current.BackGroundColor;
        if (index + 1 < keys.Count)
        {
            var next = keys[index + 1];
            float ratio = GachaTimelineMath.Ratio(current, next, next._params, 0, localTime);
            if (ratio > 0f) color = Color.Lerp(current.BackGroundColor, next.BackGroundColor, ratio);
        }
        return true;
    }
}
