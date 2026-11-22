using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    /// <summary>
    /// Reflection writes share RendererMaterialLease's exact slot instance. This records
    /// only properties actually written by reflection, and restores only its last value.
    /// A later material/channel owner is never reverted merely because this owner leaves.
    /// </summary>
    public sealed class LiveNativeReflectionMaterialState : IDisposable
    {
        enum Kind { Float, Vector, Color, Texture }
        sealed class Value
        {
            internal Kind Kind;
            internal object Previous, Applied;
        }
        readonly Material material;
        readonly Func<bool> isCurrent;
        readonly Dictionary<int, Value> values = new Dictionary<int, Value>();
        bool disposed;
        public Material Material => material;
        public LiveNativeReflectionMaterialState(RendererMaterialLease lease)
        {
            if (lease == null || !lease.IsAlive) throw new ArgumentException("A current renderer-slot lease is required.", nameof(lease));
            material = lease.Material; isCurrent = () => lease.IsAlive;
        }
        public void SetFloat(int property, float value) => Set(property, Kind.Float, value);
        public void SetFloat(string property, float value) => SetFloat(Shader.PropertyToID(property), value);
        public void SetVector(int property, Vector4 value) => Set(property, Kind.Vector, value);
        public void SetVector(string property, Vector4 value) => SetVector(Shader.PropertyToID(property), value);
        public void SetColor(int property, Color value) => Set(property, Kind.Color, value);
        public void SetColor(string property, Color value) => SetColor(Shader.PropertyToID(property), value);
        public void SetTexture(int property, Texture value) => Set(property, Kind.Texture, value);
        public void SetTexture(string property, Texture value) => SetTexture(Shader.PropertyToID(property), value);
        object Read(int property, Kind kind)
        {
            switch (kind)
            {
                case Kind.Float: return material.GetFloat(property);
                case Kind.Vector: return material.GetVector(property);
                case Kind.Color: return material.GetColor(property);
                case Kind.Texture: return material.GetTexture(property);
                default: throw new InvalidOperationException();
            }
        }
        void Write(int property, Kind kind, object value)
        {
            switch (kind)
            {
                case Kind.Float: material.SetFloat(property, (float)value); break;
                case Kind.Vector: material.SetVector(property, (Vector4)value); break;
                case Kind.Color: material.SetColor(property, (Color)value); break;
                case Kind.Texture: material.SetTexture(property, (Texture)value); break;
            }
        }
        static bool Same(object a, object b, Kind kind)
            => kind == Kind.Texture ? ReferenceEquals(a, b) : Equals(a, b);
        void Set(int property, Kind kind, object value)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeReflectionMaterialState));
            if (material == null || !isCurrent()) throw new InvalidOperationException("Reflection renderer-slot lease was replaced.");
            object current = Read(property, kind);
            if (!values.TryGetValue(property, out var entry))
            { entry = new Value { Kind = kind, Previous = current }; values.Add(property, entry); }
            else
            {
                if (entry.Kind != kind) throw new InvalidOperationException("Reflection property type changed.");
                if (!Same(current, entry.Applied, kind)) entry.Previous = current;
            }
            Write(property, kind, value); entry.Applied = value;
        }
        public void ApplyTemplate(RendererMaterialLease lease, Material template, Shader sourceShader)
        {
            if (lease == null || !lease.IsAlive || lease.Material != material || template == null || sourceShader == null)
                throw new InvalidOperationException("Exact current water material/template/source required.");
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeReflectionMaterialState));
            if (previousShader == null) { previousShader = material.shader; previousQueue = material.renderQueue; }
            else
            {
                if (material.shader != appliedShader) previousShader = material.shader;
                if (material.renderQueue != appliedQueue) previousQueue = material.renderQueue;
            }
            // Template identity is coordinated by RendererMaterialLease; preserve and track
            // every authored value it changes, including normal texture/ST and keywords.
            var before = new Dictionary<int, (Kind kind, object value)>();
            var shader = template.shader;
            for (int i = 0; i < shader.GetPropertyCount(); i++)
            {
                int id = shader.GetPropertyNameId(i); var type = shader.GetPropertyType(i);
                Kind kind = type == ShaderPropertyType.Texture ? Kind.Texture : type == ShaderPropertyType.Vector ? Kind.Vector
                    : type == ShaderPropertyType.Color ? Kind.Color : Kind.Float;
                if (material.HasProperty(id)) before[id] = (kind, Read(id, kind));
                if (kind == Kind.Texture && material.HasProperty(id))
                {
                    string name = shader.GetPropertyName(i); textureTransforms[name] = (material.GetTextureScale(name), material.GetTextureOffset(name), template.GetTextureScale(name), template.GetTextureOffset(name));
                }
            }
            previousKeywords = material.shaderKeywords;
            lease.ApplyNativeTemplate(template); material.shader = sourceShader;
            appliedShader = sourceShader; appliedQueue = material.renderQueue; appliedKeywords = material.shaderKeywords;
            foreach (var pair in before)
                values[pair.Key] = new Value { Kind = pair.Value.kind, Previous = pair.Value.value, Applied = Read(pair.Key, pair.Value.kind) };
        }
        Shader previousShader, appliedShader;
        int previousQueue, appliedQueue;
        string[] previousKeywords, appliedKeywords;
        readonly Dictionary<string, (Vector2 scale, Vector2 offset, Vector2 appliedScale, Vector2 appliedOffset)> textureTransforms
            = new Dictionary<string, (Vector2, Vector2, Vector2, Vector2)>();
        static bool SameKeywords(string[] a, string[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            var set = new HashSet<string>(a, StringComparer.Ordinal); return set.SetEquals(b);
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            if (material != null && isCurrent())
            {
                foreach (var pair in values)
                    if (Same(Read(pair.Key, pair.Value.Kind), pair.Value.Applied, pair.Value.Kind))
                        Write(pair.Key, pair.Value.Kind, pair.Value.Previous);
                foreach (var pair in textureTransforms)
                {
                    if (material.GetTextureScale(pair.Key).Equals(pair.Value.appliedScale)) material.SetTextureScale(pair.Key, pair.Value.scale);
                    if (material.GetTextureOffset(pair.Key).Equals(pair.Value.appliedOffset)) material.SetTextureOffset(pair.Key, pair.Value.offset);
                }
                bool restoreQueue = previousShader != null && material.renderQueue == appliedQueue;
                bool restoreKeywords = SameKeywords(material.shaderKeywords, appliedKeywords);
                if (previousShader != null && material.shader == appliedShader) material.shader = previousShader;
                if (restoreQueue) material.renderQueue = previousQueue;
                if (restoreKeywords) material.shaderKeywords = previousKeywords;
            }
            values.Clear(); textureTransforms.Clear();
        }
    }

    /// <summary>Per-camera, conditional GameObject.layer restoration; native masks stay explicit.</summary>
    public sealed class LiveNativeReflectionLayerScope : IDisposable
    {
        sealed class Value { internal int Previous, Applied; }
        readonly Dictionary<GameObject, Value> values = new Dictionary<GameObject, Value>();
        bool disposed;
        public void Set(GameObject target, int layer)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeReflectionLayerScope));
            if (target == null) return;
            if ((uint)layer > 31) throw new ArgumentOutOfRangeException(nameof(layer));
            if (!values.TryGetValue(target, out var value))
            { value = new Value { Previous = target.layer }; values.Add(target, value); }
            else if (target.layer != value.Applied) value.Previous = target.layer;
            target.layer = layer; value.Applied = layer;
        }
        public void SetHierarchy(Transform root, int layer)
        {
            if (root == null) return;
            foreach (var node in root.GetComponentsInChildren<Transform>(true)) Set(node.gameObject, layer);
        }
        // A native prop owns its autoMirror/head-attached gate. Snapshot the explicit
        // renderers before that method, then adopt only layers the method actually changed.
        public void CaptureChange(IEnumerable<Renderer> renderers, Action apply)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeReflectionLayerScope));
            if (renderers == null || apply == null) throw new ArgumentNullException();
            var prior = new Dictionary<GameObject, int>();
            foreach (var renderer in renderers)
                if (renderer != null && !prior.ContainsKey(renderer.gameObject)) prior.Add(renderer.gameObject, renderer.gameObject.layer);
            try { apply(); }
            finally
            {
                foreach (var pair in prior)
                {
                    if (pair.Key == null || pair.Key.layer == pair.Value) continue;
                    if (!values.TryGetValue(pair.Key, out var value))
                    { value = new Value { Previous = pair.Value }; values.Add(pair.Key, value); }
                    else if (pair.Value != value.Applied) value.Previous = pair.Value;
                    value.Applied = pair.Key.layer;
                }
            }
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            foreach (var pair in values)
                if (pair.Key != null && pair.Key.layer == pair.Value.Applied) pair.Key.layer = pair.Value.Previous;
            values.Clear();
        }
    }
}
