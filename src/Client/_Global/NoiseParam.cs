// PORTED_CLASS: NoiseParam
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::System.Serializable]
public class NoiseParam
{
    public float Scale = 0.15f;
    public global::UnityEngine.Vector2 Offset = global::UnityEngine.Vector2.zero;
    [global::UnityEngine.RangeAttribute(1f, 4f)]
    public int Octaves = 4;
    [global::UnityEngine.RangeAttribute(0f, 1f)]
    public float Persistance = 0.2f;
    [global::UnityEngine.RangeAttribute(0f, 10f)]
    public float Lacunarity = 1f;
    public global::UnityEngine.AnimationCurve RemapCurve = global::UnityEngine.AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    public bool RandomizeOffset = true;
    public bool InvertCurve;

    // PORTED_RVA: 0x44bc780
    public NoiseParam()
    {
    }

    // PORTED_RVA: 0x44bc828
    public NoiseParam(float scale, global::UnityEngine.Vector2 offset, int octaves, float persistance, float lacunarity)
    {
        Scale = scale;
        Offset = offset;
        Octaves = octaves;
        Persistance = persistance;
        Lacunarity = lacunarity;
    }
}
