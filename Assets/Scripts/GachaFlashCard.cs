using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using AnimateToUnity;

// GACHA RESULT CARD — built from the AUTHENTIC An2U flash asset's atlas + data (no An2U runtime/shaders needed).
//
// The real card is `uianimation/flash/gacha/pf_fl_gacha_chara_name0N_00` (N=0/1/2 = R/SR/SSR -> 1/2/3 stars).
// Its An2U runtime SHADERS are absent from UmaViewer (compiled in the binary), so we DON'T run the An2U engine.
// Instead we read the deserialized data (AnRoot._parameter, already ported in Plugins/IK/AnimateToUnity) and the
// loadable atlas texture (`tx_uTex_fl_gacha_chara_name0N_00_0_C`, ColorRGBA DXT5 — alpha is in the texture, no
// combine needed), and rebuild the card hierarchy 1:1 as Unity UI:
//   * each AnPlaneParameter -> a UI Image (sprite cut from the atlas by the An2U UV rect; size = _size)
//   * each AnTextParameter  -> a UI Text (the costume title `[DressName]`)
//   * the `dum_charaname00` placeholder plane -> the character name as UI Text
//   * the card is a recursive child-motion tree (root motion -> child objects -> child motions) -> walked recursively
// The gold STARS come straight from the asset (`utx_ico_star00` x N), so the right rarity card = the right star count.
//
// IDA-grounded mapping (GameAssembly_rebased_fresh.dll):
//   AnMeshInfoParameter._GetUVList 0x1FC7D50  -> atlas rect = [_uvOffset, _uvOffset+_uvSize] (normalized; _rotated swaps)
//   AnMeshInfoParameter._CreateMesh 0x1FC72D0 -> quad display size = _size; _meshType==1 NineSlice (else quad)
//   AnKeyParameter._GetValue 0x1FC4C40        -> keyframe eval is plain linear lerp (clamped) -> the in-slide is linear
public class GachaFlashCard : MonoBehaviour
{
    public static bool UseFlashCard = true;     // GachaDirector falls back to the overlay nameplate if false
    public static GachaFlashCard Instance;

    // ---- tunables (calibrate the An2U-px card into our 1920x1080 UI; relative layout is data-exact) ----
    public static float CardScale = 0.42f;                       // An2U px -> UI px
    public static Vector2 CardAnchor = new Vector2(0.5f, 0.33f); // screen anchor (lower-centre, like the official)
    public static float PosYSign = 1f;                           // An2U +y vs UI +y (verify; flip to -1 if upside down)
    public static bool  AtlasFlipV = false;                      // sprite rect Y origin (false = bottom-left/Unity)
    public static float SlideInTime = 0.33f;
    public static float SlideFromX = 220f;                       // the "in" enters from the right (UI px)

    const string CardFmt = "uianimation/flash/gacha/pf_fl_gacha_chara_name0{0}_00";

    Canvas _canvas;
    RectTransform _cardRoot;
    Dictionary<string, AnMeshInfoParameter> _meshInfo;
    Texture2D _atlas;
    Material _addMat;                                            // additive material for Add-blend planes
    string _charaName, _dressTitle;
    AnMotionParameterGroup _mg;

    static UmaViewerMain Main => UmaViewerMain.Instance;

    public static GachaFlashCard Show(string charaName, string dressTitle, int rarityTier, int index, int total)
    {
        Hide();
        var go = new GameObject("_GachaFlashCard");
        Instance = go.AddComponent<GachaFlashCard>();
        if (!Instance.Build(charaName, dressTitle, rarityTier))
            Instance.FallbackPlate(charaName, dressTitle, rarityTier);   // safety: keep a card even if the asset path fails
        return Instance;
    }

    public static void Hide()
    {
        if (Instance != null) { Object.Destroy(Instance.gameObject); Instance = null; }
    }

