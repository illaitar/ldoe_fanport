// PORTED_CLASS: NoiseTerrain
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public static class NoiseTerrain
{
    // PORTED_RVA: 0x44bafe4
    public static bool CheckValidNoiseValue(float x, float z, global::NoiseParam noiseParam1, global::NoiseParam noiseParam2 = null, bool invertnoiseParam2 = false)
    {
        float value = GetNoiseValue(x, z, noiseParam1);
        if (noiseParam2 != null)
        {
            float value2 = GetNoiseValue(x, z, noiseParam2);
            if (invertnoiseParam2)
            {
                value2 = 1f - value2;
            }
            value *= value2 * 2f;
        }
        return global::UnityEngine.Random.value < global::UnityEngine.Mathf.Pow(value, 4f);
    }

    // PORTED_RVA: 0x44bc688
    public static float GetNoiseValue(float x, float y, global::NoiseParam noiseParam)
    {
        float sum = 0f;
        float amplitude = 1f;
        float frequency = 1f;
        for (int i = 0; i < noiseParam.Octaves; i++)
        {
            float sampleX = (x + noiseParam.Offset.x) * noiseParam.Scale * frequency;
            float sampleY = (y + noiseParam.Offset.y) * noiseParam.Scale * frequency;
            float perlin = global::UnityEngine.Mathf.PerlinNoise(sampleX, sampleY);
            sum += perlin * amplitude;
            amplitude *= noiseParam.Persistance;
            frequency *= noiseParam.Lacunarity;
        }
        return noiseParam.RemapCurve.Evaluate(sum);
    }

    // PORTED_RVA: 0x44bc748
    public static void SyncNoise(global::NoiseParam syncTo, global::NoiseParam syncFrom)
    {
        syncTo.Scale = syncFrom.Scale;
        syncTo.Offset = syncFrom.Offset;
        syncTo.Octaves = syncFrom.Octaves;
        syncTo.Persistance = syncFrom.Persistance;
        syncTo.Lacunarity = syncFrom.Lacunarity;
    }
}
