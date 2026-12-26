// PORTED_CLASS: Assets.Core.Manager.Triggers.Model.EnemyTargetCharacterTriggerModel
namespace Assets.Core.Manager.Triggers.Model
{
    public class EnemyTargetCharacterTriggerModel : global::Assets.Core.Manager.Triggers.Model.CharacterTriggerModel<global::Assets.Core.Manager.Triggers.Description.SimpleTriggerDescription>
    {
        // PORTED_RVA: 0x57d2d8c
        public EnemyTargetCharacterTriggerModel(global::Assets.Core.Manager.Triggers.Description.SimpleTriggerDescription description, global::Assets.Core.Models.Characters.CharacterModel character)
            : base(description, character)
        {
        }

        // PORTED_RVA: 0x57d2dec
        public override void Attach()
        {
            _character.EnemyTarget.Selected += OnEnemySelected;
        }

        // PORTED_RVA: 0x57d2e90
        private void OnEnemySelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Users.LocationObject.ILocationObject> self, global::Assets.Core.Models.Users.LocationObject.ILocationObject olditem, global::Assets.Core.Models.Users.LocationObject.ILocationObject newitem)
        {
            CallTriggered();
        }

        // PORTED_RVA: 0x57d2ed8
        public override void Detach()
        {
            _character.EnemyTarget.Selected -= OnEnemySelected;
        }
    }
}
