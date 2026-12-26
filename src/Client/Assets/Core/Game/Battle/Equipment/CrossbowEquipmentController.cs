// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.CrossbowEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class CrossbowEquipmentController : global::Assets.Core.Game.Battle.Equipment.BowEquipmentController
    {
        // PORTED_RVA: 0x4aa6380
        protected override void GetQuiverTransform(global::Assets.Core.Game.Battle.Character.CharacterContainer container)
        {
            _bowContainer.FollowObject.Target = container.AnimatorController.LeftLegTransform;
        }

        // PORTED_RVA: 0x4aa63b4
        public override global::Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.ISwitchScreenWeaponDecorator GetSwitchScreenWeaponDecorator()
        {
            return new global::Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.CrossBowWeaponDecorator();
        }

        // PORTED_RVA: 0x4aa6408
        public CrossbowEquipmentController()
        {
        }
    }
}
