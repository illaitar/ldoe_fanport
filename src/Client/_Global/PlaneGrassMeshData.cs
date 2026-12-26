// PORTED_CLASS: PlaneGrassMeshData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class PlaneGrassMeshData : global::GrassMeshData
{
    public global::UnityEngine.Vector3[] vertices;
    public int[] triangles;
    public global::UnityEngine.Vector2[] uvs;
    public global::UnityEngine.Color32[] colors;
    public global::UnityEngine.Vector3[] normals;

    // PORTED_RVA: 0x44bb298
    public PlaneGrassMeshData()
    {
    }

    // PORTED_RVA: 0x44bb368
    public override void AddData(global::System.Collections.Generic.List<global::UnityEngine.Vector3> ver, global::Prefabs.GlobalMapScreen.FBX.Scripts.GrassData grassData)
    {
        vertices = new global::UnityEngine.Vector3[ver.Count * 4];
        triangles = new int[ver.Count * 6];
        uvs = new global::UnityEngine.Vector2[vertices.Length];
        normals = new global::UnityEngine.Vector3[vertices.Length];

        float baseWidth = grassData.Size.x;
        ver.Sort((vector3, vector4) => vector4.z.CompareTo(vector3.z));

        int vIdx = 0;
        int tIdx = 0;
        for (int i = 0; i < ver.Count; i++)
        {
            float scale = global::UnityEngine.Mathf.Lerp(grassData.ScaleMinMax.x, grassData.ScaleMinMax.y, global::UnityEngine.Random.value);
            float x = ver[i].x + global::UnityEngine.Random.Range(0.1f, -0.1f);
            float z = ver[i].z + global::UnityEngine.Random.Range(0.1f, -0.1f);
            float halfWidth = baseWidth * 0.5f * scale;
            float left = x - halfWidth;
            float right = x + halfWidth;
            float top = z + scale * grassData.Size.y;

            vertices[vIdx] = new global::UnityEngine.Vector3(left, 0f, z);
            vertices[vIdx + 1] = new global::UnityEngine.Vector3(right, 0f, z);
            vertices[vIdx + 2] = new global::UnityEngine.Vector3(left, 0f, top);
            vertices[vIdx + 3] = new global::UnityEngine.Vector3(right, 0f, top);

            triangles[tIdx] = vIdx;
            triangles[tIdx + 1] = vIdx + 2;
            triangles[tIdx + 2] = vIdx + 1;
            triangles[tIdx + 3] = vIdx + 2;
            triangles[tIdx + 4] = vIdx + 3;
            triangles[tIdx + 5] = vIdx + 1;

            uvs[vIdx] = new global::UnityEngine.Vector2(grassData.UVPos.x, grassData.UVPos.z);
            uvs[vIdx + 1] = new global::UnityEngine.Vector2(grassData.UVPos.y, grassData.UVPos.z);
            uvs[vIdx + 2] = new global::UnityEngine.Vector2(grassData.UVPos.x, grassData.UVPos.w);
            uvs[vIdx + 3] = new global::UnityEngine.Vector2(grassData.UVPos.y, grassData.UVPos.w);

            normals[vIdx] = global::UnityEngine.Vector3.up;
            normals[vIdx + 1] = global::UnityEngine.Vector3.up;
            normals[vIdx + 2] = global::UnityEngine.Vector3.up;
            normals[vIdx + 3] = global::UnityEngine.Vector3.up;

            vIdx += 4;
            tIdx += 6;
        }
    }

    // PORTED_RVA: 0x44bb954
    public override global::UnityEngine.Mesh CreateMesh()
    {
        global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.colors32 = colors;
        mesh.uv = uvs;
        mesh.normals = normals;
        mesh.RecalculateBounds();
        return mesh;
    }
}
