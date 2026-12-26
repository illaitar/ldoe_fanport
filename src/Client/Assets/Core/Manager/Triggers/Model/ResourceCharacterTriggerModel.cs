// PORTED_CLASS: Assets.Core.Manager.Triggers.Model.ResourceCharacterTriggerModel
namespace Assets.Core.Manager.Triggers.Model
{
    public class ResourceCharacterTriggerModel : global::Assets.Core.Manager.Triggers.Model.CharacterTriggerModel<global::Assets.Core.Manager.Triggers.Description.ResourceTriggerDescription>
    {
        private readonly global::Assets.Core.Models.Resources.IResource _resource;

        // PORTED_RVA: 0x57d3630
        public ResourceCharacterTriggerModel(global::Assets.Core.Manager.Triggers.Description.ResourceTriggerDescription description, global::Assets.Core.Models.Characters.CharacterModel character)
            : base(description, character)
        {
            _resource = _character.Stats.Get<global::Assets.Core.Models.Resources.IResource>(_description.Resource);
        }

        // PORTED_RVA: 0x57d3748
        public override void Attach()
        {
            _resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x57d3838
        private void OnAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            if (_description.Operation.Check(newValue, _description.Amount))
            {
                CallTriggered();
            }
        }

        // PORTED_RVA: 0x57d392c
        public override void Detach()
        {
            _resource.AmountChanged -= OnAmountChanged;
        }
    }
}
