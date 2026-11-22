using System;
using System.Collections.Generic;
using UnityEngine;

// CutInTimelineAttachModule.GetLocator0x48C26D0 and TimelineCharaProp.GetLocator0x4899440.
// Character targets are worksheet indices, NOT the character selector's horse indices.
public sealed class GachaAttachmentRegistry
{
    private readonly Dictionary<int, Transform> characters = new Dictionary<int, Transform>();
    private readonly Dictionary<(int category, string id), Transform> named = new Dictionary<(int, string), Transform>();
    private readonly Dictionary<int, Transform> cameras = new Dictionary<int, Transform>();
    private readonly Dictionary<int, UmaContainerCharacter> containers = new Dictionary<int, UmaContainerCharacter>();

    public void RegisterCharacter(int worksheetIndex, UmaContainerCharacter character)
    {
        characters.Add(worksheetIndex, character.Position != null ? character.Position : character.transform);
        containers.Add(worksheetIndex, character);
    }
    public void RegisterCamera(int category, Transform transform) => cameras[category] = transform;
    public void RegisterBackground(string searchId, Transform root) => Register(3000, searchId, root);
    public void RegisterEffect(string searchId, Transform root) => Register(4000, searchId, root);
    public void RegisterProp(string searchId, Transform root) => Register(7000, searchId, root);
    private void Register(int category, string id, Transform root)
    {
        if (string.IsNullOrEmpty(id)) return;
        if (!named.TryAdd((category, id), root)) throw new InvalidOperationException("Duplicate authored attachment SearchId: " + id);
    }

    public UmaContainerCharacter Character(int index) => containers.TryGetValue(index, out var character) ? character : null;

    public Transform Resolve(int index, string searchId, string locator, int defaultCharacter = -1)
    {
        // -1 has special owner semantics ONLY on legacy prop attachments.
        if (index == -1) index = defaultCharacter;
        Transform root;
        if (index == 3000 || index == 4000 || index == 7000)
        {
            if (string.IsNullOrEmpty(searchId) || !named.TryGetValue((index, searchId), out root)) return null;
        }
        else if (index == 1000 || index == 2000 || index == 5000)
        {
            if (!cameras.TryGetValue(index, out root)) return null;
        }
        else if (!characters.TryGetValue(index, out root)) return null;
        return Find(root, locator) ?? root; // Native valid target + absent locator falls back to its root.
    }

    public static Transform Find(Transform root, string locator)
    {
        if (root == null || string.IsNullOrEmpty(locator)) return root;
        if (root.name == locator) return root;
        var path = root.Find(locator);
        if (path != null) return path;
        foreach (var child in root.GetComponentsInChildren<Transform>(true))
            if (child.name == locator) return child;
        return null;
    }
}
