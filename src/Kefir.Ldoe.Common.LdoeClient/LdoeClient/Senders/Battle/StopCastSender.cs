// PORTED_CLASS: LdoeClient.Senders.Battle.StopCastSender
using LdoeClient.Controllers.SyncUnreliableUdpInputGenerator;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Network;
using LdoeClient.Senders.Base;

namespace LdoeClient.Senders.Battle
{
    public class StopCastSender : BaseMessageSender
    {
        private readonly BattleSyncUnreliableUdpInputGenerator _inputGenerator;
        private bool _enabled;
        private IPlayerEntityModel _playerEntityModel;

        // PORTED_RVA: 0x893539c
        public StopCastSender(IUdpWrapper wrapper, BattleSyncUnreliableUdpInputGenerator inputGenerator)
            : base(wrapper)
        {
            _inputGenerator = inputGenerator;
        }

        // PORTED_RVA: 0x89353e0
        public void Init(IPlayerEntityModel playerEntityModel)
        {
            _playerEntityModel = playerEntityModel;
        }

        // PORTED_RVA: 0x89353e8
        public void Enable()
        {
            _enabled = true;
        }

        // PORTED_RVA: 0x89353f4
        public void Disable()
        {
            _enabled = false;
        }

        // PORTED_RVA: 0x89353fc
        public void Send(string spellDescriptionId)
        {
            if (CheckRequest(spellDescriptionId))
            {
                _inputGenerator.SetStopInput();
            }
        }

        // PORTED_RVA: 0x893542c
        private bool CheckRequest(string spellDescriptionId)
        {
            return _enabled
                && _wrapper.IsAuthenticated
                && _playerEntityModel.HealthModel.IsLive
                && _playerEntityModel.SelectedSpellField.SelectedSpell.SpellDescription != null
                && _playerEntityModel.SelectedSpellField.SelectedSpell.SpellDescription.Id == spellDescriptionId
                && !_playerEntityModel.SelectedSpellField.SelectedSpell.IsCompleted
                && !_playerEntityModel.SelectedSpellField.SelectedSpell.IsInterrupted;
        }

        // PORTED_RVA: 0x8935b5c
        public void Dispose()
        {
            _playerEntityModel = null;
            _enabled = false;
        }
    }
}
