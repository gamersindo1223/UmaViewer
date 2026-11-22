using UnityEngine;
using UnityEngine.UI;

namespace AnimateToUnity
{
    /// <summary>Copies Unity-generated UI vertices; does not replace its native Image/sliced-sprite geometry.</summary>
    [DisallowMultipleComponent]
    public sealed class AnGraphicCapture : BaseMeshEffect
    {
        Mesh mesh;
        public Mesh Mesh => mesh;
        public override void ModifyMesh(VertexHelper vertices)
        {
            if (mesh == null) mesh = new Mesh { name = "Owned native UI mesh", hideFlags = HideFlags.HideAndDontSave };
            vertices.FillMesh(mesh);
        }
        protected override void OnDestroy()
        {
            AnBannerText.Destroy(mesh); mesh = null; base.OnDestroy();
        }
    }
}
