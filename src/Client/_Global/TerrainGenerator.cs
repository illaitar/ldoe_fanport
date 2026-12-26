// PORTED_CLASS: TerrainGenerator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshFilter), typeof(global::UnityEngine.MeshRenderer))]
public sealed class TerrainGenerator : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.Camera cam;
    public global::UnityEngine.Vector2Int locationSize = new global::UnityEngine.Vector2Int(40, 40);
    public int ChunkSize = 10;
    public int ChunkResolution = 20;
    public float HeightStep = 0.05f;
    [global::UnityEngine.RangeAttribute(0f, 1f)]
    public float Weight = 0.5f;
    public global::UnityEngine.Texture2D WobbleNoiseTexture;
    public float wobbleMaxValue;
    private global::Terrain.InfiniteTerrainChunks terrain;
    private global::UnityEngine.MeshFilter meshFilter;
    private global::UnityEngine.Vector3 lasCameraPosition;

    public global::UnityEngine.Vector3 TerrainCenteringOffset
    {
        // PORTED_RVA: 0x44c1840
        get => new global::UnityEngine.Vector3(
            locationSize.x % 2 == 1 ? -ChunkSize / 2f : 0f,
            0f,
            locationSize.y % 2 == 1 ? -ChunkSize / 2f : 0f);
    }

    // PORTED_RVA: 0x44c1888
    public void Init(global::UnityEngine.Camera cam, sbyte[] heightMap, global::UnityEngine.Vector2Int locationSize, int chunkResolution, int divider)
    {
        this.cam = cam;
        this.locationSize = locationSize;
        ChunkResolution = chunkResolution;
        terrain = new global::Terrain.InfiniteTerrainChunks(cam, locationSize, ChunkSize, chunkResolution - 1, heightMap, WobbleNoiseTexture, HeightStep, wobbleMaxValue, 5f, divider);
        meshFilter = GetComponent<global::UnityEngine.MeshFilter>();
        meshFilter.sharedMesh = terrain.Mesh;
        global::UnityEngine.Vector3 offset = TerrainCenteringOffset;
        transform.position = new global::UnityEngine.Vector3(offset.x, transform.position.y, offset.z);
        GetComponent<global::UnityEngine.MeshRenderer>().shadowCastingMode = global::UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    // PORTED_RVA: 0x44c1a54
    public global::UnityEngine.Mesh ExportCombinedTerrain(int lodStep = 1, global::System.Nullable<global::UnityEngine.Matrix4x4> worldToLocal = default)
    {
        return terrain.ExportCombinedTerrain(lodStep, worldToLocal);
    }

    // PORTED_RVA: 0x44c1aa4
    public void CreateFullMesh()
    {
        transform.position = global::UnityEngine.Vector3.zero;
        global::UnityEngine.Mesh[] meshes = terrain.ExportTerrain();
        for (int i = 0; i < meshes.Length; i++)
        {
            CreateChunk(meshes[i]);
        }
        global::UnityEngine.Vector3 offset = TerrainCenteringOffset;
        transform.position = new global::UnityEngine.Vector3(offset.x, transform.position.y, offset.z);
        GetComponent<global::UnityEngine.MeshRenderer>().enabled = false;
    }

    // PORTED_RVA: 0x44c1d8c
    public void CreateFullMeshLsd(global::UnityEngine.Vector2Int locationSize, int chunkSize, int chunkResolution, sbyte[] heightMap, float heightStep = 0.015625f)
    {
        transform.position = global::UnityEngine.Vector3.zero;
        this.locationSize = locationSize;
        HeightStep = heightStep;
        ChunkSize = chunkSize;
        ChunkResolution = chunkResolution;
        terrain = new global::Terrain.InfiniteTerrainChunks(cam, locationSize, chunkSize, chunkResolution - 1, heightMap, WobbleNoiseTexture, heightStep, wobbleMaxValue, 5f, 10);
        meshFilter = GetComponent<global::UnityEngine.MeshFilter>();
        meshFilter.sharedMesh = terrain.Mesh;
        global::UnityEngine.Mesh[] meshes = terrain.ExportTerrain();
        for (int i = 0; i < meshes.Length; i++)
        {
            CreateChunk(meshes[i]);
        }
        global::UnityEngine.Vector3 offset = TerrainCenteringOffset;
        transform.position = new global::UnityEngine.Vector3(offset.x, transform.position.y, offset.z);
    }

    // PORTED_RVA: 0x44c1c10
    private void CreateChunk(global::UnityEngine.Mesh mesh)
    {
        global::UnityEngine.GameObject go = new global::UnityEngine.GameObject(mesh.name);
        go.AddComponent<global::UnityEngine.MeshFilter>().sharedMesh = mesh;
        global::UnityEngine.MeshRenderer renderer = go.AddComponent<global::UnityEngine.MeshRenderer>();
        renderer.sharedMaterial = GetComponent<global::UnityEngine.MeshRenderer>().sharedMaterial;
        go.transform.parent = transform;
        go.transform.position = new global::UnityEngine.Vector3(0f, -0.01f, 0f);
        renderer.shadowCastingMode = global::UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    // PORTED_RVA: 0x44c1fc0
    private void Update()
    {
        if (!(cam == null))
        {
            terrain.GenerateTerrain();
        }
    }

    // PORTED_RVA: 0x44c2044
    private void OnDestroy()
    {
        meshFilter = GetComponent<global::UnityEngine.MeshFilter>();
        meshFilter.sharedMesh = null;
        if (terrain != null)
        {
            terrain.Dispose();
        }
    }

    // PORTED_RVA: 0x44c20d4
    public TerrainGenerator()
    {
    }
}
