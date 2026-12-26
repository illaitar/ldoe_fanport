// PORTED_CLASS: Assets.Core.Manager.Triggers.Model.ChangeEquippedWeaponTriggerModel
namespace Assets.Core.Manager.Triggers.Model
{
    public class ChangeEquippedWeaponTriggerModel : global::Assets.Core.Manager.Triggers.Model.CharacterTriggerModel<global::Assets.Core.Manager.Triggers.Description.SimpleTriggerDescription>
    {
        // PORTED_RVA: 0x57d29ac
        public ChangeEquippedWeaponTriggerModel(global::Assets.Core.Manager.Triggers.Description.SimpleTriggerDescription description, global::Assets.Core.Models.Characters.CharacterModel character)
            : base(description, character)
        {
        }

        // PORTED_RVA: 0x57d2a0c
        public override void Attach()
        {
            _character.WeaponCell.StackAdded += WeaponSwitched;
            _character.WeaponCell.StackRemoved += WeaponSwitched;
        }

        // PORTED_RVA: 0x57d2ba8
        private void WeaponSwitched(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            CallTriggered();
        }

        // PORTED_RVA: 0x57d2bf0
        public override void Detach()
        {
            _character.WeaponCell.StackAdded -= WeaponSwitched;
            _character.WeaponCell.StackRemoved -= WeaponSwitched;
        }
    }
}
