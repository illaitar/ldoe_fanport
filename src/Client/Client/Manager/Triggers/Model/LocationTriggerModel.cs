// PORTED_CLASS: Client.Manager.Triggers.Model.LocationTriggerModel
using Assets.Core.Manager.Triggers.Description;
using Assets.Core.Manager.Triggers.Model;
using Assets.Core.Models.Characters;
using Assets.Core.Models.GlobalMapMovementModel;

namespace Client.Manager.Triggers.Model
{
    public class LocationTriggerModel : CharacterTriggerModel<SimpleTriggerDescription>
    {
        private readonly GlobalMapMovement _globalMapMovement;

        // PORTED_RVA: 0x4d8ded8
        public LocationTriggerModel(SimpleTriggerDescription description, CharacterModel character)
            : base(description, character)
        {
            _globalMapMovement = character.Context.Player.Get<GlobalMapMovement>("global_map");
        }

        // PORTED_RVA: 0x4d8df98
        public override void Attach()
        {
            _globalMapMovement.Changed += OnGlobalMapMovementChanged;
        }

        // PORTED_RVA: 0x4d8e028
        public override void Detach()
        {
            _globalMapMovement.Changed -= OnGlobalMapMovementChanged;
        }

        // PORTED_RVA: 0x4d8e0b8
        private void OnGlobalMapMovementChanged()
        {
            CallTriggered();
        }
    }
}
