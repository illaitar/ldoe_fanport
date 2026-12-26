// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationChestContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationChestContainer : global::Client.Game.Battle.Location.Generation.HelperTools.LocationObjectBaseContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.GameObject GameObject;
        public global::UnityEngine.Collider Collider;
        public global::UnityEngine.Transform UseTransform;
        public global::UnityEngine.Transform TargetTransform;
        public global::UnityEngine.SphereCollider UseCollider;
        public global::UnityEngine.AI.NavMeshObstacle Obstacle;
        public global::UnityEngine.BoxCollider ResourceChecker;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform ChestLidTransform;
        public global::UnityEngine.Vector3 ChestLidOpenRotation;
        public int LockCountForOpenLid;
        public global::UnityEngine.GameObject OpenedGo;
        public global::UnityEngine.GameObject ClosedGo;
        public int LockCountForOpenGo;
        public global::Assets.Core.Any.SfxController OpenSfx;
        public int LockCountForOpenSfx;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject MiniMapIconLive;
        public global::UnityEngine.GameObject MiniMapIconLoot;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.PhysicalCollisionController> PhysicalCollisionControllers;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Collider[] ResourceCheckers;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Renderer[] _renderers;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform ViewStateParentTransform;

        // PORTED_RVA: 0x4ace8e8
        public global::UnityEngine.Collider[] ObjectResourceCheckers => ResourceCheckers;

        // PORTED_RVA: 0x4ace8f0
        public global::UnityEngine.Transform GetTransform()
        {
            return Transform;
        }

        // PORTED_RVA: 0x4ace8f8
        public global::UnityEngine.Transform GetHpBarTransform()
        {
            return Transform;
        }

        // PORTED_RVA: 0x4ace900
        public void SetVisible(bool state)
        {
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].gameObject.SetSafeActive(state);
            }
        }

        // PORTED_RVA: 0x4acc200
        public LocationChestContainer()
        {
        }

        // PORTED_RVA: 0x4ace978
        global::UnityEngine.Coroutine global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer.StartCoroutine(global::System.Collections.IEnumerator routine)
        {
            return StartCoroutine(routine);
        }

        // PORTED_RVA: 0x4ace980
        void global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer.StopCoroutine(global::UnityEngine.Coroutine routine)
        {
            StopCoroutine(routine);
        }

        // PORTED_RVA: 0x4ace988
        void global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer.StopCoroutine(global::System.Collections.IEnumerator routine)
        {
            StopCoroutine(routine);
        }
    }
}
