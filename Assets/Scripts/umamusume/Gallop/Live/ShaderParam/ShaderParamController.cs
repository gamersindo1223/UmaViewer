using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.ShaderParam
{
    // Flat serializable element classes retain the shipped field names for bundle typetrees.
    // October ShaderParamController.Start0x4E39250 / Update0x4E39400 traverse, in order,
    // vector, float, int, float-element-array, int-element-array. Each element owns its cache.
    public class ShaderParamController : MonoBehaviour
    {
        public ShaderParamVector4[] m_ShaderParamVector;
        public ShaderParamFloat[] m_ShaderParamFloat;
        public ShaderParamInt[] m_ShaderParamInt;
        public ShaderParamFloatArray[] m_ShaderParamFloatArray;
        public ShaderParamIntArray[] m_ShaderParamIntArray;

        [NonSerialized] private bool started, retired, publicationStarted;
        [NonSerialized] private LiveShaderGlobalWriter liveWriter;
        [NonSerialized] private HashSet<ShaderParamElement> boundElements;
        public bool HasStarted => started;
        public bool IsLiveRegistered => liveWriter != null && !liveWriter.IsDisposed;

        private void Start() => StartParameters();
        private void Update() => UpdateParameters();
        private void OnDestroy()
        {
            // OnDisable is deliberately NOT a release: native re-enable does not re-run Start.
            var scope = liveWriter != null ? liveWriter.Scope : null;
            scope?.Unregister(this);
        }

        /// <summary>Same entrypoint as Unity Start; idempotent at controller level.</summary>
        public void StartParameters()
        {
            if (retired || started) return;
            PrepareCurrentElements();
            started = true; publicationStarted = true;
            Visit(element => element.Start());
        }
        public void UpdateParameters()
        {
            if (retired) return;
            if (!started) throw new InvalidOperationException("ShaderParamController must start before updating.");
            PrepareCurrentElements();
            Visit(element => element.Update());
        }

        /// <summary>For the native dynamic-element path: initialize the exact new element before
        /// adding it. Stage.StartShaderParam0x4DB0F2A starts LocalTimer before AddShaderParam.</summary>
        public void StartParameter(ShaderParamElement element)
        {
            if (retired) throw new ObjectDisposedException(nameof(ShaderParamController));
            if (element == null) throw new ArgumentNullException(nameof(element));
            PrepareElement(element);
            publicationStarted = true;
            element.Start();
        }
        // Native AddShaderParam0x4E39010/060 only appends a non-null value; it does NOT Start it.
        public void AddShaderParam(ShaderParamFloat element)
        {
            if (element == null) return;
            if (retired) throw new ObjectDisposedException(nameof(ShaderParamController));
            PrepareElement(element);
            Append(ref m_ShaderParamFloat, element);
        }
        public void AddShaderParam(ShaderParamVector4 element)
        {
            if (element == null) return;
            if (retired) throw new ObjectDisposedException(nameof(ShaderParamController));
            PrepareElement(element);
            Append(ref m_ShaderParamVector, element);
        }
        public void FindShaderParam(out ShaderParamFloat param, string name) => param = Find(m_ShaderParamFloat, name);
        public void FindShaderParam(out ShaderParamVector4 param, string name) => param = Find(m_ShaderParamVector, name);
        private static T Find<T>(T[] elements, string name) where T : ShaderParamElement
        {
            if (elements != null) foreach (var element in elements)
                if (element != null && element.Name == name) return element;
            return null;
        }
        private static void Append<T>(ref T[] elements, T element)
        {
            int count = elements != null ? elements.Length : 0;
            Array.Resize(ref elements, count + 1);
            elements[count] = element;
        }
        private void Visit(Action<ShaderParamElement> visit)
        {
            Visit(m_ShaderParamVector, visit);
            Visit(m_ShaderParamFloat, visit);
            Visit(m_ShaderParamInt, visit);
            Visit(m_ShaderParamFloatArray, visit);
            Visit(m_ShaderParamIntArray, visit);
        }
        private static void Visit(ShaderParamElement[] elements, Action<ShaderParamElement> visit)
        {
            if (elements == null) return;
            foreach (var element in elements)
            {
                if (element == null) throw new InvalidOperationException("An authored ShaderParam element is null.");
                visit(element);
            }
        }
        internal void BindLiveWriter(LiveShaderGlobalWriter writer)
        {
            if (writer == null || writer.IsDisposed) throw new ArgumentNullException(nameof(writer));
            if (publicationStarted || started || retired || liveWriter != null)
                throw new InvalidOperationException("Register the exact ShaderParamController before any authored Start/publication.");
            // Validate and capture ALL addresses before attaching anything; failed acquisition
            // can be rolled back without leaving a half-bound controller or writing a global.
            var elements = new HashSet<ShaderParamElement>(ReferenceIdentity<ShaderParamElement>.Instance);
            Visit(element => { element.ValidateBinding(writer); elements.Add(element); });
            foreach (var element in elements) element.Capture(writer);
            foreach (var element in elements) element.Bind(writer);
            boundElements = elements;
            liveWriter = writer;
        }
        private void PrepareCurrentElements()
        {
            if (liveWriter != null) Visit(PrepareElement);
        }
        private void PrepareElement(ShaderParamElement element)
        {
            if (liveWriter == null || boundElements.Contains(element)) return;
            element.ValidateBinding(liveWriter);
            element.Capture(liveWriter);
            element.Bind(liveWriter);
            boundElements.Add(element);
        }
        internal void StopLivePublication(LiveShaderGlobalWriter writer)
        {
            if (!ReferenceEquals(liveWriter, writer)) return;
            retired = true;
            foreach (var element in boundElements) element.Retire(writer);
            boundElements.Clear(); liveWriter = null;
        }
    }

    [Serializable]
    public abstract class ShaderParamElement
    {
        public bool StartOnly;
        public string Name;
        public string Comment;
        public int PropertyID;
        [NonSerialized] private LiveShaderGlobalWriter writer;
        [NonSerialized] private bool retired;
        [NonSerialized] private bool initialized;
        protected bool CanPublish => !retired;

        // Apply remains an explicit forced publication for existing non-live callers.
        // Automatic Unity publication uses Start/Update, not Apply every frame.
        public void Apply() => Start();
        public abstract void Start();
        public abstract void Update();
        protected void MarkInitialized() { initialized = true; }
        protected void RequireInitialized()
        {
            if (!initialized) throw new InvalidOperationException("Start the shader parameter before updating its native cache.");
        }
        internal void ValidateBinding(LiveShaderGlobalWriter value)
        {
            if (retired || (writer != null && !ReferenceEquals(writer, value)) || (initialized && writer == null))
                throw new InvalidOperationException("A shader parameter must be registered before publication and owned by one exact producer.");
        }
        internal void Bind(LiveShaderGlobalWriter value) { writer = value; }
        internal void Retire(LiveShaderGlobalWriter value)
        {
            if (!ReferenceEquals(writer, value)) return;
            retired = true; writer = null;
        }
        internal abstract void Capture(LiveShaderGlobalWriter target);
        protected void PublishFloat(int id, float value)
        {
            if (writer != null) writer.SetFloat(id, value); else Shader.SetGlobalFloat(id, value);
        }
        protected void PublishInt(int id, int value)
        {
            // October0x5D383A0: legacy int -> binary32 numeric conversion, not integer bits.
            if (writer != null) writer.SetInt(id, value); else Shader.SetGlobalInt(id, value);
        }
        protected void PublishVector(int id, Vector4 value)
        {
            if (writer != null) writer.SetVector(id, value); else Shader.SetGlobalVector(id, value);
        }
        protected string IndexedName(int index) => string.Concat(Name, index.ToString());
    }

    [Serializable]
    public class ShaderParamVector4 : ShaderParamElement
    {
        public Vector4 Param;
        public Vector4 OldParam;
        public ShaderParamVector4() { }
        public ShaderParamVector4(string name) { Name = name; }
        internal override void Capture(LiveShaderGlobalWriter target) => target.CaptureVector(Name);
        public override void Start()
        {
            if (!CanPublish) return;
            MarkInitialized();
            int id = Shader.PropertyToID(Name);
            if (!StartOnly) PropertyID = id;
            PublishVector(id, Param);
            if (!StartOnly) OldParam = Param;
        }
        public override void Update()
        {
            if (!CanPublish || StartOnly) return;
            RequireInitialized();
            // ShaderParamVector4.Update0x4E39B00 uses Vector4 operator== (squared-distance
            // comparison), NOT Vector4.Equals and NOT per-component float equality.
            if (OldParam == Param) return;
            PublishVector(PropertyID, Param);
            OldParam = Param;
        }
    }

    [Serializable]
    public class ShaderParamFloat : ShaderParamElement
    {
        public float Param;
        public float OldParam;
        public ShaderParamFloat() { }
        public ShaderParamFloat(string name) { Name = name; }
        internal override void Capture(LiveShaderGlobalWriter target) => target.CaptureFloat(Name);
        public override void Start()
        {
            if (!CanPublish) return;
            MarkInitialized();
            int id = Shader.PropertyToID(Name);
            if (!StartOnly) PropertyID = id;
            PublishFloat(id, Param);
            if (!StartOnly) OldParam = Param;
        }
        public override void Update()
        {
            if (!CanPublish || StartOnly) return;
            RequireInitialized();
            // ShaderParamBase<float>.Update0x1101CC0 invokes Single.Equals: equal NaNs
            // and signed zero do not publish again; no approximate comparison.
            if (OldParam.Equals(Param)) return;
            PublishFloat(PropertyID, Param);
            OldParam = Param;
        }
    }

    [Serializable]
    public class ShaderParamInt : ShaderParamElement
    {
        public int Param;
        public int OldParam;
        internal override void Capture(LiveShaderGlobalWriter target) => target.CaptureInt(Name);
        public override void Start()
        {
            if (!CanPublish) return;
            MarkInitialized();
            int id = Shader.PropertyToID(Name);
            if (!StartOnly) PropertyID = id;
            PublishInt(id, Param);
            if (!StartOnly) OldParam = Param;
        }
        public override void Update()
        {
            if (!CanPublish || StartOnly) return;
            RequireInitialized();
            // ShaderParamBase<int>.Update0x1101E80 compares the original int, even when
            // adjacent large ints quantize to the same float in Shader.SetGlobalInt.
            if (OldParam.Equals(Param)) return;
            PublishInt(PropertyID, Param);
            OldParam = Param;
        }
    }

    [Serializable]
    public class ShaderParamFloatArray : ShaderParamElement
    {
        public float[] Params;
        public int[] PropertyIDs;
        public float[] OldParams;
        internal override void Capture(LiveShaderGlobalWriter target)
        {
            if (Params != null) for (int i = 0; i < Params.Length; i++) target.CaptureFloat(IndexedName(i));
        }
        public override void Start()
        {
            if (!CanPublish) return;
            MarkInitialized();
            if (Params == null || Params.Length == 0) return;
            // ShaderParamArrayBase<float>.Start0x1100F40: these are independent scalar
            // globals Name0, Name1, ... (no brackets/padding), NOT SetGlobalFloatArray.
            if (!StartOnly) { PropertyIDs = new int[Params.Length]; OldParams = new float[Params.Length]; }
            for (int i = 0; i < Params.Length; i++)
            {
                int id = Shader.PropertyToID(IndexedName(i));
                if (!StartOnly) PropertyIDs[i] = id;
                PublishFloat(id, Params[i]);
                if (!StartOnly) OldParams[i] = Params[i];
            }
        }
        public override void Update()
        {
            if (!CanPublish || Params == null || Params.Length == 0 || StartOnly) return;
            RequireInitialized();
            //0x11011B0: only changed indices publish, using the IDs cached at Start.
            // Native does not rebuild caches on Name/length edits; explicitly Start again
            // when reinitializing. Shrinking does not clear old globals; growth fails if
            // it exceeds the initialized caches, rather than silently inventing new IDs.
            for (int i = 0; i < Params.Length; i++)
            {
                if (OldParams[i].Equals(Params[i])) continue;
                PublishFloat(PropertyIDs[i], Params[i]);
                OldParams[i] = Params[i];
            }
        }
    }

    [Serializable]
    public class ShaderParamIntArray : ShaderParamElement
    {
        public int[] Params;
        public int[] PropertyIDs;
        public int[] OldParams;
        internal override void Capture(LiveShaderGlobalWriter target)
        {
            if (Params != null) for (int i = 0; i < Params.Length; i++) target.CaptureInt(IndexedName(i));
        }
        public override void Start()
        {
            if (!CanPublish) return;
            MarkInitialized();
            if (Params == null || Params.Length == 0) return;
            // Native0x1100CD0/0x1101330: indexed SetGlobalInt, which numerically converts
            // to float. It is neither a packed GPU array nor SetGlobalInteger.
            if (!StartOnly) { PropertyIDs = new int[Params.Length]; OldParams = new int[Params.Length]; }
            for (int i = 0; i < Params.Length; i++)
            {
                int id = Shader.PropertyToID(IndexedName(i));
                if (!StartOnly) PropertyIDs[i] = id;
                PublishInt(id, Params[i]);
                if (!StartOnly) OldParams[i] = Params[i];
            }
        }
        public override void Update()
        {
            if (!CanPublish || Params == null || Params.Length == 0 || StartOnly) return;
            RequireInitialized();
            for (int i = 0; i < Params.Length; i++)
            {
                if (OldParams[i].Equals(Params[i])) continue;
                PublishInt(PropertyIDs[i], Params[i]);
                OldParams[i] = Params[i];
            }
        }
    }
}
