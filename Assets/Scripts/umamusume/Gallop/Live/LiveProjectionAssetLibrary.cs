using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using UnityEngine;

namespace Gallop.Live
{
    // Consumes existing bundle provider/lease service; does not create another downloader.
    public sealed class LiveProjectionAssetLibrary : ILiveProjectionAssets, IDisposable
    {
        private readonly Dictionary<(ProjectedContentType,int),Texture> _textures=new Dictionary<(ProjectedContentType,int),Texture>();
        private readonly List<IDisposable> _leases=new List<IDisposable>();
        public static LiveProjectionAssetLibrary Load(LiveSettingsData settings,ILiveMovieAssetProvider provider)
        {
            if(settings==null||provider==null)throw new ArgumentNullException();
            var library=new LiveProjectionAssetLibrary();
            try
            {
                // Native settings SetData keeps last duplicate content/id, preserving independent
                // Normal and MirrorBall dictionaries. Paths are ResourcePath identifiers resolved
                // through AbList by the provider, never direct filesystem paths.
                var entries=new Dictionary<(int,int),LiveSettingRow>();
                foreach(var row in settings.OfKind(LiveSettingKind.ProjectorTexture))
                {
                    int kind=row.Integer(2);if(kind!=0&&kind!=1)throw new InvalidOperationException("Unknown native projector content kind.");
                    entries[(kind,row.Integer(1))]=row;
                }
                foreach(var pair in entries)
                {
                    var row=pair.Value;string path="3d/Env/Live/Common/"+(pair.Key.Item1==1?"ProjectorMirrorBall/":"Projector/")+row.String(0);
                    var lease=provider.Acquire(path,typeof(Texture));
                    if(lease==null)throw new InvalidOperationException("Missing authored projector texture "+path);
                    library._leases.Add(lease);
                    if(!(lease.Asset is Texture texture))throw new InvalidOperationException("Wrong authored projector texture type "+path);
                    library._textures[((ProjectedContentType)pair.Key.Item1,pair.Key.Item2)]=texture;
                }
                return library;
            }
            catch{library.Dispose();throw;}
        }
        public Texture ResolveTexture(ProjectedContentType content,int authoredTextureId)
            =>_textures.TryGetValue((content,authoredTextureId),out var texture)?texture:null;
        public void Dispose(){for(int i=_leases.Count-1;i>=0;i--)_leases[i].Dispose();_leases.Clear();_textures.Clear();}
    }
}
