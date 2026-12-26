// PORTED_CLASS: MB_PreserveLightmapData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

[ExecuteInEditMode]
public class MB_PreserveLightmapData : MonoBehaviour
{
    public int lightmapIndex;
    public Vector4 lightmapScaleOffset;

    // PORTED_RVA: 0x8cd5868
    private void Awake()
    {
        MeshRenderer r = GetComponent<MeshRenderer>();
        if (r == null)
        {
            Debug.LogError("The MB_PreserveLightmapData script must be on a GameObject with a MeshRenderer. There was no MeshRenderer on object:" + name);
            return;
        }
        if (r.lightmapIndex != -1)
        {
            lightmapIndex = r.lightmapIndex;
        }
        if (r.lightmapIndex == -1)
        {
            r.lightmapIndex = lightmapIndex;
        }
        lightmapScaleOffset = new Vector4(1f, 1f, 0f, 0f);
        r.lightmapScaleOffset = lightmapScaleOffset;
    }

    // PORTED_RVA: 0x8cd59e8
    public MB_PreserveLightmapData()
    {
    }
}
