// PORTED_CLASS: SunLightSystemData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.CreateAssetMenuAttribute(fileName = "SunLightSystemData.asset", menuName = "SunLightSystemData", order = 98)]
public class SunLightSystemData : global::UnityEngine.ScriptableObject
{
    [global::UnityEngine.HeaderAttribute("Main")]
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.AnimationCurve rotationX;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.AnimationCurve rotationY;
    [global::UnityEngine.HeaderAttribute("Fog")]
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.Vector2 fogDistance;
    [global::UnityEngine.SerializeField]
    private bool overrideFogByDayTime;
    [global::UnityEngine.SerializeField]
    private global::Client.Game.Battle.Location.SunLight.SunLightSystemDayTimeData[] timeData;
    [global::UnityEngine.SpaceAttribute]
    [global::UnityEngine.SerializeField]
    private float sunLightMultiplier;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.AnimationCurve shadowOpacity;
    [global::UnityEngine.SerializeField]
    private bool isShadowsAcneFaded;
    [global::UnityEngine.SerializeField]
    private bool isManualFogColor;

    public global::UnityEngine.AnimationCurve RotationX
    {
        // PORTED_RVA: 0x44c10ec
        get => rotationX;
    }

    public global::UnityEngine.AnimationCurve RotationY
    {
        // PORTED_RVA: 0x44c10f4
        get => rotationY;
    }

    public global::UnityEngine.Vector2 FogDistance
    {
        // PORTED_RVA: 0x44c10fc
        get => fogDistance;
    }

    public bool OverrideFogByDayTime
    {
        // PORTED_RVA: 0x44c1104
        get => overrideFogByDayTime;
    }

    public float SunLightMultiplier
    {
        // PORTED_RVA: 0x44c110c
        get => sunLightMultiplier;
    }

    public global::UnityEngine.AnimationCurve ShadowOpacity
    {
        // PORTED_RVA: 0x44c1114
        get => shadowOpacity;
    }

    public bool IsShadowAcneFaded
    {
        // PORTED_RVA: 0x44c111c
        get => isShadowsAcneFaded;
    }

    public bool IsManualFogColor
    {
        // PORTED_RVA: 0x44c1124
        get => isManualFogColor;
    }

    // PORTED_RVA: 0x44c112c
    public global::Client.Game.Battle.Location.SunLight.SunLightSystemDayTimeData GetDayTimeData(global::SunLightSystemDayTime dayTime)
    {
        for (int i = 0; i < timeData.Length; i++)
        {
            global::Client.Game.Battle.Location.SunLight.SunLightSystemDayTimeData data = timeData[i];
            if (data.DayTime == dayTime)
            {
                return data;
            }
        }
        return null;
    }

    // PORTED_RVA: 0x44c1178
    public SunLightSystemData()
    {
        rotationX = global::UnityEngine.AnimationCurve.Linear(0f, 0f, 1f, 0f);
        rotationY = global::UnityEngine.AnimationCurve.Linear(0f, 0f, 1f, 0f);
        fogDistance = new global::UnityEngine.Vector2(25f, 35f);
        sunLightMultiplier = 1f;
        shadowOpacity = new global::UnityEngine.AnimationCurve(
            new global::UnityEngine.Keyframe(0f, 0.5f, 0f, 0f),
            new global::UnityEngine.Keyframe(0.20833333f, 0.5f, 0f, -12f),
            new global::UnityEngine.Keyframe(0.25f, 0f, -12f, 24f),
            new global::UnityEngine.Keyframe(0.29166666f, 0.92f, 24f, 0f),
            new global::UnityEngine.Keyframe(0.70833333f, 0.92f, 0f, -24f),
            new global::UnityEngine.Keyframe(0.75f, 0f, -24f, 6f),
            new global::UnityEngine.Keyframe(0.8333333f, 0.5f, 6f, 0f),
            new global::UnityEngine.Keyframe(1f, 0.5f, 0f, 0f));
    }
}
