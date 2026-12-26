// PORTED_CLASS: Assets.Core.Manager.Triggers.Model.TransportResourceTriggerModel
namespace Assets.Core.Manager.Triggers.Model
{
    public class TransportResourceTriggerModel : global::Assets.Core.Manager.Triggers.Model.CharacterTriggerModel<global::Assets.Core.Manager.Triggers.Description.ResourceTriggerDescription>
    {
        private global::Assets.Core.Models.Resources.IResource _resource;

        // PORTED_RVA: 0x57d3d50
        public TransportResourceTriggerModel(global::Assets.Core.Manager.Triggers.Description.ResourceTriggerDescription description, global::Assets.Core.Models.Characters.CharacterModel character)
            : base(description, character)
        {
            UpdateTransport();
        }

        // PORTED_RVA: 0x57d3eb0
        public override void Attach()
        {
            _character.TransportChanged += OnTransportChanged;
        }

        // PORTED_RVA: 0x57d3f40
        public override void Detach()
        {
            _character.TransportChanged -= OnTransportChanged;
            DetachResource();
        }

        // PORTED_RVA: 0x57d40d8
        private void OnTransportChanged()
        {
            UpdateTransport();
            CallTriggered();
        }

        // PORTED_RVA: 0x57d3db8
        private void UpdateTransport()
        {
            DetachResource();
            _resource = _character.Transport?.Resources[_description.Resource];
            AttachResource();
        }

        // PORTED_RVA: 0x57d4128
        private void AttachResource()
        {
            if (_resource != null)
            {
                _resource.AmountChanged += OnAmountChanged;
            }
        }

        // PORTED_RVA: 0x57d3fd8
        private void DetachResource()
        {
            if (_resource != null)
            {
                _resource.AmountChanged -= OnAmountChanged;
            }
        }

        // PORTED_RVA: 0x57d4224
        private void OnAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            if (_description.Operation.Check(newValue, _description.Amount))
            {
                CallTriggered();
            }
        }
    }
}
