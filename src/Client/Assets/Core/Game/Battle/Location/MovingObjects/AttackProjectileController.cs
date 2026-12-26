// PORTED_CLASS: Assets.Core.Game.Battle.Location.MovingObjects.AttackProjectileController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MovingObjects
{
    public class AttackProjectileController : global::Assets.Core.GameCache.SinglePoolItemController
    {
        public global::Assets.Core.Game.Battle.Location.MovingObjects.AttackProjectileContainer Container;
        private global::UnityEngine.Vector3 _cachedPosition;

        // PORTED_RVA: 0x4ac64e8
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            InnerInit(manager.CacheManager);
            _cachedPosition = Container.Transform.position;
        }

        // PORTED_RVA: 0x4ac652c
        public void SetTransform(global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation)
        {
            Container.Transform.position = position;
            Container.Transform.rotation = rotation;
        }

        // PORTED_RVA: 0x4ac659c
        public override void Dispose()
        {
            base.Dispose();
            Container.Transform.position = _cachedPosition;
        }

        // PORTED_RVA: 0x4ac65d4
        public AttackProjectileController()
        {
        }
    }
}
