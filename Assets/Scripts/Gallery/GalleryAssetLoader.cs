using AnimateToUnity;
using System;
using System.Collections.Generic;
using System.IO;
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
    readonly List<Texture2D> pageTextures = new List<Texture2D>();
    readonly List<Texture2D> selectionTextures = new List<Texture2D>();
    readonly Dictionary<string, Sprite> pageCache = new Dictionary<string, Sprite>(StringComparer.Ordinal);
    AnLocalAssets page;
    AnLocalAssets selection;
    readonly Dictionary<string, bool> localCache = new Dictionary<string, bool>(StringComparer.Ordinal);
    bool disposed;

    public GalleryAssetLoader(IReadOnlyDictionary<string, UmaDatabaseEntry> assets)
    {
        this.assets = assets ?? throw new ArgumentNullException(nameof(assets));
    }

    public bool IsLocal(string assetName)
    {
        if (disposed || string.IsNullOrEmpty(assetName)) return false;
        return IsLocal(assetName, new HashSet<string>(StringComparer.Ordinal));
    }

    bool IsLocal(string assetName, HashSet<string> visiting)
    {
        if (localCache.TryGetValue(assetName, out bool cached)) return cached;
        if (!visiting.Add(assetName)) return true;

        bool available = false;
        if (assets.TryGetValue(assetName, out var entry) && entry != null)
        {
            try
            {
                if (UmaAssetManager.instance != null && UmaAssetManager.Exist(entry)) available = true;
                else if (File.Exists(entry.Path))
                {
                    available = true;
                    foreach (string prerequisite in (entry.Prerequisites ?? string.Empty).Split(';'))
                    {
                        if (string.IsNullOrWhiteSpace(prerequisite)) continue;
                        if (IsLocal(prerequisite.Trim(), visiting)) continue;
                        available = false;
                        break;
                    }
                }
            }
            catch (Exception) { available = false; }
        }

        visiting.Remove(assetName);
        localCache[assetName] = available;
        return available;
    }

    public void ClearLocalCache() => localCache.Clear();

    public bool TryLoadPage(string assetName, out Sprite sprite, out string error)
    {
        if (pageCache.TryGetValue(assetName ?? string.Empty, out sprite))
        {
            error = null;
            return true;
        }
        return TryLoad(ref page, assetName, StoryStillRenderer.ThumbnailMaxDimension,
            pageSprites, pageTextures, pageCache, out sprite, out error);
    }

    public bool TryLoadSelection(string assetName, out Sprite sprite, out string error)
    {
        ClearSelection();
        return TryLoad(ref selection, assetName, StoryStillRenderer.DefaultMaxDimension,
            selectionSprites, selectionTextures, null, out sprite, out error);
    }

    bool TryLoad(ref AnLocalAssets local, string assetName, int stillMaxDimension,
        List<Sprite> sprites, List<Texture2D> ownedTextures,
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
            {
                var prefab = bundle.LoadAsset<GameObject>(leaf)
                    ?? bundle.LoadAllAssets<GameObject>().FirstOrDefault(candidate => candidate && candidate.name == leaf);
                if (prefab != null)
                {
                    if (StoryStillRenderer.TryRenderPrefab(prefab, stillMaxDimension, out var rendered, out string renderError) && rendered)
                    {
                        ownedTextures.Add(rendered);
                        texture = rendered;
                    }
                    else
                    {
                        error = string.IsNullOrEmpty(renderError)
                            ? "GameObject prefab has no 2D preview renderer: " + assetName
                            : renderError;
                        return false;
                    }
                }
            }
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
        DestroyObjects(pageSprites);
        DestroyObjects(pageTextures);
        pageCache.Clear();
        page?.Dispose();
        page = null;
    }

    public void ClearSelection()
    {
        DestroyObjects(selectionSprites);
        DestroyObjects(selectionTextures);
        selection?.Dispose();
        selection = null;
    }

    static void DestroyObjects<T>(List<T> items) where T : UnityEngine.Object
    {
        for (int i = items.Count - 1; i >= 0; i--)
        {
            if (!items[i]) continue;
            if (Application.isPlaying) UnityEngine.Object.Destroy(items[i]);
            else UnityEngine.Object.DestroyImmediate(items[i]);
        }
        items.Clear();
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        ClearPage();
        ClearSelection();
        localCache.Clear();
    }
}
