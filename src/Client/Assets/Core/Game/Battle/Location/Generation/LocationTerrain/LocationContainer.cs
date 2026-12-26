// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer
namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject LocationObject;
        public global::UnityEngine.Transform LocationTransform;
        public global::ReflectionController ReflectionController;
        [global::UnityEngine.SpaceAttribute]
        public global::Unity.AI.Navigation.NavMeshSurface NavMeshSurface;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject LocationCollider;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Material SwampWaterMaterial;
        public global::UnityEngine.GameObject SwampReed;
        public global::UnityEngine.Material SwampReedMaterial;

        // PORTED_RVA: 0x4b20d6c
        public LocationContainer()
        {
        }
    }
}
