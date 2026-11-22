using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    // Actual native special pass. No override silhouette, replacement shader or global search.
    public static class LiveNativePostExtensionMask
    {
        public static int Record(CommandBuffer cmd,Camera camera,LivePostTarget destination,
            RenderTargetIdentifier depthAttachment,IReadOnlyList<Renderer> renderers,
            Func<Renderer,int,Material> nativeSourceMaterial=null)
        {
            if(cmd==null || camera==null || renderers==null)throw new ArgumentNullException();
            cmd.SetRenderTarget(new RenderTargetIdentifier(destination.Texture),depthAttachment);
            cmd.SetViewport(new Rect(destination.Viewport.x,destination.Viewport.y,destination.Width,destination.Height));
            cmd.ClearRenderTarget(false,true,Color.black);
            var planes=GeometryUtility.CalculateFrustumPlanes(camera);var ordered=new List<Renderer>();
            foreach(var renderer in renderers)
                if(renderer!=null && renderer.enabled && renderer.gameObject.activeInHierarchy && !renderer.forceRenderingOff
                    && (camera.cullingMask & (1<<renderer.gameObject.layer))!=0 && GeometryUtility.TestPlanesAABB(planes,renderer.bounds)) ordered.Add(renderer);
            ordered.Sort((a,b)=>
            {
                // Native DrawRendererParameter uses renderer queue/sorting, not source enumeration.
                int sa=a.sortingLayerID.CompareTo(b.sortingLayerID);if(sa!=0)return sa;
                int order=a.sortingOrder.CompareTo(b.sortingOrder);if(order!=0)return order;
                return (b.bounds.center-camera.transform.position).sqrMagnitude.CompareTo((a.bounds.center-camera.transform.position).sqrMagnitude);
            });
            int draws=0;
            foreach(var renderer in ordered)
            {
                var materials=renderer.sharedMaterials;
                for(int slot=0;slot<materials.Length;slot++)
                {
                    var material=materials[slot];if(material==null)continue;
                    var original=nativeSourceMaterial?.Invoke(renderer,slot) ?? material;
                    if(original==null || original.FindPass("TransmittedLightMask")<0)continue;
                    int pass=material.FindPass("TransmittedLightMask");
                    if(pass<0)throw new InvalidOperationException("Native transmitted-light pass is missing from the bound production source shader: "+material.name);
                    if(!material.shader.name.StartsWith("Hidden/UmaViewer/",StringComparison.Ordinal))
                        throw new InvalidOperationException("Native transmitted-light masks require an explicit source-port material binding.");
                    cmd.DrawRenderer(renderer,material,slot,pass);draws++;
                }
            }
            return draws;
        }
    }
}
