// PORTED_CLASS: FoliageController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.AddComponentMenu("LDoE/Foliage Controller")]
[global::UnityEngine.ExecuteInEditMode]
public class FoliageController : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.Vector4 Wind = new global::UnityEngine.Vector4(0.85f, 0.075f, 0.4f, 1f);
    public bool SyncWindDir;
    [global::UnityEngine.Range(0.01f, 2f)]
    public float WindFrequency = 0.25f;
    [global::UnityEngine.Range(0.1f, 25f)]
    public float WaveSizeFoliageShader = 10f;
    [global::UnityEngine.Range(0f, 10f)]
    public float LeafTurbulenceFoliageShader = 4f;
    [global::UnityEngine.Range(0f, 1f)]
    public float WindJitterScaleForGrassshader = 0.15f;
    [global::UnityEngine.Range(0.01f, 1f)]
    public float WindMultiplierForGrassshader = 1f;
    private global::UnityEngine.Vector4 TempWind;
    private float temp_WindFrequency = 0.25f;
    private float temp_WindJitterFrequency = 0.25f;
    [global::UnityEngine.Range(0f, 1f)]
    public float WindJitterFrequencyForGrassshader = 0.25f;
    private float freqSpeed = 0.05f;
    [global::UnityEngine.Range(0f, 10f)]
    public float WaveSizeForGrassshader = 1f;
    [global::UnityEngine.Range(1f, 5000f)]
    public float DetailDistanceForGrassShader = 40f;
    public global::UnityEngine.Color GrassTint = global::UnityEngine.Color.gray;
    private float domainTime_Wind;
    private float domainTime_2ndBending;
    private float domainTime_Grass;
    private float GrassWindSpeed;
    private float SinusWave;
    private global::UnityEngine.Vector4 TriangleWaves;
    private float Oscillation;

    // PORTED_RVA: 0x44b0564
    public FoliageController()
    {
    }

    // PORTED_RVA: 0x44b00dc
    private void Awake()
    {
        SyncFrequencies();
        UpdateWind();
    }

    // PORTED_RVA: 0x44b00f4
    private void SyncFrequencies()
    {
        domainTime_Wind = 0f;
        domainTime_2ndBending = 0f;
        domainTime_Grass = 0f;
        temp_WindFrequency = WindFrequency;
        temp_WindJitterFrequency = WindJitterFrequencyForGrassshader;
    }

    // PORTED_RVA: 0x44b010c
    private void UpdateWind()
    {
        if (SyncWindDir)
        {
            global::UnityEngine.Vector3 forward = transform.forward;
            Wind = new global::UnityEngine.Vector4(forward.x, forward.y, forward.z, Wind.w);
        }

        TempWind = Wind;
        global::UnityEngine.Shader.SetGlobalVector("_Wind", TempWind);

        domainTime_Wind += temp_WindFrequency * global::UnityEngine.Time.deltaTime * 2f;
        domainTime_2ndBending += global::UnityEngine.Time.deltaTime;
        float turb = temp_WindFrequency * LeafTurbulenceFoliageShader + 1f;
        global::UnityEngine.Shader.SetGlobalVector("_TimeFrequency", new global::UnityEngine.Vector4(domainTime_Wind, domainTime_2ndBending, turb * 0.375f, turb * 0.193f));

        temp_WindFrequency = global::UnityEngine.Mathf.MoveTowards(temp_WindFrequency, WindFrequency, freqSpeed);
        global::UnityEngine.Shader.SetGlobalFloat("_WaveSize", 0.5f / WaveSizeFoliageShader);

        SinusWave = global::UnityEngine.Mathf.Sin(domainTime_Wind);
        TriangleWaves = SmoothTriangleWave(new global::UnityEngine.Vector4(SinusWave, SinusWave * 0.8f, 0f, 0f));
        Oscillation = (TriangleWaves.x + TriangleWaves.y * TriangleWaves.y + 8f) * 0.125f * TempWind.w;
        TempWind.x *= Oscillation;
        TempWind.z *= Oscillation;

        global::UnityEngine.Shader.SetGlobalFloat("_WindJitterScale", WindJitterScaleForGrassshader);
        global::UnityEngine.Shader.SetGlobalVector("_GrassWind", TempWind * WindMultiplierForGrassshader);

        domainTime_Grass += temp_WindJitterFrequency * global::UnityEngine.Time.deltaTime;
        temp_WindJitterFrequency = global::UnityEngine.Mathf.MoveTowards(temp_WindJitterFrequency, WindJitterFrequencyForGrassshader, freqSpeed);
        GrassWindSpeed = domainTime_Grass * 0.1f;

        global::UnityEngine.Shader.SetGlobalVector("_WaveAndDistance", new global::UnityEngine.Vector4(GrassWindSpeed, WaveSizeForGrassshader, TempWind.w, DetailDistanceForGrassShader));
        global::UnityEngine.Shader.SetGlobalColor("_WavingTint", GrassTint);
    }

    // PORTED_RVA: 0x44b041c
    private void OnValidate()
    {
        SyncFrequencies();
    }

    // PORTED_RVA: 0x44b0420
    private void FixedUpdate()
    {
        UpdateWind();
    }

    // PORTED_RVA: 0x44b0424
    private global::UnityEngine.Vector4 SmoothTriangleWave(global::UnityEngine.Vector4 x)
    {
        return CubicSmooth(TriangleWave(x));
    }

    // PORTED_RVA: 0x44b0468
    private float CubicSmooth(float x)
    {
        return x * x * (3f - 2f * x);
    }

    // PORTED_RVA: 0x44b0480
    private float TriangleWave(float x)
    {
        return global::UnityEngine.Mathf.Abs(((x + 0.5f) % 1f) * 2f - 1f);
    }

    // PORTED_RVA: 0x44b04ac
    private float SmoothTriangleWave(float x)
    {
        float t = ((x + 0.5f) % 1f) * 2f - 1f;
        return t * t * (3f - 2f * global::UnityEngine.Mathf.Abs(t));
    }

    // PORTED_RVA: 0x44b04ec
    private global::UnityEngine.Vector4 CubicSmooth(global::UnityEngine.Vector4 x)
    {
        x = global::UnityEngine.Vector4.Scale(x, x);
        return global::UnityEngine.Vector4.Scale(x, new global::UnityEngine.Vector4(3f, 3f, 3f, 3f) - 2f * x);
    }

    // PORTED_RVA: 0x44b051c
    private global::UnityEngine.Vector4 TriangleWave(global::UnityEngine.Vector4 x)
    {
        return AbsVecFour((x + new global::UnityEngine.Vector4(0.5f, 0.5f, 0.5f, 0.5f)) * 2f - global::UnityEngine.Vector4.one);
    }

    // PORTED_RVA: 0x44b0550
    private global::UnityEngine.Vector4 AbsVecFour(global::UnityEngine.Vector4 a)
    {
        return new global::UnityEngine.Vector4(
            global::UnityEngine.Mathf.Abs(a.x),
            global::UnityEngine.Mathf.Abs(a.y),
            global::UnityEngine.Mathf.Abs(a.z),
            global::UnityEngine.Mathf.Abs(a.w));
    }
}
