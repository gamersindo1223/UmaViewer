using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Gallop.Live;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    // Resource acquisition shares the live local-only exact-index provider used by movies. No
    // downloads, default bundle object, Resources.FindObjectsOfTypeAll or native shader dependency.
    public sealed class LiveNativePostExtensionResources : IDisposable
    {
        private readonly ILiveMovieAssetProvider _provider;
        private readonly List<IDisposable> _leases=new List<IDisposable>();
        private readonly LiveTimelineIndirectLightShaftsSettings _settings;
        private bool _disposed,_shaftsLoaded;
        private Texture _noise;
        private Texture[] _shaftTextures;
        public LiveNativePostExtensionResources(ILiveMovieAssetProvider provider,LiveTimelineIndirectLightShaftsSettings settings)
        { _provider=provider ?? throw new ArgumentNullException(nameof(provider));_settings=settings; }
        public Texture FluctuationNoise
        {
            get { Check();return _noise ?? (_noise=Acquire("ImageEffect/Fluctuation/noise",false)); }
        }
        public Texture[] ShaftTextures
        {
            get
            {
                Check();if(_shaftsLoaded)return _shaftTextures;
                string[] paths=TexturePaths(_settings);_shaftTextures=new Texture[paths.Length];
                for(int i=0;i<paths.Length;i++)_shaftTextures[i]=Acquire(paths[i],true);
                _shaftsLoaded=true;return _shaftTextures;
            }
        }
        private Texture Acquire(string path,bool nativeBlackOnMissing)
        {
            try
            {
                var lease=_provider.Acquire(path,typeof(Texture2D));
                if(lease==null)throw new InvalidDataException("Native post texture lease unavailable: "+path);
                _leases.Add(lease);
                return lease.Asset as Texture2D ?? throw new InvalidDataException("Native post resource is not a Texture2D: "+path);
            }
            catch(FileNotFoundException) when(nativeBlackOnMissing)
            {
                // Director.LoadIndirectLightShaftsTextures0x4D29C8F..CC2 explicitly substitutes
                // black for an unresolvable slot. Preserve its ordinal and do not compact the list.
                return Texture2D.blackTexture;
            }
        }
        public static string[] TexturePaths(LiveTimelineIndirectLightShaftsSettings settings)
        {
            if(settings==null)return Array.Empty<string>();
            // ResourcePath.LiveIndirectLightShaftsNames .cctor0x33C37C0; literal resource roles,
            // not per-song content. VR03 uses the serialized actual array, not nameLength.
            string[] names=settings.shaftType==LiveTimelineIndirectLightShaftsSettings.ShaftType.Vr03
                ? settings.shaftTextureNames ?? Array.Empty<string>()
                : new[] { "tex_indirectLightShafts_def_A_hq", "tex_indirectLightShafts_def_B_hq", "tex_indirectLightShafts_sun_hq" };
            var paths=new List<string>(names.Length);
            foreach(string name in names)
            {
                if(string.IsNullOrEmpty(name))throw new InvalidDataException("Empty authored indirect-light shaft texture name.");
                paths.Add(string.Format(CultureInfo.InvariantCulture,"3d/IndirectLightShafts/lightshafts_{0:0000}/{1}",settings.id,name));
            }
            return paths.ToArray();
        }
        public void Apply(LiveNativePostExtensionState state)
        {
            Check();if(state==null)throw new ArgumentNullException(nameof(state));
            if(state.Fluctuation.Enabled && (state.Quality.Fluctuation || state.Fluctuation.DisableGraphicSettings))state.Fluctuation.Noise=FluctuationNoise;
            if(state.LightShafts.Enabled && state.Quality.IndirectLightShafts)
            {
                state.LightShafts.Type=_settings==null?0:(int)_settings.shaftType;
                state.LightShafts.Textures=ShaftTextures;
                if(state.LightShafts.Type!=1 && state.LightShafts.Textures.Length>2)state.LightShafts.Mask=state.LightShafts.Textures[2];
            }
        }
        private void Check() { if(_disposed)throw new ObjectDisposedException(nameof(LiveNativePostExtensionResources)); }
        public void Dispose()
        {
            if(_disposed)return;_disposed=true;
            for(int i=_leases.Count-1;i>=0;i--)_leases[i].Dispose();_leases.Clear();
            _noise=null;_shaftTextures=null;
        }
    }

    internal static class LiveNativePostExtensionNativeDefaults
    {
        internal static LiveNativePostExtensionSunShafts SunShafts()
            => new LiveNativePostExtensionSunShafts { Resolution=1, BlurRadius=2.5f, Color=Color.white,
                Power=-1, CenterBrightness=1.5f, CenterMultiplex=1, Intensity=1.15f, BlackLevel=.1f,
                Iterations=2, ScreenColorPower=1, EffectColorPower=1, RenderEvent=550 }; //0x511CC20
        internal static void InitializeMain(LiveNativePostExtensionState state)
        {
            if(state.CameraState.Role!=LivePostCameraRole.Main)return;
            // LiveImageEffect.Initialize0x3DDE111/13A; no other effect inherits these late slots.
            state.LensDistortion.RenderEvent=602;state.Vortex.RenderEvent=603;
        }
    }
}
