using System;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    public static class NativeProjectedShaderLibrary
    {
        // Native shader identities, not content path guesses. Resources are production source
        // ports kept in the player build; native bundle materials remain immutable templates.
        public static bool Translate(Material ownedMaterial)
        {
            if (ownedMaterial == null || ownedMaterial.shader == null) return false;
            var shader = Resolve(ownedMaterial.shader.name);
            if (shader == null) return false;
            ownedMaterial.shader = shader; return true;
        }
        public static Shader Resolve(string sourceName)
        {
            string file;
            switch (sourceName)
            {
                case "Gallop/3D/Bg/LensFlare": file = "NativeLensFlare"; break;
                case "Gallop/3D/MirrorAndShadow/AddProjector": file = "NativeAddProjector"; break;
                case "Gallop/3D/MirrorAndShadow/MulProjector": file = "NativeMulProjector"; break;
                case "Gallop/3D/MirrorAndShadow/BlendProjector": file = "NativeBlendProjector"; break;
                case "Gallop/3D/MirrorAndShadow/CutoffAddProjector": file = "NativeCutoffAddProjector"; break;
                case "Gallop/3D/MirrorAndShadow/CutoffMulProjector": file = "NativeCutoffMulProjector"; break;
                case "Gallop/3D/MirrorAndShadow/CutoffBlendProjector": file = "NativeCutoffBlendProjector"; break;
                case "Gallop/3D/MirrorAndShadow/MirrorBallProjector": file = "NativeMirrorBallProjector"; break;
                case "Gallop/3D/Live/Stage/StageProjectorBlend": file = "NativeStageProjectorBlend"; break;
                case "Gallop/3D/Live/Stage/StageProjectorBlendVertexAlpha": file = "NativeStageProjectorBlendVertexAlpha"; break;
                case "Gallop/3D/Live/Stage/StageProjectorBlendAnimVertexAlpha": file = "NativeStageProjectorBlendAnimVertexAlpha"; break;
                case "Hidden/Gallop/3D/Live/Stage/Projector": file = "NativeProjector"; break;
                case "Hidden/Gallop/3D/Live/Stage/ProjectorVertexAlpha": file = "NativeProjectorVertexAlpha"; break;
                case "Hidden/Gallop/3D/Live/Stage/ProjectorAnimVertexAlpha": file = "NativeProjectorAnimVertexAlpha"; break;
                case "Gallop/3D/Live/Stage/Laser": file = "NativeLaser"; break;
                case "Gallop/3D/Live/Stage/StageBeamLight": file = "NativeStageBeamLight"; break;
                case "Gallop/3D/Live/Stage/StageBeamLightFadeout": file = "NativeStageBeamLightFadeout"; break;
                case "Gallop/3D/Live/Stage/StageBeamLightCutoff": file = "NativeStageBeamLightCutoff"; break;
                default: return null;
            }
            return Resources.Load<Shader>("RenderPipeline/" + file);
        }
    }
}
