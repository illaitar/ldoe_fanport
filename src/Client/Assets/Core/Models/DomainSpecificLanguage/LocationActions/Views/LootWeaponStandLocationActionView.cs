// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.LootWeaponStandLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class LootWeaponStandLocationActionView : UnlockChestLocationActionView
    {
        // PORTED_RVA: 0x4632064
        public LootWeaponStandLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x463206c
        public override void LockFurniture()
        {
        }

        // PORTED_RVA: 0x4632070
        public override bool IsUnlocked(IFurnitureBuilding furnitureBuilding)
        {
            return furnitureBuilding.IsBroken;
        }

        // PORTED_RVA: 0x4632110
        protected override IInventories GetInventories()
        {
            return ((WorkbenchFurnitureBuilding)_structureController.Building).Workbench.InputInventories;
        }
    }
}
