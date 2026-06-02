using System;
using UnityEngine;

namespace Gallop.Live.ShaderParam
{
    // Port of the game's Gallop.Live.ShaderParam.ShaderParamController (dump.cs:786833) and its
    // serialized element types (ShaderParamCommon<T>/ShaderParamBase<T>/ShaderParamArrayBase<T>
    // hierarchy, dump.cs:786697-786820). This is the "Shaders" controller the user saw reported
    // as "The referenced script (Gallop.Live.ShaderParam.ShaderParamController) ... is missing!".
    //
    // The game class drives GLOBAL shader uniforms from authored data: Start() applies every
    // element once; Update() re-applies the non-"StartOnly" ones each frame. Declaring it in the
    // `umamusume` assembly binds the bundle component (warning gone) and runs the lifecycle.
    //
    // The element types are declared here as FLAT [Serializable] classes (not the game's generic
    // ShaderParamBase<T> hierarchy) carrying the SAME flattened serialized field names
    // (StartOnly/Name/Comment + Param/PropertyID/OldParam). Unity's AssetBundle typetree binding
    // is by field NAME, so the authored values populate without needing the generic base layout —
    // this sidesteps Unity generic-serialization edge cases while staying data-equivalent.
    public class ShaderParamController : MonoBehaviour
    {
        public ShaderParamVector4[] m_ShaderParamVector;       // 0x20
        public ShaderParamFloat[] m_ShaderParamFloat;          // 0x28
        public ShaderParamInt[] m_ShaderParamInt;              // 0x30
        public ShaderParamFloatArray[] m_ShaderParamFloatArray; // 0x38
        public ShaderParamIntArray[] m_ShaderParamIntArray;    // 0x40

        private void Start()
        {
            ApplyAll(true);
        }

        private void Update()
        {
            ApplyAll(false);
        }

        // start == true: first apply (run every element). start == false: per-frame (skip StartOnly).
        private void ApplyAll(bool start)
        {
            Apply(m_ShaderParamVector, start);
            Apply(m_ShaderParamFloat, start);
            Apply(m_ShaderParamInt, start);
            Apply(m_ShaderParamFloatArray, start);
            Apply(m_ShaderParamIntArray, start);
        }

        private static void Apply(ShaderParamElement[] elements, bool start)
        {
            if (elements == null)
            {
                return;
            }
            for (int i = 0; i < elements.Length; i++)
            {
                var e = elements[i];
                if (e == null || (!start && e.StartOnly))
                {
                    continue;
                }
                try
                {
                    e.Apply();
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[ShaderParam] failed to apply '{e.Name}': {ex.Message}");
                }
            }
        }
    }

    // Shared serialized header (game: ShaderParamCommon<T>). PropertyID is resolved from Name at
    // runtime so the param works regardless of what the bundle baked.
    [Serializable]
    public abstract class ShaderParamElement
    {
        public bool StartOnly;   // ShaderParamCommon.StartOnly
        public string Name;      // ShaderParamCommon.Name (shader uniform name)
        public string Comment;   // ShaderParamCommon.Comment
        public int PropertyID;   // ShaderParamBase.PropertyID

        protected int ResolveId()
        {
            if (!string.IsNullOrEmpty(Name))
            {
                PropertyID = Shader.PropertyToID(Name);
            }
            return PropertyID;
        }

        public abstract void Apply();
    }

    [Serializable]
    public class ShaderParamVector4 : ShaderParamElement
    {
        public Vector4 Param;
        public Vector4 OldParam;
        public override void Apply() { Shader.SetGlobalVector(ResolveId(), Param); }
    }

    [Serializable]
    public class ShaderParamFloat : ShaderParamElement
    {
        public float Param;
        public float OldParam;
        public override void Apply() { Shader.SetGlobalFloat(ResolveId(), Param); }
    }

    [Serializable]
    public class ShaderParamInt : ShaderParamElement
    {
        public int Param;
        public int OldParam;
        public override void Apply() { Shader.SetGlobalInt(ResolveId(), Param); }
    }

    [Serializable]
    public class ShaderParamFloatArray : ShaderParamElement
    {
        public float[] Params;
        public int[] PropertyIDs;
        public float[] OldParams;
        public override void Apply()
        {
            if (Params != null && Params.Length > 0)
            {
                Shader.SetGlobalFloatArray(ResolveId(), Params);
            }
        }
    }

    [Serializable]
    public class ShaderParamIntArray : ShaderParamElement
    {
        public int[] Params;
        public int[] PropertyIDs;
        public int[] OldParams;
        // Unity has no SetGlobalIntArray; bound for data fidelity, applied as a float array so the
        // values still reach the shader (global int arrays are rare in practice).
        public override void Apply()
        {
            if (Params != null && Params.Length > 0)
            {
                var floats = new float[Params.Length];
                for (int i = 0; i < Params.Length; i++) floats[i] = Params[i];
                Shader.SetGlobalFloatArray(ResolveId(), floats);
            }
        }
    }
}
