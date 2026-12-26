// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.LootStoreContainerLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class LootStoreContainerLocationActionView : UnlockChestLocationActionView
    {
        // PORTED_RVA: 0x463205c
        public LootStoreContainerLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }
    }
}
