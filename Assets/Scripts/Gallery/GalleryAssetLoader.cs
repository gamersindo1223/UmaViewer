using AnimateToUnity;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Page-scoped local texture leases for the Gallery. Nothing is downloaded here: a missing
/// bundle is reported so the panel can offer an explicit download. Sprites are owned by this
/// loader and destroyed when a page or selection is cleared.
/// </summary>
public sealed class GalleryAssetLoader : IDisposable
{
    readonly IReadOnlyDictionary<string, UmaDatabaseEntry> assets;
    readonly List<Sprite> pageSprites = new List<Sprite>();
    readonly List<Sprite> selectionSprites = new List<Sprite>();
    readonly Dictionary<string, Sprite> pageCache = new Dictionary<string, Sprite>(StringComparer.Ordinal);
    AnLocalAssets page;
    AnLocalAssets selection;
    bool disposed;

    public GalleryAssetLoader(IReadOnlyDictionary<string, UmaDatabaseEntry> assets)
    {
        this.assets = assets ?? throw new ArgumentNullException(nameof(assets));
    }

    public bool TryLoadPage(string assetName, out Sprite sprite, out string error)
    {
        if (pageCache.TryGetValue(assetName ?? string.Empty, out sprite))
        {
            error = null;
            return true;
        }
        return TryLoad(ref page, assetName, pageSprites, pageCache, out sprite, out error);
    }

    public bool TryLoadSelection(string assetName, out Sprite sprite, out string error)
    {
        ClearSelection();
        return TryLoad(ref selection, assetName, selectionSprites, null, out sprite, out error);
    }

    bool TryLoad(ref AnLocalAssets local, string assetName, List<Sprite> sprites,
        Dictionary<string, Sprite> cache, out Sprite sprite, out string error)
    {
        sprite = null;
        error = null;
        if (disposed)
        {
            error = "The gallery loader is disposed.";
            return false;
        }
        if (string.IsNullOrEmpty(assetName))
        {
            error = "No asset name.";
            return false;
        }

        try
        {
            if (local == null) local = new AnLocalAssets(assets);
            var entry = local.Resolve(assetName);
            var bundle = local.Load(entry);
            string leaf = assetName.Substring(assetName.LastIndexOf('/') + 1);
            var texture = bundle.LoadAsset<Texture2D>(leaf);
            if (!texture)
                texture = bundle.LoadAllAssets<Texture2D>().FirstOrDefault(candidate => candidate && candidate.name == leaf);
            if (!texture)
                texture = bundle.LoadAllAssets<Texture2D>().FirstOrDefault();
            if (!texture)
            {
                error = "No Texture2D in " + assetName;
                return false;
            }

            sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100);
            sprite.name = leaf;
            sprites.Add(sprite);
            if (cache != null) cache[assetName] = sprite;
            return true;
        }
        catch (Exception exception)
        {
            error = exception.Message;
            return false;
        }
    }

    public void ClearPage()
    {
        DestroySprites(pageSprites);
        pageCache.Clear();
        page?.Dispose();
        page = null;
    }

    public void ClearSelection()
    {
        DestroySprites(selectionSprites);
        selection?.Dispose();
        selection = null;
    }

    static void DestroySprites(List<Sprite> sprites)
    {
        for (int i = sprites.Count - 1; i >= 0; i--)
        {
            if (!sprites[i]) continue;
            if (Application.isPlaying) UnityEngine.Object.Destroy(sprites[i]);
            else UnityEngine.Object.DestroyImmediate(sprites[i]);
        }
        sprites.Clear();
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        ClearPage();
        ClearSelection();
    }
}
