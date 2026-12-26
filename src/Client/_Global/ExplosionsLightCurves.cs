// PORTED_CLASS: ExplosionsLightCurves
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class ExplosionsLightCurves : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.AnimationCurve LightCurve = global::UnityEngine.AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    public float GraphTimeMultiplier = 1f;
    public float GraphIntensityMultiplier = 1f;
    private bool canUpdate;
    private float startTime;
    private global::UnityEngine.Light lightSource;

    // PORTED_RVA: 0x44a3488
    public ExplosionsLightCurves()
    {
    }

    // PORTED_RVA: 0x44a336c
    private void Awake()
    {
        lightSource = GetComponent<global::UnityEngine.Light>();
        lightSource.intensity = LightCurve.Evaluate(0f);
    }

    // PORTED_RVA: 0x44a33f0
    private void OnEnable()
    {
        startTime = global::UnityEngine.Time.time;
        canUpdate = true;
    }

    // PORTED_RVA: 0x44a3414
    private void Update()
    {
        float elapsed = global::UnityEngine.Time.time - startTime;
        if (canUpdate)
        {
            float eval = LightCurve.Evaluate(elapsed / GraphTimeMultiplier);
            lightSource.intensity = eval * GraphIntensityMultiplier;
        }
        if (elapsed >= GraphTimeMultiplier)
        {
            canUpdate = false;
        }
    }
}
