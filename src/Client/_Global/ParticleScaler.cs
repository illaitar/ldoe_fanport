// PORTED_CLASS: ParticleScaler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.ExecuteInEditMode]
public class ParticleScaler : global::UnityEngine.MonoBehaviour
{
    public float ParticleScale = 1f;
    public bool AlsoScaleGameobject;
    private float _prevScale;

    // PORTED_RVA: 0x44a4104
    public ParticleScaler()
    {
    }

    // PORTED_RVA: 0x44a4014
    public void Start()
    {
        _prevScale = ParticleScale;
    }

    // PORTED_RVA: 0x44a4020
    public void Update()
    {
    }

    // PORTED_RVA: 0x44a4024
    private void ScaleShurikenSystems(float scaleFactor)
    {
    }

    // PORTED_RVA: 0x44a4028
    private void ScaleTrailRenderers(float scaleFactor)
    {
        global::UnityEngine.TrailRenderer[] components = GetComponentsInChildren<global::UnityEngine.TrailRenderer>();
        for (int i = 0; i < components.Length; i++)
        {
            global::UnityEngine.TrailRenderer trail = components[i];
            trail.startWidth *= scaleFactor;
            trail.endWidth *= scaleFactor;
        }
    }
}
