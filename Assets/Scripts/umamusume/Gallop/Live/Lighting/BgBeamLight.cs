using UnityEngine;

// Global namespace matches the stage bundles (Windows TypeDef 38, October TypeDef 41).
public sealed class BgBeamLight : MonoBehaviour
{
    [SerializeField] internal float cameraDistance = 15f; // Windows .ctor 0x249B1A0; prefab overrides it.
    Mesh _mesh;

    // Windows Start 0x249B0D0 and ConvertBeamLightMesh 0x249AE50.
    internal void Start()
    {
        if (_mesh || !TryGetComponent(out MeshFilter filter)) return;
        var source = filter.sharedMesh;
        if (!source || !source.isReadable) return;

        var vertices = source.vertices;
        var tangents = new Vector4[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
            tangents[i] = new Vector4(-vertices[i].x, cameraDistance, -vertices[i].z, 1f);

        // BeamVert uses the tangent as a beam direction, not a UV tangent.
        _mesh = new Mesh();
        _mesh.vertices = vertices;
        _mesh.triangles = source.triangles;
        _mesh.uv = source.uv;
        _mesh.uv2 = source.uv2;
        _mesh.uv3 = source.uv3;
        _mesh.normals = source.normals;
        _mesh.tangents = tangents;
        filter.sharedMesh = _mesh;
    }

    internal void OnDestroy() // Windows 0x249B040: release only the generated mesh.
    {
        if (!_mesh) return;
        if (Application.isPlaying) Destroy(_mesh);
        else DestroyImmediate(_mesh);
    }
}
