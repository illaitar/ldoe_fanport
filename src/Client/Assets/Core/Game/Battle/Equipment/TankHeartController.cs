// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.TankHeartController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Equipment
{
    public class TankHeartController : global::Assets.Core.Game.Battle.Equipment.EquipmentController
    {
        public global::Assets.Core.Game.Battle.Equipment.TankHeartContainer Container;

        // PORTED_RVA: 0x4aacebc
        public virtual void Init(global::Assets.Core.Manager.GameManager manager)
        {
            Container.StickTransform.SetParent(CachedGo.transform, false);
            Container.HearTransform.SetParent(CachedGo.transform, false);
            CachedGo.SetSafeActive(true);
            ManagerInit(manager);
        }

        // PORTED_RVA: 0x4aacf74
        public void PlayBleedingFx()
        {
            if (Container.BleedingFx != null)
            {
                Container.BleedingFx.Play();
            }
        }

        // PORTED_RVA: 0x4aad010
        public override void Dispose()
        {
            Detach();
            Container.StickTransform.SetParent(CachedGo.transform, false);
            Container.HearTransform.SetParent(CachedGo.transform, false);
            CachedGo.SetSafeActive(false);
            if (IsInited)
            {
                IsInited = false;
                Manager.CacheManager.Release(this);
                Manager = null;
            }
        }

        // PORTED_RVA: 0x4aad104
        public TankHeartController()
        {
        }
    }
}