    bool Build(string charaName, string dressTitle, int rarityTier)
    {
        _charaName = charaName; _dressTitle = dressTitle;
        int n = Mathf.Clamp(rarityTier, 1, 3) - 1;               // 1->name00, 2->name01, 3->name02
        string key = string.Format(CardFmt, n);
        if (Main == null || !Main.AbList.ContainsKey(key)) return false;
        GameObject pf = null; try { pf = Main.AbList[key].Get<GameObject>(); } catch { }
        if (pf == null) return false;

        var src = Instantiate(pf); src.SetActive(false);          // data source only (An2U engine not run)
        var root = src.GetComponentInChildren<AnRoot>(true);
        if (root == null || root._parameter == null || root._parameter._motionParameterGroup == null)
        { Object.Destroy(src); return false; }

        if (!BuildAtlas(root)) { Object.Destroy(src); return false; }

        // overlay canvas
        var cgo = new GameObject("canvas"); cgo.transform.SetParent(transform, false);
        _canvas = cgo.AddComponent<Canvas>(); _canvas.renderMode = RenderMode.ScreenSpaceOverlay; _canvas.sortingOrder = 30000;
        var scaler = cgo.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080);
        cgo.AddComponent<GraphicRaycaster>();

        var cardGo = new GameObject("card"); cardGo.transform.SetParent(cgo.transform, false);
        _cardRoot = cardGo.AddComponent<RectTransform>();
        _cardRoot.anchorMin = _cardRoot.anchorMax = CardAnchor; _cardRoot.pivot = new Vector2(0.5f, 0.5f);
        _cardRoot.anchoredPosition = Vector2.zero; _cardRoot.localScale = Vector3.one * CardScale;

        _mg = root._parameter._motionParameterGroup;
        var rootMot = _mg._motionParameterList[0];
        BuildMotion(rootMot, _cardRoot, 0);
        ReparentTextsOnTop();   // An2U _drawTextLater: name + title always render above the plate/ribbon

