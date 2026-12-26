// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.FlamethrowerDecorator
using Assets.Core.Game.Battle.Equipment;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators
{
    public class FlamethrowerDecorator : SwitchScreenWeaponDecoratorBase
    {
        // PORTED_RVA: 0x48276b0
        public override void Decorate(EquipmentController equipment, CharacterSwitchScreenContainer characterContainer)
        {
            BowContainer bowContainer = (BowContainer)equipment.WeaponContainer;
            bowContainer.FollowObject.ResetFollow(true);
            bowContainer.FollowObject.Target = characterContainer.BackTransform;
        }

        // PORTED_RVA: 0x4827760
        public FlamethrowerDecorator()
        {
        }
    }
}
