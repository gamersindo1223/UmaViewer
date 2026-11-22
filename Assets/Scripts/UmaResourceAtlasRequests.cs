using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

/// <summary>Owns late binding for the viewer's actual Resources sprite atlases.</summary>
public sealed class UmaResourceAtlasRequests : IDisposable
{
    readonly Func<SpriteAtlas[]> load;
    readonly Action<Action<string, Action<SpriteAtlas>>> unsubscribe;
    Dictionary<string, SpriteAtlas> atlases;
    bool disposed, loading;
    static UmaResourceAtlasRequests runtime;

    public UmaResourceAtlasRequests(Func<SpriteAtlas[]> load,
        Action<Action<string, Action<SpriteAtlas>>> subscribe,
        Action<Action<string, Action<SpriteAtlas>>> unsubscribe)
    {
        this.load = load ?? throw new ArgumentNullException(nameof(load));
        this.unsubscribe = unsubscribe ?? throw new ArgumentNullException(nameof(unsubscribe));
        if (subscribe == null) throw new ArgumentNullException(nameof(subscribe));
        subscribe(Request);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetRuntime()
    {
        runtime?.Dispose();
        runtime = null;
        Application.quitting -= ResetRuntime;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void InitializeRuntime()
    {
        ResetRuntime();
        // Resources path is authored by Common_Atlas.spriteatlas; loading only this path avoids
        // recursively importing unrelated legacy prefabs and type trees from all Resources.
        runtime = new UmaResourceAtlasRequests(() =>
        {
            var atlas = Resources.Load<SpriteAtlas>("UI/Common/Common_Atlas");
            return new[] { atlas };
        },
            handler => SpriteAtlasManager.atlasRequested += handler,
            handler => SpriteAtlasManager.atlasRequested -= handler);
        Application.quitting += ResetRuntime;
    }

    public bool TryRegister(string tag, Action<SpriteAtlas> register)
    {
        if (disposed) throw new ObjectDisposedException(nameof(UmaResourceAtlasRequests));
        if (tag == null) throw new ArgumentNullException(nameof(tag));
        if (register == null) throw new ArgumentNullException(nameof(register));
        if (atlases == null)
        {
            if (loading) throw new InvalidOperationException("Recursive Resources sprite atlas request: " + tag);
            loading = true;
            try
            {
                var found = new Dictionary<string, SpriteAtlas>(StringComparer.Ordinal);
                foreach (var atlas in load() ?? throw new InvalidOperationException("Resources atlas inventory is unavailable."))
                {
                    if (atlas == null || string.IsNullOrEmpty(atlas.tag))
                        throw new InvalidOperationException("Resources contains an invalid sprite atlas.");
                    if (found.ContainsKey(atlas.tag))
                        throw new InvalidOperationException("Resources contains duplicate sprite atlas tag: " + atlas.tag);
                    found.Add(atlas.tag, atlas);
                }
                atlases = found;
            }
            finally { loading = false; }
        }
        // A foreign subscriber may own a non-Resources atlas. Do not fabricate a registration
        // or throw on its behalf; callers can explicitly distinguish an unowned tag via false.
        if (!atlases.TryGetValue(tag, out var value)) return false;
        if (value == null) throw new InvalidOperationException("The owned Resources atlas was released: " + tag);
        register(value);
        return true;
    }

    void Request(string tag, Action<SpriteAtlas> register) => TryRegister(tag, register);

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        unsubscribe(Request);
        atlases?.Clear();
        atlases = null;
        // Resources assets are borrowed. A scene or another subscriber can still use them.
    }
}
