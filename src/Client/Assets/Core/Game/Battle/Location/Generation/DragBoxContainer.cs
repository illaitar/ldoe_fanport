// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.DragBoxContainer
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class DragBoxContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.GameObject GameObject;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject NormalGo;
        public global::UnityEngine.GameObject BrokenGo;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Vector3 UsePoint;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Collider Collider;
        public global::UnityEngine.Transform UseTransform;
        public global::UnityEngine.SphereCollider UseCollider;
        public global::UnityEngine.AI.NavMeshObstacle Obstacle;
        public global::UnityEngine.BoxCollider ResourceChecker;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.ParticleSystem Sfx;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator BoxAnimator;
        public global::Assets.Core.Any.SfxInstanceController SfxInstanceController;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.DragBoxExtensionComponent> ExtensionComponents;

        // PORTED_RVA: 0x4aca6c0
        public DragBoxContainer()
        {
        }
    }
}
