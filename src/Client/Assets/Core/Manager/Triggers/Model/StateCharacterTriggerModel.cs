// PORTED_CLASS: Assets.Core.Manager.Triggers.Model.StateCharacterTriggerModel
namespace Assets.Core.Manager.Triggers.Model
{
    public class StateCharacterTriggerModel : global::Assets.Core.Manager.Triggers.Model.CharacterTriggerModel<global::Assets.Core.Manager.Triggers.Description.StateTriggerDescription>
    {
        private readonly global::Assets.Core.Models.State.IState _state;

        // PORTED_RVA: 0x57d3a20
        public StateCharacterTriggerModel(global::Assets.Core.Manager.Triggers.Description.StateTriggerDescription description, global::Assets.Core.Models.Characters.CharacterModel character)
            : base(description, character)
        {
            _state = _character.States[_description.State];
        }

        // PORTED_RVA: 0x57d3b24
        public override void Attach()
        {
            _state.Changed += OnStateChanged;
        }

        // PORTED_RVA: 0x57d3c14
        private void OnStateChanged(global::Assets.Core.Models.State.IState state)
        {
            CallTriggered();
        }

        // PORTED_RVA: 0x57d3c5c
        public override void Detach()
        {
            _state.Changed -= OnStateChanged;
        }
    }
}
