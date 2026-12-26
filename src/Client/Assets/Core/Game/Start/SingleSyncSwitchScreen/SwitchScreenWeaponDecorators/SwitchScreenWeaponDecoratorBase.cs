// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.SwitchScreenWeaponDecoratorBase
using Assets.Core.Game.Battle.Equipment;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators
{
    public abstract class SwitchScreenWeaponDecoratorBase : ISwitchScreenWeaponDecorator
    {
        public abstract void Decorate(EquipmentController equipment, CharacterSwitchScreenContainer characterContainer);

        // PORTED_RVA: 0x48275c0
        protected SwitchScreenWeaponDecoratorBase()
        {
        }
    }
}
