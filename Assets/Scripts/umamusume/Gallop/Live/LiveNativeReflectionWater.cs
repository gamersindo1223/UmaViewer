using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    /// <summary>
    /// October WaterReflection0x4985A70..0x4989890 production owner. Owns the native
    /// finite central patch, perimeter mesh, exact receiver leases, signed-half wave
    /// history and current-outfit foot stamps; never uses the gacha PoolWater owner.
    /// </summary>
    public sealed class LiveNativeReflectionWater : IDisposable
    {
        public const string BrushResource = "3d/Env/Live/Common/WaterSurface/WaveBrush"; // literal at0x765B580.
        public const int WaveTextureSize = 256; // TDI595 constant and CreateWaveTexture0x4986B90.
        readonly List<RendererMaterialLease> receiverLeases = new List<RendererMaterialLease>();
        readonly List<LiveNativeReflectionMaterialState> materialStates = new List<LiveNativeReflectionMaterialState>();
        readonly List<LiveNativeReflectionMaterialState> cameraMaterials = new List<LiveNativeReflectionMaterialState>();
        readonly List<Renderer> receivers = new List<Renderer>();
        readonly List<Stamp> stamps = new List<Stamp>();
        readonly MaterialPropertyBlock drawProperties = new MaterialPropertyBlock();
        LiveNativeReflectionBlit blit;
        readonly GameObject root;
        readonly Camera originalBaseCamera;
        Camera appliedBaseCamera;
        readonly EnvironmentWaterReflectionUpdateInfo originalParameters;
        EnvironmentWaterReflectionUpdateInfo appliedParameters;
        bool wroteParameters, receiverScope;
        Mesh centerMesh, perimeterMesh, oldMesh;
        MeshFilter filter;
        MeshRenderer centerRenderer;
        bool madeFilter, madeRenderer, seededSlot;
        Material[] oldSlots;
        GameObject perimeterObject;
        Material waveMaterial, paintMaterial;
        Texture2D zero, historySeed;
        LiveMovieAssetLease brushLease;
        RenderTexture input, previous, previous2, result;
        Vector3[] left = Array.Empty<Vector3>(), right = Array.Empty<Vector3>();
        float scroll;
        long lastFrame = long.MinValue, waveFrame = long.MinValue;
        bool disposed, initializedWaves, dirty = true;
        static readonly int ReflectionTex = Shader.PropertyToID("_ReflectionTex");
        static readonly int FootTex = Shader.PropertyToID("_FootTex");
        static readonly int InputTex = Shader.PropertyToID("_InputTex");
        static readonly int PrevTex = Shader.PropertyToID("_PrevTex");
        static readonly int Prev2Tex = Shader.PropertyToID("_Prev2Tex");
        static readonly int PaintUv = Shader.PropertyToID("_PaintUV");
        static readonly int Brush = Shader.PropertyToID("_Brush");
        static readonly int BrushScale = Shader.PropertyToID("_BrushScale");
        static readonly int ControlColor = Shader.PropertyToID("_ControlColor");
        readonly struct Stamp
        {
            internal readonly Vector2 UV; internal readonly float Power;
            internal Stamp(Vector2 uv, float power) { UV = uv; Power = power; }
        }
        public LiveNativeReflectionSession Session { get; }
        public WaterReflection Component { get; }
        public LiveNativeReflectionCamera Camera { get; private set; }
        public bool IsDisposed => disposed;
        public RenderTexture FootTexture => result;
        public float WindUvScroll => scroll;
        public int WaveUpdateCount { get; private set; }
        public int PendingStampCount => stamps.Count;
        internal IReadOnlyList<Renderer> Receivers => receivers;

        internal LiveNativeReflectionWater(LiveNativeReflectionSession session, GameObject ownerRoot,
            LiveResourceLocation source, WaterReflection component, int index)
        {
            Session = session; Component = component; root = ownerRoot;
            originalBaseCamera = component.BaseCamera; originalParameters = component.Parameters;
            if (component.WaveMeshTemplate == null || component.WaveTextureTemplate == null)
                throw new InvalidOperationException("Native WaterReflection requires its serialized wave-mesh and wave-texture material references.");
            try
            {
                if (session.Assets == null) throw new InvalidOperationException("Water has no exact native asset provider.");
                brushLease = session.Assets.Acquire(BrushResource, typeof(Texture2D));
                if (!(brushLease.Asset is Texture2D)) throw new InvalidOperationException("Native WaveBrush did not resolve a Texture2D.");
                appliedBaseCamera = session.ResolveMain(); component.SetBaseCamera(appliedBaseCamera);
                CreateGeometry();
                waveMaterial = session.Shaders.CreateHelper(LiveNativeReflectionShaderLibrary.WaterWave, component.WaveTextureTemplate);
                paintMaterial = session.Shaders.CreateHelper(LiveNativeReflectionShaderLibrary.SimplePaint);
                blit = new LiveNativeReflectionBlit();
                CreateWaveTextures();
                CaptureFootHistory();
                Camera = new LiveNativeReflectionCamera(session, ownerRoot, source, component, index);
                component.Runtime = this;
                ParametersChanged();
            }
            catch { Dispose(); throw; }
        }
        void CreateGeometry()
        {
            centerMesh = CreateCenterMesh(); perimeterMesh = CreatePerimeterMesh();
            filter = Component.GetComponent<MeshFilter>();
            if (filter == null) { filter = Component.gameObject.AddComponent<MeshFilter>(); madeFilter = true; }
            oldMesh = filter.sharedMesh; filter.sharedMesh = centerMesh;
            centerRenderer = Component.GetComponent<MeshRenderer>();
            if (centerRenderer == null) { centerRenderer = Component.gameObject.AddComponent<MeshRenderer>(); madeRenderer = true; }
            oldSlots = centerRenderer.sharedMaterials;
            if (oldSlots.Length == 0 || oldSlots[0] == null)
            {
                var slots = oldSlots.Length == 0 ? new Material[1] : (Material[])oldSlots.Clone();
                slots[0] = Component.WaveMeshTemplate; centerRenderer.sharedMaterials = slots; seededSlot = true;
            }
            BindReceiver(centerRenderer);
            // Native GameObject("SubMesh") starts world identity, then transform.parent
            // (worldPositionStays=true), and receives BG. No local-center guessed transform.
            perimeterObject = new GameObject("SubMesh") { hideFlags = HideFlags.HideAndDontSave };
            perimeterObject.transform.SetParent(Component.transform, true);
            perimeterObject.layer = Session.Layers.ResolveGraphicLayer(2);
            perimeterObject.AddComponent<MeshFilter>().sharedMesh = perimeterMesh;
            var renderer = perimeterObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Component.WaveMeshTemplate;
            BindReceiver(renderer);
        }
        void BindReceiver(Renderer receiver)
        {
            var lease = RendererMaterialLease.Acquire(receiver, 0);
            receiverLeases.Add(lease); receivers.Add(receiver);
            var state = new LiveNativeReflectionMaterialState(lease); materialStates.Add(state);
            string identity = LiveNativeReflectionShaderLibrary.NativeIdentity(Component.WaveMeshTemplate.shader.name);
            if (identity != LiveNativeReflectionShaderLibrary.ReceiveWater)
                throw new InvalidOperationException("Native water receiver template is not ReceiveWater.");
            state.ApplyTemplate(lease, Component.WaveMeshTemplate, Session.Shaders.Get(identity)); // Exact same slot, no second clone.
        }
        public static Mesh CreateCenterMesh()
        {
            // CreateMesh0x4985BF9..0x4985DF1, BlockX=BlockZ=1, SizeX=SizeZ=20.
            var mesh = new Mesh { name = "Native water central patch", hideFlags = HideFlags.HideAndDontSave };
            mesh.vertices = new[] { new Vector3(-10,0,-10), new Vector3(-10,0,10), new Vector3(10,0,-10), new Vector3(10,0,10) };
            mesh.uv = new[] { new Vector2(0,0), new Vector2(0,1), new Vector2(1,0), new Vector2(1,1) };
            mesh.triangles = new[] { 0,3,2,0,1,3 };
            mesh.RecalculateNormals();
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100f); //0x4985EB8..0x4985F39: extents=Vector3.one*100*.5.
            return mesh;
        }
        public static Mesh CreatePerimeterMesh()
        {
            // Metadata FieldRefs554/821, raw16-byte default arrays at0x18749E8/0x1935D60.
            // SHA2567118B08A... andF3BE51F4...; not camera-sized water approximation.
            float[] positions = { -1000f, -10f, 10f, 1000f };
            float[] uvs = { -49.5f, 0f, 1f, 49.5f };
            var vertices = new Vector3[16]; var uv = new Vector2[16]; var triangles = new List<int>(48);
            for (int x=0;x<4;x++) for (int z=0;z<4;z++)
            { int i=x*4+z; vertices[i]=new Vector3(positions[x],0,positions[z]); uv[i]=new Vector2(uvs[x],uvs[z]); }
            for (int x=0;x<3;x++) for (int z=0;z<3;z++)
            {
                if (x==1 && z==1) continue; // Native omits central quad, does not double-draw it.
                int i=x*4+z; triangles.Add(i); triangles.Add(i+5); triangles.Add(i+4);
                triangles.Add(i); triangles.Add(i+1); triangles.Add(i+5);
            }
            var mesh = new Mesh { name="Native water perimeter", hideFlags=HideFlags.HideAndDontSave };
            mesh.vertices=vertices;mesh.uv=uv;mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();
            mesh.bounds=new Bounds(Vector3.zero,Vector3.one*100f);return mesh;
        }
        void CreateWaveTextures()
        {
            if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RHalf))
                throw new NotSupportedException("Native water requires RenderTextureFormat.RHalf (native enum16).");
            RenderTexture Allocate(string name)
            {
                var texture = new RenderTexture(WaveTextureSize,WaveTextureSize,0,RenderTextureFormat.RHalf)
                {name=name,hideFlags=HideFlags.HideAndDontSave};
                if (!texture.Create()) { CoreUtils.Destroy(texture); throw new InvalidOperationException("Native water wave allocation failed."); }
                return texture;
            }
            input=Allocate("Native water input"); previous=Allocate("Native water previous");
            previous2=Allocate("Native water previous2"); result=Allocate("Native water result");
            zero=new Texture2D(1,1) {name="Native water input seed",hideFlags=HideFlags.HideAndDontSave};
            zero.SetPixel(0,0,Color.clear);zero.Apply();
            historySeed=new Texture2D(1,1) {name="Native water history seed",hideFlags=HideFlags.HideAndDontSave};
            historySeed.SetPixel(0,0,new Color(.5f,0,0,1));historySeed.Apply(); //0x4986E9B.
            initializedWaves=false;
        }
        void CaptureFootHistory()
        {
            var actors=Session.RequireActors();
            if (Session.FootTransform==null && actors.Count!=0) throw new InvalidOperationException("Native water current-model ankle provider is missing.");
            left=new Vector3[actors.Count];right=new Vector3[actors.Count];
            for(int i=0;i<actors.Count;i++)
            {
                if (actors[i]==null) continue;
                left[i]=Foot(i,true).position;right[i]=Foot(i,false).position;
            }
        }
        Transform Foot(int index,bool leftFoot)
            => Session.FootTransform(index,leftFoot) ?? throw new InvalidOperationException("Native water ankle is unavailable for actor"+index+"; root/shadow fallbacks are not water locators.");
        public void ResetHistory()
        {
            if(disposed)throw new ObjectDisposedException(nameof(LiveNativeReflectionWater));
            CaptureFootHistory();stamps.Clear();initializedWaves=false;scroll=0;waveFrame=long.MinValue;dirty=true;
        }
        internal void BeforeFrame(long frame)
        {
            if(disposed || Component==null)return;
            if(lastFrame==frame)return;lastFrame=frame;
            if(!Component.isActiveAndEnabled){Suspend();return;}
            if(Session.RequireActors().Count!=left.Length)CaptureFootHistory();
            if(!Session.IsLivePaused)
            {
                var actors=Session.RequireActors();
                for(int i=0;i<actors.Count;i++)
                {
                    var actor=actors[i];
                    if(actor==null || !actor.isActiveAndEnabled || !actor.Visible || actor.CurrentModel==null)continue;
                    StampFoot(Foot(i,true).position,ref left[i]);StampFoot(Foot(i,false).position,ref right[i]);
                }
            }
            Camera.Prepare();
        }
        void StampFoot(Vector3 position,ref Vector3 previousPosition)
        {
            if(TryFootStamp(position,previousPosition,out var uv,out float power))stamps.Add(new Stamp(uv,power));
            previousPosition=position;
        }
        public static bool TryFootStamp(Vector3 current,Vector3 previousPosition,out Vector2 uv,out float power)
        {
            uv=new Vector2((current.x+10f)/20f,(current.z+10f)/20f);
            power=Mathf.Min((current-previousPosition).magnitude/.05f,1f); //0x4988172/0x49882C8.
            return uv.x>0 && uv.x<1 && uv.y>0 && uv.y<1; //Open interval, no surface-Y test in native.
        }
        public void ParametersChanged()
        {
            if(disposed)return;dirty=true;
            appliedParameters = Component.Parameters; wroteParameters = true;
            // Native UpdateMirrorParams advances scroll only when called and not paused;
            // it is not per-camera wall time. Environment.SetParameter is such a call.
            if(!Session.IsLivePaused){scroll+=Session.NativeDeltaTime*.01f;ApplyParameters();}
        }
        void ApplyParameters()
        {
            if(receiverLeases.Count==0 || waveMaterial==null)return;
            var p=Component.Parameters;
            for(int i=0;i<receiverLeases.Count;i++)
            {
                var lease=receiverLeases[i];if(!lease.IsAlive)throw new InvalidOperationException("Native water material lease was replaced.");
                var m=materialStates[i];
                m.SetFloat("_ReflectionRate",p.waterReflection);m.SetFloat("_Speed",scroll);
                m.SetFloat("_Distortion",p.waterDistortion);m.SetFloat("_UCross",p.waterUCross);m.SetFloat("_VCross",p.waterVCross);
                m.SetFloat("_U",p.waterUSpeed);m.SetFloat("_V",p.waterVSpeed);m.SetFloat("_NormalPower",p.waterNormalPower);
                m.SetColor("_Color",p.waterColor);m.SetFloat("_VOffset",p.waterVOffset);
                //0x49889AE: only the central patch receives foot wave distortion/clarity.
                m.SetFloat("_WaveDistortionPower",i==0?p.waveDistortionPower:0f);
                m.SetFloat("_WaveClearly",i==0?p.waveClearly:0f);
            }
            waveMaterial.SetFloat("_WaveDiffusion",p.waveDiffusion);waveMaterial.SetFloat("_WaveDecline",p.waveDecline);dirty=false;
        }
        /// <summary>Called by the source-camera water pass before its receiving surface draws.</summary>
        internal void RecordWaves(CommandBuffer command,long frame,Matrix4x4 sourceView,Matrix4x4 sourceProjection)
        {
            if(disposed || !Component.isActiveAndEnabled || Session.IsLivePaused || waveFrame==frame)return;
            if(dirty)ApplyParameters();
            // Native OnWillRenderObject only advances history for a visible receiving
            // renderer. Do not integrate an offscreen/disabled water merely because it has a key.
            bool visible=false;
            var planes=GeometryUtility.CalculateFrustumPlanes(sourceProjection*sourceView);
            foreach(var receiver in receivers)
                if(receiver!=null && receiver.enabled && !receiver.forceRenderingOff && receiver.gameObject.activeInHierarchy
                    && (Camera.SourceCamera.cullingMask & (1<<receiver.gameObject.layer))!=0
                    && GeometryUtility.TestPlanesAABB(planes,receiver.bounds)){visible=true;break;}
            if(!visible)return;
            if(!initializedWaves)
            {
                command.Blit(zero,input);command.Blit(historySeed,previous);command.Blit(historySeed,previous2);
                command.Blit(historySeed,result);initializedWaves=true;
            }
            int scratch=Shader.PropertyToID("_LiveNativeReflectionWaterPaint"+Component.GetInstanceID());
            bool allocated=false;
            try
            {
                if(stamps.Count>0)
                {
                    // Paint0x4987C38 requests default colour temporary, not RHalf. The
                    // subsequent copy writes into the native RHalf input texture.
                    command.GetTemporaryRT(scratch,WaveTextureSize,WaveTextureSize,0,FilterMode.Bilinear);allocated=true;
                    foreach(var stamp in stamps)
                    {
                        paintMaterial.SetVector(PaintUv,new Vector4(stamp.UV.x,stamp.UV.y,0,0));
                        paintMaterial.SetTexture(Brush,(Texture2D)brushLease.Asset);
                        paintMaterial.SetFloat(BrushScale,stamp.Power*Component.Parameters.waveScale);
                        paintMaterial.SetVector(ControlColor,new Vector4(.5f,.5f,.5f,1f));
                        // Material values must be snapshotted per command, otherwise every
                        // deferred blit sees the LAST foot. A property-block full-screen draw
                        // preserves the native Blit vertex/UV geometry without cloning material.
                        drawProperties.Clear();drawProperties.SetVector(PaintUv,new Vector4(stamp.UV.x,stamp.UV.y,0,0));
                        drawProperties.SetTexture(Brush,(Texture2D)brushLease.Asset);
                        drawProperties.SetFloat(BrushScale,stamp.Power*Component.Parameters.waveScale);
                        drawProperties.SetVector(ControlColor,new Vector4(.5f,.5f,.5f,1f));
                        blit.Draw(command,input,new RenderTargetIdentifier(scratch),WaveTextureSize,WaveTextureSize,paintMaterial,0,drawProperties,sourceView,sourceProjection);
                        command.Blit(scratch,input);
                    }
                }
                waveMaterial.SetTexture(InputTex,input);waveMaterial.SetTexture(PrevTex,previous);waveMaterial.SetTexture(Prev2Tex,previous2);
                command.Blit((Texture)null,result,waveMaterial,0);
                var old=previous2;previous2=previous;previous=result;result=old;
                command.Blit(zero,input);
                //0x49897B8/0x498983B intentionally publishes the recycled two-frames-old
                // result after rotation, not the just-produced previous texture.
                foreach(var state in materialStates)state.SetTexture(FootTex,result);
                stamps.Clear();waveFrame=frame;WaveUpdateCount++;
            }
            finally{if(allocated)command.ReleaseTemporaryRT(scratch);}
        }
        internal void Publish(bool allow)
        {
            if(disposed || receiverScope)return;
            UploadReflection(materialStates, allow);
        }
        void UploadReflection(IReadOnlyList<LiveNativeReflectionMaterialState> states, bool allow)
        {
            bool valid=allow && Camera!=null && Camera.HasRendered;
            foreach(var state in states)
            {
                state.SetTexture(ReflectionTex,valid?Camera.TargetTexture:null);
                state.SetFloat("_ReflectionRate",valid?Component.MirrorReflectionRate:0f);
            }
        }
        internal void BeginReceiverCamera(Camera camera)
        {
            if(disposed)return;
            if(receiverScope)throw new InvalidOperationException("Water receiving-material scope is already active.");
            receiverScope=true;
            try
            {
                foreach(var lease in receiverLeases)cameraMaterials.Add(new LiveNativeReflectionMaterialState(lease));
                // Native water has no C5 mirror-object gate; all source scene cameras read
                // the explicit main-owned texture, never an independently chosen water camera.
                UploadReflection(cameraMaterials,camera!=Camera.Camera);
            }
            catch{EndReceiverCamera();throw;}
        }
        internal void EndReceiverCamera()
        {
            try{foreach(var state in cameraMaterials)state.Dispose();}
            finally{cameraMaterials.Clear();receiverScope=false;}
        }
        public void Suspend(){if(Camera!=null && Camera.Camera!=null)Camera.Camera.enabled=false;Publish(false);}
        public void Dispose()
        {
            if(disposed)return;disposed=true;
            var errors=new List<Exception>();
            void Release(Action action){try{action();}catch(Exception error){errors.Add(error);}}
            Release(EndReceiverCamera);
            if(Component!=null && ReferenceEquals(Component.Runtime,this))Component.Runtime=null;
            Release(()=>Camera?.Dispose());
            for(int i=materialStates.Count-1;i>=0;i--)Release(materialStates[i].Dispose);
            for(int i=receiverLeases.Count-1;i>=0;i--)Release(receiverLeases[i].Dispose);
            receiverLeases.Clear();receivers.Clear();materialStates.Clear();
            if(filter!=null && filter.sharedMesh==centerMesh)filter.sharedMesh=oldMesh;
            if(seededSlot && centerRenderer!=null && Component!=null && centerRenderer.sharedMaterial==Component.WaveMeshTemplate)
            {
                var current=centerRenderer.sharedMaterials;
                if(oldSlots.Length==0 && current.Length==1)centerRenderer.sharedMaterials=oldSlots;
                else if(current.Length>0){current[0]=oldSlots.Length>0?oldSlots[0]:null;centerRenderer.sharedMaterials=current;}
            }
            // Components created by this owner may have been adopted by another owner.
            // Keep adopted foreign geometry/materials rather than destroying their state.
            if(madeRenderer && centerRenderer!=null && centerRenderer.sharedMaterials.Length==0)CoreUtils.Destroy(centerRenderer);
            if(madeFilter && filter!=null && filter.sharedMesh==null)CoreUtils.Destroy(filter);
            CoreUtils.Destroy(perimeterObject);CoreUtils.Destroy(centerMesh);CoreUtils.Destroy(perimeterMesh);
            foreach(var rt in new[]{input,previous,previous2,result})if(rt!=null){rt.Release();CoreUtils.Destroy(rt);}
            input=previous=previous2=result=null;
            Release(()=>blit?.Dispose());blit=null;
            CoreUtils.Destroy(waveMaterial);CoreUtils.Destroy(paintMaterial);CoreUtils.Destroy(zero);CoreUtils.Destroy(historySeed);
            Release(()=>brushLease?.Dispose());brushLease=null;stamps.Clear();
            if(Component!=null)
            {
                if(Component.BaseCamera==appliedBaseCamera)Component.SetBaseCamera(originalBaseCamera);
                if(wroteParameters)Component.RestoreParameters(appliedParameters,originalParameters);
            }
            if(errors.Count!=0)throw new AggregateException("Native water cleanup failed.",errors);
        }
    }
}
