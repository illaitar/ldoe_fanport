// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationResourceContainer
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationResourceContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.GameObject GameObject;
        public global::UnityEngine.Transform MeshTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.AI.NavMeshObstacle Obstacle;
        public global::UnityEngine.Collider Collider;
        public global::UnityEngine.Collider ColliderDistance;
        public global::UnityEngine.SphereCollider UseCollider;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform ResourceTransform;
        public global::UnityEngine.Rigidbody ResourceRigidbody;
        public global::UnityEngine.Renderer ResourceRenderer;
        public global::UnityEngine.Material ResourceMaterial;
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> AdditionalRenderers;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform RemainsTransform;
        public global::UnityEngine.MeshRenderer RemainsRenderer;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject FractureObject;
        public global::UnityEngine.Renderer FractureRenderer;
        [global::UnityEngine.SpaceAttribute]
        public float DissolveSpeed = 1f;
        public float DisableFallingShadowDelay = -1f;
        public global::UnityEngine.Vector2 RigidbodyFallDirection = new global::UnityEngine.Vector2(0f, 360f);
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject MiniMapIconLive;
        public global::UnityEngine.GameObject MiniMapIconLoot;
        [global::UnityEngine.HideInInspector]
        public global::UnityEngine.GameObject MiniMapIconCustom;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.PhysicalCollisionController> PhysicalCollisionControllers;

        // PORTED_RVA: 0x4ad3054
        public LocationResourceContainer()
        {
        }
    }
}
