using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AnimateToUnity
{
    internal sealed class AnBannerText : IDisposable
    {
        readonly GameObject root;
        readonly List<Material> materials = new List<Material>();
        readonly List<(Renderer renderer, MaterialPropertyBlock block, Vector3 offset)> renderers = new List<(Renderer, MaterialPropertyBlock, Vector3)>();
        readonly TextMesh main;
        readonly List<TextMesh> copies = new List<TextMesh>();
        readonly AnTextParameter parameter;
        readonly Vector3 anchorPosition;
        bool fontCallback;

        public AnBannerText(Transform parent, AnTextParameter parameter, Font font,
            AnNativeFontSettings settings, Shader shader, string sortingLayer, int order, int layer, bool writeAlpha)
        {
            this.parameter = parameter;
            if (font == null || settings == null) throw new InvalidOperationException("Native title font/settings unavailable.");
            var face = settings.Find(parameter._fontName);
            if (face == null) throw new InvalidDataException("No native font mapping for " + parameter._fontName);
            var size = face.ForSize(parameter._fontSize);
            if (size == null) throw new InvalidDataException("No native font size metrics for " + parameter._fontName);
            if (parameter._useFit || parameter._useWrap || !string.IsNullOrEmpty(parameter._gradationStartObjectName)
                || !string.IsNullOrEmpty(parameter._gradationEndObjectName))
                throw new NotSupportedException("Native title wrapping/gradation lies outside the nameplate subset.");
            root = new GameObject(parameter._objectName + " (native text)"); root.layer = layer; root.transform.SetParent(parent, false);
            try
            {
                // AnUtilityText 0x1EE7EF0 positions a TextMesh anchor within the authored rectangle.
                int anchor = (int)parameter._anchor;
                float x = anchor % 3 == 0 ? -parameter._size.x / 2 + size.Left
                    : anchor % 3 == 1 ? size.Center : parameter._size.x / 2 + size.Right;
                float y = anchor < 3 ? parameter._size.y / 2 + size.Upper
                    : anchor < 6 ? size.Middle : -parameter._size.y / 2 + size.Lower;
                anchorPosition = new Vector3(x, y, 0);
                main = Make("Main", parameter._textColor, 0, Vector3.zero);
                if (parameter._textMeshType == 1 || parameter._textMeshType == 3)
                {
                    float angle = -parameter._shadowAngle * Mathf.Deg2Rad;
                    copies.Add(Make("Shadow", parameter._shadowColor, -2,
                        new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * parameter._shadowOffset));
                }
                if (parameter._textMeshType == 2 || parameter._textMeshType == 3)
                {
                    int quality = settings.OutlineQuality(face, parameter);
                    if (quality <= 0 || quality > 256) throw new InvalidDataException("Unsupported native outline quality.");
                    for (int i = 0; i < quality; i++)
                    {
                        // AnText._UpdatePosition 0x1FD3390: half-step angular phase; no synthetic UI Outline.
                        float angle = (i + .5f) * (2 * Mathf.PI / quality);
                        copies.Add(Make("Outline" + i, parameter._outlineColor, -1,
                            new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * parameter._outlineOffset));
                    }
                }
                SetText(parameter._text);
                Font.textureRebuilt += OnFontTextureRebuilt; fontCallback = true;
            }
            catch { Dispose(); throw; }

            TextMesh Make(string name, Color color, int sortOffset, Vector3 offset)
            {
                var go = new GameObject(name, typeof(TextMesh)); go.layer = layer; go.transform.SetParent(root.transform, false);
                go.transform.localPosition = Vector3.zero;
                var text = go.GetComponent<TextMesh>(); text.font = font;
                // AnValue.DefaultCharacterSize = 10 (0x1FC1D10), _UpdateTextMesh 0x1FD44C0.
                text.characterSize = 10f; text.fontSize = parameter._fontSize + size.SizeOffset;
                text.fontStyle = parameter._fontStyle; text.anchor = parameter._anchor; text.alignment = parameter._alignment;
                text.lineSpacing = parameter._lineSpace + size.LineSpace; text.richText = false; text.color = color;
                var renderer = go.GetComponent<MeshRenderer>();
                var material = new Material(shader) { name = "Owned native title material" };
                material.SetFloat("_TextMode", 1); material.SetFloat("_DstBlend", 10);
                material.SetFloat("_ColorMask", 15); // Native shader default; separate alpha blend preserves destination alpha.
                materials.Add(material); renderer.sharedMaterial = material;
                renderer.sortingLayerName = sortingLayer; renderer.sortingOrder = order + sortOffset;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; renderer.receiveShadows = false;
                renderers.Add((renderer, new MaterialPropertyBlock(), offset));
                return text;
            }
        }
        public void SetText(string value)
        {
            string textValue = value ?? "";
            main.font.RequestCharactersInTexture(textValue, main.fontSize, main.fontStyle);
            main.text = textValue;
            foreach (var text in copies) text.text = textValue;
        }
        public void Evaluate(Matrix4x4 matrix, Color color, Color offset, bool visible)
        {
            root.SetActive(visible);
            if (!visible) return;
            // Nested nonuniform scales + rotations can shear even without explicit shear keys.
            // Upload the exact affine matrix; decomposing it to lossyScale would distort native glyph placement.
            root.transform.localPosition = Vector3.zero;
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = Vector3.one;
            var texture = main.font.material.mainTexture;
            foreach (var item in renderers)
            {
                item.block.SetTexture("_MainTex", texture);
                Matrix4x4 glyphMatrix = matrix * Matrix4x4.Translate(anchorPosition + item.offset);
                item.block.SetMatrix("_TextMatrix", glyphMatrix);
                // The GPU transforms glyphs, so CPU frustum bounds need the same full affine transform.
                item.renderer.ResetLocalBounds();
                Bounds bounds = item.renderer.localBounds;
                Vector3 extents = bounds.extents;
                Vector3 x = glyphMatrix.MultiplyVector(new Vector3(extents.x, 0, 0));
                Vector3 y = glyphMatrix.MultiplyVector(new Vector3(0, extents.y, 0));
                Vector3 z = glyphMatrix.MultiplyVector(new Vector3(0, 0, extents.z));
                var transformed = new Vector3(Mathf.Abs(x.x) + Mathf.Abs(y.x) + Mathf.Abs(z.x),
                    Mathf.Abs(x.y) + Mathf.Abs(y.y) + Mathf.Abs(z.y), Mathf.Abs(x.z) + Mathf.Abs(y.z) + Mathf.Abs(z.z));
                item.renderer.localBounds = new Bounds(glyphMatrix.MultiplyPoint3x4(bounds.center), transformed * 2);
                item.block.SetColor("_MultiplyColor", color); item.block.SetColor("_ColorOffset", offset);
                item.renderer.SetPropertyBlock(item.block);
            }
        }
        void OnFontTextureRebuilt(Font changed)
        {
            if (main == null || changed != main.font) return;
            foreach (var item in renderers)
            {
                item.block.SetTexture("_MainTex", changed.material.mainTexture);
                item.renderer.SetPropertyBlock(item.block);
            }
        }
        public void Dispose()
        {
            if (fontCallback) { Font.textureRebuilt -= OnFontTextureRebuilt; fontCallback = false; }
            if (root != null) { root.SetActive(false); Destroy(root); }
            foreach (var material in materials) Destroy(material);
            materials.Clear(); renderers.Clear();
        }
        internal static void Destroy(UnityEngine.Object obj)
        {
            if (obj == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(obj); else UnityEngine.Object.DestroyImmediate(obj);
        }
    }
}
