// PORTED_CLASS: Assets.Core.Game.GlobalMap.Road.MapBorder
namespace Assets.Core.Game.GlobalMap.Road
{
    [global::UnityEngine.ExecuteInEditMode]
    public class MapBorder : global::UnityEngine.MonoBehaviour
    {
        public string TierId;
        public global::UnityEngine.GameObject Root;
        public global::UnityEngine.MeshCollider Collider;
        public global::UnityEngine.MeshFilter Mesh;
        [global::UnityEngine.HideInInspector]
        public global::UnityEngine.Transform PointsParent;
        [global::UnityEngine.HideInInspector]
        public global::System.Collections.Generic.List<global::UnityEngine.Vector2> Points;

        // PORTED_RVA: 0x483dc94
        public MapBorder()
        {
        }
    }
}
