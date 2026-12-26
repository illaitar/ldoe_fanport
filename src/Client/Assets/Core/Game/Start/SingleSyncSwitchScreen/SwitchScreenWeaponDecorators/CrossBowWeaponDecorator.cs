// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.CrossBowWeaponDecorator
using Assets.Core.Game.Battle.Equipment;
using Extensions;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators
{
    public class CrossBowWeaponDecorator : SwitchScreenWeaponDecoratorBase
    {
        // PORTED_RVA: 0x48275c8
        public override void Decorate(EquipmentController equipment, CharacterSwitchScreenContainer characterContainer)
        {
            BowContainer bowContainer = (BowContainer)equipment.WeaponContainer;
            bowContainer.FollowObject.ResetFollow(true);
            bowContainer.FollowObject.Target = characterContainer.LeftLegTransform;
            bowContainer.MaxArrows.SetSafeActive(true);
            bowContainer.HalfArrows.SetSafeActive(true);
            if (!bowContainer.MinArrows.activeSelf)
            {
                bowContainer.MinArrows.SetActive(true);
            }
        }

        // PORTED_RVA: 0x48276a8
        public CrossBowWeaponDecorator()
        {
        }
    }
}
