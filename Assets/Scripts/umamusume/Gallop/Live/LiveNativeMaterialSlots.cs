using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Gallop.Live
{
    public enum LiveModelMaterialRole
    {
        Body, BodyAlpha, BodyAlphaSecond, BodyProp, BodyBillboard,
        Face, FaceProp, Jaw, Eye, Mayu, Hair, HairAlpha, HairAlphaSecond, HairProp, HairBillboard,
        Tail, Cheek, Attachment, AttachmentAlpha, Other
    }
    public sealed class LiveModelMaterialSlot
    {
        public Renderer Renderer { get; }
        public int Slot { get; }
        public Material Source { get; }
        public LiveModelMaterialRole Role { get; }
        public int NativeMaterialIndex { get; }
        public int RenderQueueOffset { get; }
        internal LiveModelMaterialSlot(Renderer renderer, int slot, LiveModelMaterialRole role, int index, int queueOffset = 0)
        {
            Renderer = renderer; Slot = slot; Source = renderer.sharedMaterials[slot];
            Role = role; NativeMaterialIndex = index; RenderQueueOffset = queueOffset;
        }
    }

    // Pure classification over the ORIGINAL shared slots. Native CharaPartsHolder0x50634D0
    // sorts only its reference array, never the renderer's submesh order. All bindings retain
    // (renderer,slot) identity so multi-pass alpha materials do not overwrite an unrelated slot.
    public static class LiveNativeMaterialSlots
    {
        public static IReadOnlyList<LiveModelMaterialSlot> ResolveBody(IEnumerable<Renderer> renderers, string bodyMaterialName)
        {
            if (renderers == null) throw new ArgumentNullException(nameof(renderers));
            if (string.IsNullOrEmpty(bodyMaterialName)) throw new ArgumentNullException(nameof(bodyMaterialName));
            var result = new List<LiveModelMaterialSlot>(); bool bodyFound = false;
            foreach (var renderer in renderers)
            {
                if (renderer == null) continue;
                string name = renderer.name; Material[] materials = renderer.sharedMaterials;
                if (name == "M_Body" && !bodyFound)
                {
                    RequireSlots(renderer, materials); bodyFound = true;
                    var order = Enumerable.Range(0, materials.Length).ToArray();
                    // SortBodyMaterialArray0x5071930/comparator0x5097240: failed parse
                    // compares equal; do not invent priority for nonnumeric shader names.
                    Array.Sort(order, (a, b) => CompareBodyNames(materials[a].name, materials[b].name));
                    for (int i = 0; i < order.Length; i++) result.Add(new LiveModelMaterialSlot(renderer, order[i], LiveModelMaterialRole.Body, i));
                }
                else if (TryAlpha(name, "M_Body_Alpha", out int offset))
                    AddAlpha(result, renderer, bodyMaterialName, LiveModelMaterialRole.BodyAlpha, LiveModelMaterialRole.BodyAlphaSecond, offset);
                else if (name.IndexOf("M_Body_Prop", StringComparison.Ordinal) >= 0)
                    AddFirst(result, renderer, LiveModelMaterialRole.BodyProp);
                else if (name == "M_Body_Billboard") AddFirst(result, renderer, LiveModelMaterialRole.BodyBillboard);
            }
            if (!bodyFound) throw new InvalidOperationException("No native M_Body renderer.");
            return result.AsReadOnly();
        }
        public static IReadOnlyList<LiveModelMaterialSlot> Resolve(LiveModelPlan plan, IEnumerable<Renderer> renderers)
        {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            var all = renderers.Where(renderer => renderer != null).ToArray();
            var result = ResolveBody(all, plan.BodyMaterialName).ToList();
            bool faceFound = false, hairFound = false, tailFound = false;
            string headMaterial = string.Format(CultureInfo.InvariantCulture, "mtl_chr{0:D4}_{1:D2}", plan.Actor.CharacterId, plan.HeadSubId);
            foreach (var renderer in all)
            {
                string name = renderer.name;
                if (name == "M_Face" && !faceFound)
                {
                    faceFound = true; var materials = renderer.sharedMaterials; RequireSlots(renderer, materials);
                    for (int i = 0; i < materials.Length; i++)
                    {
                        if (materials[i].name == headMaterial + "_face") result.Add(new LiveModelMaterialSlot(renderer, i, LiveModelMaterialRole.Face, 0));
                        else if (materials[i].name == headMaterial + "_eye") result.Add(new LiveModelMaterialSlot(renderer, i, LiveModelMaterialRole.Eye, 0));
                    }
                }
                else if (name.IndexOf("M_Face_Prop", StringComparison.Ordinal) >= 0) AddFirst(result, renderer, LiveModelMaterialRole.FaceProp);
                else if (name == "linemesh00") AddFirst(result, renderer, LiveModelMaterialRole.Jaw);
                else if (name == "M_Hair" && !hairFound) { AddFirst(result, renderer, LiveModelMaterialRole.Hair); hairFound = true; }
                else if (TryAlpha(name, "M_Hair_Alpha", out int hairOffset))
                    AddAlpha(result, renderer, headMaterial + "_hair", LiveModelMaterialRole.HairAlpha, LiveModelMaterialRole.HairAlphaSecond, hairOffset);
                else if (name.IndexOf("M_Hair_Prop", StringComparison.Ordinal) >= 0) AddFirst(result, renderer, LiveModelMaterialRole.HairProp);
                else if (name.IndexOf("M_Hair_Billboard", StringComparison.Ordinal) >= 0) AddFirst(result, renderer, LiveModelMaterialRole.HairBillboard);
                else if (name == "M_Tail" && !tailFound) { AddFirst(result, renderer, LiveModelMaterialRole.Tail); tailFound = true; }
                else if (name == "M_Mayu" || name == "M_Mayu_L" || name == "M_Mayu_R") AddFirst(result, renderer, LiveModelMaterialRole.Mayu);
                else if (name == "M_Eye") AddFirst(result, renderer, LiveModelMaterialRole.Eye);
                else if (name == "M_Cheek") AddFirst(result, renderer, LiveModelMaterialRole.Cheek);
                else if (name == "M_Attach") AddFirst(result, renderer, LiveModelMaterialRole.Attachment);
                else if (TryAlpha(name, "M_Attach_Alpha", out int attachOffset))
                {
                    RequireSlots(renderer, renderer.sharedMaterials);
                    result.Add(new LiveModelMaterialSlot(renderer, 0, LiveModelMaterialRole.AttachmentAlpha, 0, attachOffset));
                }
            }
            // RendererHolder.FindMaterialAll0x50B5C40 includes auxiliary/effect materials
            // too. Lease their original slots without assigning body textures or shaders.
            foreach (var renderer in all)
                for (int slot = 0; slot < renderer.sharedMaterials.Length; slot++)
                    if (!result.Any(item => item.Renderer == renderer && item.Slot == slot) && renderer.sharedMaterials[slot] != null)
                        result.Add(new LiveModelMaterialSlot(renderer, slot, LiveModelMaterialRole.Other, 0));
            return result.AsReadOnly();
        }
        public static int CompareBodyNames(string first, string second)
        {
            string a = first.Substring(first.LastIndexOf('_') + 1), b = second.Substring(second.LastIndexOf('_') + 1);
            return int.TryParse(a, NumberStyles.Integer, CultureInfo.InvariantCulture, out int ai)
                && int.TryParse(b, NumberStyles.Integer, CultureInfo.InvariantCulture, out int bi) ? unchecked(ai - bi) : 0;
        }
        static bool TryAlpha(string rendererName, string prefix, out int offset)
        {
            offset = 0; int start = rendererName.IndexOf(prefix, StringComparison.Ordinal);
            return start >= 0 && int.TryParse(rendererName.Substring(prefix.Length), NumberStyles.Integer, CultureInfo.InvariantCulture, out offset);
        }
        static void RequireSlots(Renderer renderer, Material[] materials)
        {
            if (materials.Length == 0 || materials.Any(material => material == null))
                throw new InvalidOperationException("Missing native material slot: " + renderer.name);
        }
        static void AddFirst(List<LiveModelMaterialSlot> slots, Renderer renderer, LiveModelMaterialRole role)
        { RequireSlots(renderer, renderer.sharedMaterials); slots.Add(new LiveModelMaterialSlot(renderer, 0, role, 0)); }
        static void AddAlpha(List<LiveModelMaterialSlot> slots, Renderer renderer, string stem,
            LiveModelMaterialRole mainRole, LiveModelMaterialRole secondRole, int queueOffset)
        {
            var materials = renderer.sharedMaterials; RequireSlots(renderer, materials);
            int main = -1, second = -1;
            for (int i = 0; i < materials.Length; i++)
                if (materials[i].name.IndexOf(stem + "_Alpha", StringComparison.Ordinal) >= 0) main = i;
                else if (materials[i].name == stem) second = i;
            // InitializeMaterialFromRenderer0x506648AD: absent matching alpha -> GetMaterial(0).
            if (main < 0) main = 0;
            slots.Add(new LiveModelMaterialSlot(renderer, main, mainRole, 0, queueOffset));
            if (second >= 0 && second != main) slots.Add(new LiveModelMaterialSlot(renderer, second, secondRole, 0, queueOffset));
        }
        internal static LiveModelTextureTarget Target(LiveModelMaterialRole role)
        {
            switch (role)
            {
                case LiveModelMaterialRole.Face: case LiveModelMaterialRole.FaceProp: case LiveModelMaterialRole.Jaw: return LiveModelTextureTarget.Face;
                case LiveModelMaterialRole.Eye: return LiveModelTextureTarget.Eye;
                case LiveModelMaterialRole.Mayu: return LiveModelTextureTarget.Mayu;
                case LiveModelMaterialRole.Hair: case LiveModelMaterialRole.HairAlpha: case LiveModelMaterialRole.HairAlphaSecond:
                case LiveModelMaterialRole.HairProp: case LiveModelMaterialRole.HairBillboard: return LiveModelTextureTarget.Hair;
                case LiveModelMaterialRole.Tail: return LiveModelTextureTarget.Tail;
                case LiveModelMaterialRole.Cheek: return LiveModelTextureTarget.Cheek0;
                case LiveModelMaterialRole.Attachment: case LiveModelMaterialRole.AttachmentAlpha: return LiveModelTextureTarget.Attachment;
                case LiveModelMaterialRole.Other: return LiveModelTextureTarget.None;
                default: return LiveModelTextureTarget.Body;
            }
        }
    }
}
