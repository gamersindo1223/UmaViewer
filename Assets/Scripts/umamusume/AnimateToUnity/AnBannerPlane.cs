using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace AnimateToUnity
{
    internal sealed class AnBannerPlane : IDisposable
    {
        readonly GameObject root;
        readonly Mesh mesh;
        readonly Material material;
        readonly MeshRenderer renderer;
        readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
        readonly AnPlaneParameter parameter;
        readonly AnMeshInfoParameter[] meshes;
        readonly Texture[] textures;
        readonly Vector3[] vertices = new Vector3[4];
        readonly Vector2[] uv = new Vector2[4];
        readonly Color[] colors = new Color[4];
        readonly Texture[] replacements;

        public AnBannerPlane(Transform parent, AnPlaneParameter parameter,
            IReadOnlyDictionary<string, (AnMeshInfoParameter mesh, AnMeshInfoParameterGroup group)> atlas,
            Shader shader, string sortingLayer, int order, int blend, int layer, bool writeAlpha, int stencil, int stencilCompare)
        {
            this.parameter = parameter;
            if (parameter._textureNameList == null || parameter._textureNameList.Count == 0)
                throw new InvalidDataException("Plane has no authored atlas entry: " + parameter._objectName);
            meshes = new AnMeshInfoParameter[parameter._textureNameList.Count]; textures = new Texture[meshes.Length];
            replacements = new Texture[meshes.Length];
            for (int i = 0; i < meshes.Length; i++)
            {
                if (!atlas.TryGetValue(parameter._textureNameList[i], out var item))
                    throw new InvalidDataException("Missing native atlas entry " + parameter._textureNameList[i]);
                if (item.mesh._meshType != 0 || item.group._textureSetAlpha != null || item.group._textureCombinationType != 3)
                    throw new NotSupportedException("Banner renderer supports authored ordinary RGBA atlas planes only.");
                if (item.group._textureSetColor == null) throw new InvalidDataException("Native atlas texture is missing.");
                meshes[i] = item.mesh; textures[i] = item.group._textureSetColor;
            }
            if (parameter._fullNineSlice || (parameter._uvColorList?.Count ?? 0) != 0 || (parameter._uvAlphaList?.Count ?? 0) != 0)
                throw new NotSupportedException("Nine-slice/custom UV plane is outside the banner subset.");
            root = new GameObject(parameter._objectName, typeof(MeshFilter), typeof(MeshRenderer));
            root.layer = layer; root.transform.SetParent(parent, false);
            mesh = new Mesh { name = "Owned native banner quad" }; mesh.MarkDynamic();
            mesh.vertices = vertices; mesh.triangles = new[] { 0, 1, 2, 0, 3, 1 };
            root.GetComponent<MeshFilter>().sharedMesh = mesh;
            renderer = root.GetComponent<MeshRenderer>(); renderer.sortingLayerName = sortingLayer; renderer.sortingOrder = order;
            renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off; renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            material = new Material(shader) { name = "Owned native banner " + (blend == 1 ? "add" : "normal") };
            material.SetFloat("_DstBlend", blend == 1 ? (int)BlendMode.One : (int)BlendMode.OneMinusSrcAlpha);
            bool mask = parameter._objectType == 7; // AnObjectTypes.StencilAlphaMask, dump.cs.
            // AnUtility.GetStencilCompareType 0x1ED0B80: writers always pass; readers
            // outside the root's stencil reference use Equal; unmasked planes keep root comparison.
            int comparison = mask ? (int)CompareFunction.Always : stencil != 0 ? (int)CompareFunction.Equal
                : stencilCompare == -1 ? (int)CompareFunction.Disabled : stencilCompare;
            material.SetFloat("_Stencil", stencil);
            material.SetFloat("_StencilComp", comparison);
            material.SetFloat("_StencilOp", mask ? (int)StencilOp.Replace : (int)StencilOp.Keep);
            material.SetFloat("_StencilAlphaMask", mask ? 1 : 0);
            // resources.assets path 736: no color writes; texture alpha alone controls coverage.
            // Other native plane shaders preserve destination alpha via Zero/One separate blending.
            material.SetFloat("_ColorMask", mask ? 0 : 15); renderer.sharedMaterial = material;
        }
        public bool SetTexture(string name, Texture texture)
        {
            bool matched = false;
            for (int i = 0; i < replacements.Length; i++)
                if (parameter._textureNameList[i] == name) { replacements[i] = texture; matched = true; }
            return matched;
        }
        public void Evaluate(Matrix4x4 matrix, float time, Color color, Color offset, bool visible)
        {
            renderer.enabled = visible;
            if (!visible) return;
            int index = AnTimeline.TextureIndex(parameter, time);
            var data = meshes[index];
            Texture replacement = replacements[index];
            // AnMeshInfoParameter._CreateMesh 0x1FC72D0 / CreatePlane 0x1ED0EE0:
            // mesh is centered; _offset is export trim metadata, not an additional runtime translation.
            float x = data._size.x / 2f, y = data._size.y / 2f;
            vertices[0] = matrix.MultiplyPoint3x4(new Vector3(-x, -y, 0));
            vertices[1] = matrix.MultiplyPoint3x4(new Vector3(x, y, 0));
            vertices[2] = matrix.MultiplyPoint3x4(new Vector3(x, -y, 0));
            vertices[3] = matrix.MultiplyPoint3x4(new Vector3(-x, y, 0));
            Vector2 a = replacement != null ? Vector2.zero : data._uvOffset;
            Vector2 b = a + (replacement != null ? Vector2.one : data._uvSize);
            if (data._rotated && replacement == null)
            { uv[0] = new Vector2(a.x, b.y); uv[1] = new Vector2(b.x, a.y); uv[2] = a; uv[3] = b; }
            else
            { uv[0] = a; uv[1] = b; uv[2] = new Vector2(b.x, a.y); uv[3] = new Vector2(a.x, b.y); }
            for (int i = 0; i < 4; i++) colors[i] = parameter._vertexColorList != null && i < parameter._vertexColorList.Count
                ? parameter._vertexColorList[i] : Color.white;
            mesh.vertices = vertices; mesh.uv = uv; mesh.colors = colors; mesh.RecalculateBounds();
            // Nameplate/comment Setup 0x3211A90/0x3210220 -> FlashPlayer.SetTexture 0x456A040 passes keepSize=true.
            // Replacement dimensions must not multiply the already-scaled 16px dummy name quad again.
            properties.SetTexture("_MainTex", replacement != null ? replacement : textures[index]);
            properties.SetColor("_MultiplyColor", color); properties.SetColor("_ColorOffset", offset);
            renderer.SetPropertyBlock(properties);
        }
        public void Dispose()
        {
            if (root != null) root.SetActive(false);
            AnBannerText.Destroy(root); AnBannerText.Destroy(mesh); AnBannerText.Destroy(material);
        }
    }
}
