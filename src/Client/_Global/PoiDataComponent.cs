// PORTED_CLASS: PoiDataComponent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class PoiDataComponent : global::UnityEngine.MonoBehaviour
{
    public global::PoiConnectionType ConnectionType;
    public global::UnityEngine.Transform geometryCenter;
    public global::UnityEngine.Transform[] jointPoints;
    public float shockwave = 10f;
    public float shockwaveRadius = 10f;
    public bool leftOriented;
    public int originId;

    // PORTED_RVA: 0x44b7288
    public PoiDataComponent()
    {
    }
}
