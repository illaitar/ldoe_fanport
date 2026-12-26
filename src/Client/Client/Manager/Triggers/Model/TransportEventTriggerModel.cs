// PORTED_CLASS: Client.Manager.Triggers.Model.TransportEventTriggerModel
using Assets.Core.Manager;
using Assets.Core.Manager.Triggers.Description;
using Assets.Core.Manager.Triggers.Model;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Transport;

namespace Client.Manager.Triggers.Model
{
    internal class TransportEventTriggerModel : CharacterTriggerModel<TransportEventTriggerDescription>
    {
        private TransportModel _transport;

        // PORTED_RVA: 0x4d8e100
        public TransportEventTriggerModel(TransportEventTriggerDescription description, CharacterModel character)
            : base(description, character)
        {
            UpdateTransport();
        }

        // PORTED_RVA: 0x4d8e19c
        public override void Attach()
        {
            _character.TransportChanged += OnTransportChanged;
        }

        // PORTED_RVA: 0x4d8e22c
        public override void Detach()
        {
            _character.TransportChanged -= OnTransportChanged;
            Unsubscribe();
        }

        // PORTED_RVA: 0x4d8e38c
        private void OnTransportChanged()
        {
            UpdateTransport();
            CallTriggered();
        }

        // PORTED_RVA: 0x4d8e168
        private void UpdateTransport()
        {
            Unsubscribe();
            _transport = _character.Transport;
            Subscribe();
        }

        // PORTED_RVA: 0x4d8e3dc
        private void Subscribe()
        {
            if (_transport != null)
            {
                _transport.Context.ModelView.GameEventsManager.Subscribe(_description.EventId, Commit);
            }
        }

        // PORTED_RVA: 0x4d8e2c4
        private void Unsubscribe()
        {
            if (_transport != null)
            {
                _transport.Context.ModelView.GameEventsManager.Unsubscribe(_description.EventId, Commit);
            }
        }

        // PORTED_RVA: 0x4d8e4a4
        private void Commit(EventInvokeInfo info)
        {
            CallTriggered();
        }
    }
}
