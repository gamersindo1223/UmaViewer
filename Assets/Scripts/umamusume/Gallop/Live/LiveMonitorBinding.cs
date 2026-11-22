using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Exact authored StageController._movieMaterialInfos carrier (dump.cs TDI28206).
    public static class MovieMaterialController
    {
        public enum MovieType { MainMonitor=0, SubMonitor=1, Parts=2, Overlay=3 }
        [Serializable]
        public sealed class MovieMaterialInfo
        {
            [SerializeField] private Material _movieMaterial;
            [SerializeField] private MovieType _movieType;
            [SerializeField] private int _renderOrder;
            public Material MovieMaterial { get => _movieMaterial; set => _movieMaterial=value; }
            public MovieType Type { get => _movieType; set => _movieType=value; }
            public int RenderOrder { get => _renderOrder; set => _renderOrder=value; }
        }
    }

    public sealed partial class LiveMonitorBinding : IDisposable
    {
        private sealed class Captured { public Renderer Renderer; public Material Original; }
        private sealed class Lease { public Renderer Renderer; public RendererMaterialLease Shared; public Material Owned => Shared.Material; }
        private readonly MovieMaterialController.MovieMaterialInfo[] info;
        private readonly List<Captured> captured=new List<Captured>();
        private readonly List<Lease> leases=new List<Lease>();
        private readonly LiveMonitorControlConsumer consumer;
        private readonly Action<string> report;
        private readonly LiveMonitorSourceContext context;
        private readonly Action<Texture,Texture> previousReplace,ownedReplace;
        private readonly Func<Texture,Texture,ILiveRenderResizeTransaction> previousPrepare,ownedPrepare;
        private readonly HashSet<TextureReplacementTransaction> replacements=new HashSet<TextureReplacementTransaction>();
        private bool bound,disposed,operating;
        private int replacementOperations;
        public int BoundTargetCount => leases.Count;
        public LiveMonitorBinding(MovieMaterialController.MovieMaterialInfo[] info, LiveMonitorSourceContext context, Action<string> report)
        {
            this.info=info??Array.Empty<MovieMaterialController.MovieMaterialInfo>();
            this.context=context??throw new ArgumentNullException(nameof(context));
            consumer=new LiveMonitorControlConsumer(context);this.report=report;
            previousReplace=context.ReplaceTexture;previousPrepare=context.PrepareTextureReplacement;
            ownedReplace=ReplaceTexture;ownedPrepare=PrepareTextureReplacement;
            context.ReplaceTexture=ownedReplace;context.PrepareTextureReplacement=ownedPrepare;
        }
        private void ReplaceTexture(Texture previous,Texture replacement)
        {
            if(previous==null)return;
            if(disposed){previousReplace?.Invoke(previous,replacement);return;}
            RequireMutable();operating=true;
            try
            {
                previousReplace?.Invoke(previous,replacement);
                foreach(var lease in leases)
                {
                    if(!lease.Shared.IsAlive)continue;
                    foreach(var name in lease.Owned.GetTexturePropertyNames())
                        if(lease.Owned.GetTexture(name)==previous)lease.Owned.SetTexture(name,replacement);
                }
            }
            finally {operating=false;}
        }

        public void Capture(GameObject root, HashSet<Transform> preserveAuthoredVisibility)
        {
            RequireMutable();
            if(bound) throw new InvalidOperationException("Captured before material binding.");
            if(root==null)return;
            // LiveUtil.GetRendererArrayFromMaterial0x3809630: includes inactive, first sharedMaterial exact name.
            foreach(var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                var material=renderer.sharedMaterial;
                if(material==null)continue;
                bool matches=false;
                foreach(var slot in info)
                    if(slot?.MovieMaterial!=null && string.Equals(material.name,slot.MovieMaterial.name,StringComparison.Ordinal)) { matches=true;break; }
                if(!matches)continue;
                if(!captured.Exists(x=>x.Renderer==renderer))captured.Add(new Captured{Renderer=renderer,Original=material});
                if(preserveAuthoredVisibility!=null)
                    for(var node=renderer.transform;node!=null;node=node.parent)
                    { preserveAuthoredVisibility.Add(node);if(node==root.transform)break; }
            }
        }

        public void Bind(Func<Renderer,Material> borrowOtherStageOwner=null,
            Func<Renderer,int,Material,Material> initializeNativeTemplate=null)
        {
            RequireMutable();
            if(bound)return;
            operating=true;
            try { BindMaterials(borrowOtherStageOwner,initializeNativeTemplate); bound=true; }
            catch { DisposeCore(); throw; }
            finally {operating=false;}
        }
        private void BindMaterials(Func<Renderer,Material> borrowOtherStageOwner,
            Func<Renderer,int,Material,Material> initializeNativeTemplate)
        {
            //0x4D955C0 preserves source array slot indices. Do not compact missing/unbound entries.
            for(int i=0;i<info.Length;i++)
            {
                var slot=info[i];var source=slot?.MovieMaterial;
                if(source==null)continue;
                if(i>=26){report?.Invoke("Native Monitor alphabet does not address slot "+i);continue;}
                bool filter=source.HasProperty("_FilterTex");
                var filterScale=filter?source.GetTextureScale("_FilterTex"):Vector2.zero;
                // MovieMaterial.Initialize sets (2001 or 3050)+i; generic native Initialize adds i twice more.
                int queue=(slot.RenderOrder==0||slot.RenderOrder==2000?2001:3050)+3*i;
                bool? uv=null;
                foreach(var c in captured)
                {
                    if(c.Renderer==null||c.Original==null||!string.Equals(c.Original.name,source.name,StringComparison.Ordinal))continue;
                    // Main's coordinator applies native CopyMaterial at this precise initializer
                    // position (wash -> laser -> foot -> neon -> movie -> UV,0x4DAA700), not at
                    // arbitrary later acquisition. It returns the centrally-owned initialized clone.
                    Material prepared=initializeNativeTemplate?.Invoke(c.Renderer,0,source);
                    if(prepared!=null && (!RendererMaterialLease.TryGetMaterial(c.Renderer,0,out var installed) || installed!=prepared))
                        throw new InvalidOperationException("Native monitor initializer returned an unowned material.");
                    var prior=leases.Find(x=>x.Renderer==c.Renderer);
                    if(prior==null)
                    {
                        // All stage consumers share Gallop.RendererMaterialLease. The legacy delegate
                        // may return this exact shared clone; it is never a reason to warn/skip a valid slot.
                        var borrowed=borrowOtherStageOwner?.Invoke(c.Renderer);
                        if(borrowed!=null && (!RendererMaterialLease.TryGetMaterial(c.Renderer,0,out var shared) || shared!=borrowed))
                            throw new InvalidOperationException("Uncoordinated monitor material owner: "+c.Renderer.name);
                        var lease=RendererMaterialLease.Acquire(c.Renderer,0,prepared!=null?prepared:source);
                        prior=new Lease{Renderer=c.Renderer,Shared=lease};leases.Add(prior);
                        if(lease.IsFirstLease)LiveMonitorShaders.Translate(lease.Material);
                    }
                    else if(initializeNativeTemplate==null)
                    {
                        // Duplicate movie slots are native-ordered initializers too. This is NOT a
                        // runtime acquisition/reset: CopyMaterial0x50D5220 at0x4D955C0 is deliberate.
                        prior.Shared.ApplyNativeTemplate(source);
                        LiveMonitorShaders.Translate(prior.Owned);
                    }
                    // Runtime consumers never copy/reset properties after this initialization phase.
                    Material material=prior.Owned;
                    material.renderQueue=queue;
                    if(!uv.HasValue)uv=material.HasProperty("_UVAdjust")&&material.HasProperty("_MonitorWidth")&&material.HasProperty("_MonitorHeight");
                    if(uv.Value)material.SetVector("_UVAdjust",new Vector4(1,1,0,0));
                    consumer.AddResolvedSlot(i,new LiveMonitorMaterialTarget(material,queue,uv.Value,filter,filterScale,c.Renderer));
                }
            }
        }
        public void Apply(ref MonitorControlUpdateInfo value)
        {
            RequireMutable();operating=true;
            try {consumer.Apply(ref value);}
            finally {operating=false;}
        }
        public Material BorrowOwnedMaterial(Renderer renderer)
        {
            foreach(var lease in leases)if(lease.Renderer==renderer&&renderer!=null&&renderer.sharedMaterial==lease.Owned)return lease.Owned;
            return null;
        }
        private void RequireMutable()
        {
            if(disposed)throw new ObjectDisposedException(nameof(LiveMonitorBinding));
            if(operating||replacementOperations!=0||replacements.Count!=0)
                throw new InvalidOperationException("Monitor texture replacements must finish before changing their binding.");
        }
        public void Dispose()
        {
            if(disposed)return;
            RequireMutable();DisposeCore();
        }
        private void DisposeCore()
        {
            disposed=true;
            if(ReferenceEquals(context.ReplaceTexture,ownedReplace))context.ReplaceTexture=previousReplace;
            if(ReferenceEquals(context.PrepareTextureReplacement,ownedPrepare))context.PrepareTextureReplacement=previousPrepare;
            foreach(var lease in leases)lease.Shared.Dispose();
            captured.Clear();leases.Clear();
        }
    }
}
