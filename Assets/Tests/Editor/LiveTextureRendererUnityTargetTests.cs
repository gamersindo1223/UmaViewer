using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

[Category("Engine")]
public class LiveTextureRendererUnityTargetTests
{
    [Test]
    public void MaterialLease_PreservesSharedSlotsAndBothPropertyBlocksAndReleasesClone()
    {
        var shader = Shader.Find("Standard");
        Assert.That(shader, Is.Not.Null);
        var original = new Material(shader);
        var other = new Material(shader);
        var go = new GameObject("Explicit bound slot");
        var renderer = go.AddComponent<MeshRenderer>();
        Material clone = null;
        LiveTextureAnimationMaterialTarget target = null;
        try
        {
            original.mainTextureScale = new Vector2(2, 3);
            original.mainTextureOffset = new Vector2(0.1f, 0.2f);
            renderer.sharedMaterials = new[] { other, original };
            var global = new MaterialPropertyBlock();
            global.SetFloat("_SentinelGlobal", 12);
            renderer.SetPropertyBlock(global);
            var slot = new MaterialPropertyBlock();
            slot.SetFloat("_SentinelSlot", 34);
            slot.SetVector("_MainTex_ST", new Vector4(9, 8, 7, 6));
            renderer.SetPropertyBlock(slot, 1);
            target = new LiveTextureAnimationMaterialTarget(renderer, 1);
            target.BeginFrame();
            Assert.That(target.Apply(new TextureAnimationUpdateInfo { textureNameEmpty = true,
                tiling = new Vector2(4, 5), offset = new Vector2(-0.3f, 0.4f) }, false), Is.True);
            clone = renderer.sharedMaterials[1];
            Assert.That(clone, Is.Not.SameAs(original));
            Assert.That(renderer.sharedMaterials[0], Is.SameAs(other));
            Assert.That(original.mainTextureScale, Is.EqualTo(new Vector2(2, 3)));
            Assert.That(clone.mainTextureScale, Is.EqualTo(new Vector2(4, 5)));
            renderer.GetPropertyBlock(global);
            renderer.GetPropertyBlock(slot, 1);
            Assert.That(global.GetFloat("_SentinelGlobal"), Is.EqualTo(12));
            Assert.That(slot.GetFloat("_SentinelSlot"), Is.EqualTo(34));
            Assert.That(slot.GetVector("_MainTex_ST"), Is.EqualTo(new Vector4(9, 8, 7, 6)));
            target.BeginFrame();
            Assert.That(clone.mainTextureScale, Is.EqualTo(new Vector2(2, 3)));
            target.Restore();
            Assert.That(renderer.sharedMaterials[1], Is.SameAs(original));
            target.Dispose();
            Assert.That(clone == null, Is.True);
        }
        finally
        {
            target?.Dispose();
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(original);
            Object.DestroyImmediate(other);
        }
    }

    [Test]
    public void MaterialLease_NamedPropertyAndMovieForcedMainMatchNativeAndDoNotStealSlot()
    {
        var shader = Shader.Find("Standard");
        Assert.That(shader, Is.Not.Null);
        var original = new Material(shader);
        var replacement = new Material(shader);
        var go = new GameObject("Explicit bound material");
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = original;
        LiveTextureAnimationMaterialTarget target = null;
        try
        {
            target = new LiveTextureAnimationMaterialTarget(renderer, 0);
            var info = new TextureAnimationUpdateInfo { textureName = "_DetailAlbedoMap", textureNameEmpty = false,
                tiling = new Vector2(3, 4), offset = new Vector2(0.2f, -0.3f), textureID = 999 };
            target.BeginFrame();
            Assert.That(target.Apply(info, false), Is.True);
            Assert.That(renderer.sharedMaterial.GetTextureScale("_DetailAlbedoMap"), Is.EqualTo(info.tiling));
            Assert.That(renderer.sharedMaterial.mainTextureScale, Is.EqualTo(Vector2.one));
            target.BeginFrame();
            Assert.That(target.Apply(info, true), Is.True);
            Assert.That(renderer.sharedMaterial.mainTextureScale, Is.EqualTo(info.tiling));
            renderer.sharedMaterial = replacement; // another owner is now responsible for this slot
            Assert.That(target.Apply(info, false), Is.False);
            target.Dispose();
            Assert.That(renderer.sharedMaterial, Is.SameAs(replacement));
        }
        finally
        {
            target?.Dispose();
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(original);
            Object.DestroyImmediate(replacement);
        }
    }

    [Test]
    public void RendererLease_OnlyChangesEnabledEvenForInactiveObjectsAndRestoresOriginalFalse()
    {
        var go = new GameObject("Hidden authored renderer");
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.enabled = false;
        go.SetActive(false);
        try
        {
            using (var target = new LiveRendererEnabledTarget(renderer))
            {
                Assert.That(target.Apply(true), Is.True);
                Assert.That(renderer.enabled, Is.True);
                Assert.That(go.activeSelf, Is.False);
            }
            Assert.That(renderer.enabled, Is.False);
        }
        finally { Object.DestroyImmediate(go); }
    }
}