        Object.Destroy(src);
        StartCoroutine(SlideIn());
        return true;
    }

    // ---- atlas: cache the per-sprite An2U rect records + the color texture ----
    bool BuildAtlas(AnRoot root)
    {
        _meshInfo = new Dictionary<string, AnMeshInfoParameter>();
        var mpg = root._meshParameterGroup;
        if (mpg == null || mpg._meshParameterList == null) return false;
        foreach (var mp in mpg._meshParameterList)
        {
            if (mp == null || mp._meshParameterGroupList == null) continue;
            foreach (var grp in mp._meshParameterGroupList)
            {
                if (grp == null) continue;
                if (_atlas == null) _atlas = grp._textureSetColor as Texture2D;
                if (grp._meshInfoParameterList != null)
                    foreach (var mi in grp._meshInfoParameterList)
                        if (mi != null && !string.IsNullOrEmpty(mi._textureName) && !_meshInfo.ContainsKey(mi._textureName))
                            _meshInfo[mi._textureName] = mi;
            }
        }
        return _atlas != null && _meshInfo.Count > 0;
    }

    AnMotionParameter FindMotion(string id)
    {
        if (string.IsNullOrEmpty(id) || _mg == null) return null;
        foreach (var mo in _mg._motionParameterList) if (mo != null && mo._id == id) return mo;
        return null;
    }

    // ---- recursive build: planes + texts + nested child-motion objects ----
    void BuildMotion(AnMotionParameter mot, RectTransform parent, int depth)
    {
        if (mot == null || depth > 6) return;
        if (mot._planeParamList != null) foreach (var p in mot._planeParamList) AddPlane(p, parent);
        if (mot._textParamList != null) foreach (var t in mot._textParamList) AddText(t, parent);
        if (mot._objectParamList != null) foreach (var o in mot._objectParamList)
        {
            var node = NewNode(o, parent);
            var cm = FindMotion(o._childMotionID);
            if (cm != null) BuildMotion(cm, node, depth + 1);
        }
    }

    RectTransform NewNode(AnObjectParameterBase o, RectTransform parent)
    {
        var go = new GameObject(string.IsNullOrEmpty(o._objectName) ? "node" : o._objectName);
        var rt = go.AddComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(o._position.x, o._position.y * PosYSign);
        rt.localScale = new Vector3(o._scale.x == 0 ? 1 : o._scale.x, o._scale.y == 0 ? 1 : o._scale.y, 1);
        rt.localEulerAngles = new Vector3(0, 0, -o._rotate.z);
        return rt;
    }

    void AddPlane(AnPlaneParameter p, RectTransform parent)
    {
        string tex = (p._textureNameList != null && p._textureNameList.Count > 0) ? p._textureNameList[0] : null;

        // the character-name placeholder -> render the real name as text
        if (tex == "dum_charaname00") { AddCharaName(p, parent); return; }
        if (string.IsNullOrEmpty(tex) || !_meshInfo.TryGetValue(tex, out var mi)) return;
        // "base301B" = the diagonal "shouting" speed-line streaks: additive in-game, render as black clutter in 2D UI -> skip
        if (tex == "base301B") return;

        // Add-blend effect sprites have black backgrounds: alpha-blending them shows black boxes -> only render with
        // a real additive material; skip if none is available (the core Normal sprites carry the card).
        bool add = p._blendModeType == AnBlendModeTypes.Add;
        if (add && AddMat() == null) return;
        var col0 = MulColor(p._color, p._vertexColorList);
        // a near-black opaque plane in Normal mode is an additive-intended effect base -> would be a black box; skip
        if (!add && col0.a > 0.5f && (col0.r + col0.g + col0.b) < 0.06f) return;

        var sp = MakeSprite(mi);
        if (sp == null) return;
        var go = new GameObject(string.IsNullOrEmpty(p._objectName) ? tex : p._objectName);
        var rt = go.AddComponent<RectTransform>(); rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(p._position.x, p._position.y * PosYSign);
        rt.localScale = new Vector3(p._scale.x == 0 ? 1 : p._scale.x, p._scale.y == 0 ? 1 : p._scale.y, 1);
        // rotated atlas sprites are stored 90deg-turned: turn the quad back + use the region aspect
        rt.localEulerAngles = new Vector3(0, 0, -p._rotate.z + (mi._rotated ? 90f : 0f));
        rt.sizeDelta = mi._rotated ? new Vector2(p._size.y, p._size.x) : p._size;

        var img = go.AddComponent<Image>();
        img.sprite = sp;
        img.color = col0;
        img.raycastTarget = false;
        if (add) img.material = AddMat();
    }

    // An2U _drawTextLater: the name + costume title always draw above the plate/ribbon. Reparent every Text into a
    // top layer (keeping world position) so the gradient ribbon never covers them.
    void ReparentTextsOnTop()
    {
        var texts = _cardRoot.GetComponentsInChildren<Text>(true);
        if (texts.Length == 0) return;
        var layerGo = new GameObject("textLayer");
        var layer = layerGo.AddComponent<RectTransform>();
        layer.SetParent(_cardRoot, false);
        layer.anchorMin = layer.anchorMax = layer.pivot = new Vector2(0.5f, 0.5f);
        layer.anchoredPosition = Vector2.zero; layer.sizeDelta = Vector2.zero; layer.localScale = Vector3.one;
        layer.SetAsLastSibling();
        foreach (var t in texts) t.transform.SetParent(layer, true);  // keep world position
    }

    bool _nameAdded;
    void AddCharaName(AnObjectParameterBase host, RectTransform parent)
    {
        if (_nameAdded) return;   // the card has a 2nd "_add" glow-duplicate placeholder -> render the name only once
        _nameAdded = true;
        var go = new GameObject("charaName");
        var rt = go.AddComponent<RectTransform>(); rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(host._position.x, host._position.y * PosYSign);
        rt.sizeDelta = new Vector2(900, 150);
        var txt = go.AddComponent<Text>();
        txt.font = UIFont(); txt.fontSize = 72; txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter; txt.horizontalOverflow = HorizontalWrapMode.Overflow; txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.color = Color.white; txt.text = _charaName;
        txt.raycastTarget = false;
        AddOutline(go, new Color(0.13f, 0.15f, 0.32f, 1f), 3f);
    }

    void AddText(AnTextParameter t, RectTransform parent)
    {
        var go = new GameObject(string.IsNullOrEmpty(t._objectName) ? "text" : t._objectName);
        var rt = go.AddComponent<RectTransform>(); rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(t._position.x, t._position.y * PosYSign);
        rt.sizeDelta = t._size.x > 1 ? t._size : new Vector2(600, 100);
        var txt = go.AddComponent<Text>();
        txt.font = UIFont();
        txt.fontSize = t._fontSize > 0 ? Mathf.RoundToInt(t._fontSize * 0.7f) : 40;
        txt.alignment = TextAnchor.MiddleCenter; txt.horizontalOverflow = HorizontalWrapMode.Overflow; txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.color = t._textColor;
        txt.raycastTarget = false;
        // the only authored text on the card is the costume/sub-name -> the bracketed dress title
        txt.text = string.IsNullOrEmpty(_dressTitle) ? "" : $"[{_dressTitle}]";
        AddOutline(go, new Color(0.2f, 0.2f, 0.2f, 0.9f), 2f);
    }

    // ---- helpers ----
    Sprite MakeSprite(AnMeshInfoParameter mi)
    {
        if (_atlas == null) return null;
        float W = _atlas.width, H = _atlas.height;
        float w = mi._uvSize.x * W, h = mi._uvSize.y * H;
        float x = mi._uvOffset.x * W;
        float y = AtlasFlipV ? (H - mi._uvOffset.y * H - h) : (mi._uvOffset.y * H);
        var rect = new Rect(x, y, w, h);
        if (rect.width < 1 || rect.height < 1) return null;
        rect.x = Mathf.Clamp(rect.x, 0, W - 1); rect.y = Mathf.Clamp(rect.y, 0, H - 1);
        rect.width = Mathf.Min(rect.width, W - rect.x); rect.height = Mathf.Min(rect.height, H - rect.y);
        return Sprite.Create(_atlas, rect, new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    static Color MulColor(Color baseCol, List<Color> vtx)
    {
        if (vtx != null && vtx.Count > 0)
        {
            Color a = Color.clear; foreach (var c in vtx) a += c; a /= vtx.Count;
            return baseCol * a;
        }
        return baseCol;
    }

    Material AddMat()
    {
        if (_addMat != null) return _addMat;
        var sh = Shader.Find("Legacy Shaders/Particles/Additive") ?? Shader.Find("Mobile/Particles/Additive") ?? Shader.Find("Particles/Standard Unlit");
        if (sh != null) _addMat = new Material(sh);
        return _addMat;
    }

    static Font _font;
    static Font UIFont()
    {
        if (_font != null) return _font;
        var ui = UmaViewerUI.Instance;
        if (ui != null && ui.LiveSelectPrefab != null)
        {
            var t = ui.LiveSelectPrefab.GetComponentInChildren<Text>(true);
            if (t != null && t.font != null) { _font = t.font; return _font; }
        }
        _font = Font.CreateDynamicFontFromOSFont("Arial", 40);
        return _font;
    }

    static void AddOutline(GameObject go, Color c, float dist)
    {
        var o = go.AddComponent<Outline>(); o.effectColor = c; o.effectDistance = new Vector2(dist, -dist);
    }

    IEnumerator SlideIn()
    {
        if (_cardRoot == null) yield break;
        var cg = _cardRoot.gameObject.AddComponent<CanvasGroup>();
        float t = 0f;
        Vector2 to = Vector2.zero, from = new Vector2(SlideFromX, 0);
        while (t < SlideInTime && _cardRoot != null)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / SlideInTime));
            _cardRoot.anchoredPosition = Vector2.Lerp(from, to, k);
            cg.alpha = k;
            yield return null;
        }
        if (_cardRoot != null) { _cardRoot.anchoredPosition = to; cg.alpha = 1f; }
    }

    // fallback overlay card (only if the flash asset can't be loaded) — keeps the gacha working
    void FallbackPlate(string charaName, string dressTitle, int rarityTier)
    {
        var cgo = new GameObject("canvas"); cgo.transform.SetParent(transform, false);
        var canvas = cgo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 30000;
        var scaler = cgo.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080);
        var panel = new GameObject("plate"); panel.transform.SetParent(cgo.transform, false);
        var img = panel.AddComponent<Image>();
        img.color = rarityTier >= 3 ? new Color(1f, 0.84f, 0.2f, 0.9f) : rarityTier == 2 ? new Color(0.8f, 0.6f, 1f, 0.9f) : new Color(0.6f, 0.75f, 1f, 0.88f);
        var prt = panel.GetComponent<RectTransform>(); prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0.12f); prt.sizeDelta = new Vector2(820, 120);
        var tgo = new GameObject("t"); tgo.transform.SetParent(panel.transform, false);
        var txt = tgo.AddComponent<Text>(); txt.font = UIFont(); txt.fontSize = 44; txt.alignment = TextAnchor.MiddleCenter; txt.color = Color.white;
        string stars = new string('★', Mathf.Clamp(rarityTier, 1, 3));
        txt.text = (string.IsNullOrEmpty(dressTitle) ? "" : $"[{dressTitle}]\n") + $"{charaName}  {stars}";
        var trt = tgo.GetComponent<RectTransform>(); trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = trt.offsetMax = Vector2.zero;
        _cardRoot = prt;
    }

    void OnDestroy() { if (_addMat != null) Object.Destroy(_addMat); }
}
