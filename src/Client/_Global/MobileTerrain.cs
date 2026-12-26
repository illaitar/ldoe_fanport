// PORTED_CLASS: MobileTerrain
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.SelectionBase]
public class MobileTerrain : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.MeshCollider MaskCollider;
    [global::UnityEngine.HeaderAttribute("Clusters")]
    [global::UnityEngine.SpaceAttribute]
    public bool Clusters;
    public bool ShowClusters;
    [global::UnityEngine.RangeAttribute(15f, 30f)]
    public int ClusterSize = 15;
    [global::UnityEngine.HideInInspector]
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.Vector3[] _clustersPosition;
    private bool dirtyClusters;
    public global::UnityEngine.Vector2Int WorldSize = global::UnityEngine.Vector2Int.one;
    public global::UnityEngine.Vector2Int WorldOffset = global::UnityEngine.Vector2Int.zero;
    public string AssetPath = "Assets/Resources/Prefabs/GlobalMapScreen/globalMapGrass.asset";
    [global::UnityEngine.SpaceAttribute]
    public global::Prefabs.GlobalMapScreen.FBX.Scripts.GrassData[] GrassPrefabs;
    [global::UnityEngine.HideInInspector]
    [global::UnityEngine.SerializeField]
    private global::System.Collections.Generic.List<global::UnityEngine.GameObject> _childGroups = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();

    // PORTED_RVA: 0x44bc568
    public MobileTerrain()
    {
    }
}
