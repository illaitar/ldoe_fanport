// PORTED_CLASS: Assets.Core.GameCache.BattleSinglePoolItemController
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.GameCache
{
    public class BattleSinglePoolItemController : PoolItemController
    {
        protected BattleContext BattleContext;

        // PORTED_RVA: 0x5b52130
        protected void BattleContentInit(BattleContext battleContent)
        {
            BattleContext = battleContent;
            InnerInit(battleContent.ManagerModelView.CacheManager);
        }

        // PORTED_RVA: 0x5b521a0
        public BattleSinglePoolItemController()
        {
        }
    }
}
