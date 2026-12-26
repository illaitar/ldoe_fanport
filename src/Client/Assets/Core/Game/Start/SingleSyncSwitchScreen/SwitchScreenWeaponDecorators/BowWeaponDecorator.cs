// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.BowWeaponDecorator
using Assets.Core.Game.Battle.Equipment;
using Extensions;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators
{
    public class BowWeaponDecorator : SwitchScreenWeaponDecoratorBase
    {
        // PORTED_RVA: 0x48274d8
        public override void Decorate(EquipmentController equipment, CharacterSwitchScreenContainer characterContainer)
        {
            BowContainer bowContainer = (BowContainer)equipment.WeaponContainer;
            bowContainer.FollowObject.ResetFollow(true);
            bowContainer.FollowObject.Target = characterContainer.BackTransform;
            bowContainer.MaxArrows.SetSafeActive(true);
            bowContainer.HalfArrows.SetSafeActive(true);
            if (!bowContainer.MinArrows.activeSelf)
            {
                bowContainer.MinArrows.SetActive(true);
            }
        }

        // PORTED_RVA: 0x48275b8
        public BowWeaponDecorator()
        {
        }
    }
}
