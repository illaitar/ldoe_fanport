// PORTED_CLASS: Assets.Core.Game.Battle.Location.ThrowableItems.ThrowableItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.ThrowableItems
{
    public class ThrowableItemContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer
    {
        public global::UnityEngine.Rigidbody Rigidbody;
        public global::Assets.Core.Game.Battle.Location.PhysicalCollisionController PhysicalCollisionController;
        public global::UnityEngine.Collider[] ResourceCheckers;
        public global::UnityEngine.TrailRenderer TrailRenderer;
        public global::UnityEngine.ParticleSystem[] ParticleSystems;

        // PORTED_RVA: 0x4ac32a0
        public global::UnityEngine.Collider[] ObjectResourceCheckers => ResourceCheckers;

        // PORTED_RVA: 0x4ac32a8
        // PORTED_RVA: 0x4ac32b0
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Any.SfxController StartSfx { get; private set; }

        // PORTED_RVA: 0x4ac32b8
        // PORTED_RVA: 0x4ac32c0
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Any.SfxController DestroySfx { get; private set; }

        // PORTED_RVA: 0x4ac32c8
        // PORTED_RVA: 0x4ac32d0
        [field: global::UnityEngine.SerializeField]
        public float DestructProjectileDelayTimer { get; private set; }

        // PORTED_RVA: 0x4ac32d8
        // PORTED_RVA: 0x4ac32e4
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector3 DestroySfxRotation { get; private set; }

        // PORTED_RVA: 0x4ac32f0
        public global::UnityEngine.Transform GetTransform() => transform;

        // PORTED_RVA: 0x4ac32f8
        public global::UnityEngine.Transform GetHpBarTransform() => transform;

        // PORTED_RVA: 0x4ac3300
        public void Init(string id, global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 rotation, string scenario, string pointOfInterestId)
        {
        }

        // PORTED_RVA: 0x4ac3304
        public void SetVisible(bool state)
        {
        }

        // PORTED_RVA: 0x4ac3308
        public ThrowableItemContainer()
        {
        }

        // PORTED_RVA: 0x4ac3310
        global::UnityEngine.Coroutine global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer.StartCoroutine(global::System.Collections.IEnumerator routine) => StartCoroutine(routine);

        // PORTED_RVA: 0x4ac3318
        void global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer.StopCoroutine(global::UnityEngine.Coroutine routine) => StopCoroutine(routine);

        // PORTED_RVA: 0x4ac3320
        void global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer.StopCoroutine(global::System.Collections.IEnumerator routine) => StopCoroutine(routine);
    }
}
