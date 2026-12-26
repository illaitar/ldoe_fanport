// PORTED_CLASS: MeshGenerator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public static class MeshGenerator
{
    // PORTED_RVA: 0x44ba858
    public static global::ClusterData[] GenerateGrassMesh(global::UnityEngine.Vector2Int size, global::UnityEngine.Vector2Int offset, int amount, global::NoiseParam groundNoiseParam, global::Prefabs.GlobalMapScreen.FBX.Scripts.GrassData grassData, global::UnityEngine.MeshCollider collider, bool clusters = false, global::UnityEngine.Vector3[] clustersPositions = null, int clusterSize = 1)
    {
        global::ClusterData[] clusterData = CreateClusters(clusters, clustersPositions);
        int i = 0;
        int haltonIdx = 0;
        float minX = -size.x / 2f;
        float minZ = -size.y / 2f;

        while (i < amount)
        {
            float hx = global::UnityEngine.Mathf.Clamp01(HaltonSequence(haltonIdx + 20, 2));
            float hz = global::UnityEngine.Mathf.Clamp01(HaltonSequence(haltonIdx + 20, 3));
            float x = minX + (size.x / 2f - minX) * hx + offset.x;
            float z = minZ + (size.y / 2f - minZ) * hz + offset.y;

            global::UnityEngine.Ray ray = new global::UnityEngine.Ray(new global::UnityEngine.Vector3(x, 50f, z), global::UnityEngine.Vector3.down);
            if (!collider.Raycast(ray, out _, 100f))
            {
                i--;
            }
            else
            {
                float noise = global::NoiseTerrain.GetNoiseValue(x, z, grassData.GrassGrowthNoise);
                if (global::UnityEngine.Random.value < global::UnityEngine.Mathf.Pow(noise, 4f))
                {
                    global::ClusterData targetCluster = clusters
                        ? GetClusterByPos(clusterData, x, z, size, offset, clusterSize)
                        : clusterData[0];
                    targetCluster.vertices.Add(new global::UnityEngine.Vector3(x, 0f, z));
                }
                else
                {
                    i--;
                }
            }

            if (haltonIdx == (amount * 20 | 1))
            {
                break;
            }
            i++;
            haltonIdx++;
        }

        for (int c = 0; c < clusterData.Length; c++)
        {
            clusterData[c].MeshData.AddData(clusterData[c].vertices, grassData);
        }

        return clusterData;
    }

    // PORTED_RVA: 0x44bad20
    public static global::ClusterData[] CreateClusters(bool clusters, global::UnityEngine.Vector3[] positions)
    {
        if (!clusters)
        {
            return new global::ClusterData[]
            {
                new global::ClusterData(new global::PlaneGrassMeshData(), global::UnityEngine.Vector3.zero)
            };
        }

        global::ClusterData[] result = new global::ClusterData[positions.Length];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = new global::ClusterData();
            result[i].Position = positions[i];
            result[i].MeshData = new global::PlaneGrassMeshData();
        }
        return result;
    }

    // PORTED_RVA: 0x44baf88
    private static float HaltonSequence(int index, int haltonBase)
    {
        if (index < 1)
        {
            return 0f;
        }

        float result = 0f;
        float f = 1f;
        while (index > 0)
        {
            f /= haltonBase;
            result += f * (index % haltonBase);
            index = (int)((float)index / haltonBase);
        }
        return result;
    }

    // PORTED_RVA: 0x44bb06c
    private static global::ClusterData GetClusterByPos(global::ClusterData[] clustersData, float x, float z, global::UnityEngine.Vector2Int size, global::UnityEngine.Vector2Int offset, int clusterSize)
    {
        int cx = (int)((x + size.x / 2f - offset.x) / clusterSize);
        int cz = (int)((z + size.y / 2f - offset.y) / clusterSize);
        int cols = (int)((float)size.x / clusterSize - 1f);
        return clustersData[cx + cz + cz * cols];
    }
}
