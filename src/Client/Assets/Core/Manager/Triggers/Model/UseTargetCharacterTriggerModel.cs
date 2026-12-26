// PORTED_CLASS: Assets.Core.Manager.Triggers.Model.UseTargetCharacterTriggerModel
namespace Assets.Core.Manager.Triggers.Model
{
    public class UseTargetCharacterTriggerModel : global::Assets.Core.Manager.Triggers.Model.CharacterTriggerModel<global::Assets.Core.Manager.Triggers.Description.SimpleTriggerDescription>
    {
        // PORTED_RVA: 0x57d4318
        public UseTargetCharacterTriggerModel(global::Assets.Core.Manager.Triggers.Description.SimpleTriggerDescription description, global::Assets.Core.Models.Characters.CharacterModel character)
            : base(description, character)
        {
        }

        // PORTED_RVA: 0x57d4378
        public override void Attach()
        {
            _character.UseTarget.Selected += OnUseTargetSelected;
        }

        // PORTED_RVA: 0x57d441c
        private void OnUseTargetSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Users.LocationObject.ILocationObject> self, global::Assets.Core.Models.Users.LocationObject.ILocationObject olditem, global::Assets.Core.Models.Users.LocationObject.ILocationObject newitem)
        {
            CallTriggered();
        }

        // PORTED_RVA: 0x57d4464
        public override void Detach()
        {
            _character.UseTarget.Selected -= OnUseTargetSelected;
        }
    }
}
