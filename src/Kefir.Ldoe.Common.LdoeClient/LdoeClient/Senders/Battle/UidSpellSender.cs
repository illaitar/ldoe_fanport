// PORTED_CLASS: LdoeClient.Senders.Battle.UidSpellSender
using LdoeClient.Controllers.SyncUnreliableUdpInputGenerator;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Model.Spell;
using Models.SpellCastChecker;

namespace LdoeClient.Senders.Battle
{
    public class UidSpellSender : BaseMessageSender
    {
        private readonly ISpellDescription _spellDescription;
        private readonly ISpellCastChecker _spellCastChecker;
        private ISpellCastEntityModel _characterModel;
        private BattleSyncUnreliableUdpInputGenerator _inputGenerator;

        // PORTED_RVA: 0x8935b80
        public UidSpellSender(IUdpWrapper wrapper, ISpellDescription spellDescription, ISpellCastChecker spellCastChecker)
            : base(wrapper)
        {
            _spellDescription = spellDescription;
            _spellCastChecker = spellCastChecker;
        }

        // PORTED_RVA: 0x8935be0
        public void Init(ISpellCastEntityModel characterModel, BattleSyncUnreliableUdpInputGenerator inputGenerator)
        {
            _characterModel = characterModel;
            _inputGenerator = inputGenerator;
        }

        // PORTED_RVA: 0x8935c10
        public void Send(int targetId)
        {
            if (CheckRequest(targetId))
            {
                _inputGenerator.SetUidSpellCastInput(_spellDescription.Id, targetId);
            }
        }

        // PORTED_RVA: 0x8935cec
        private bool CheckRequest(int targetId)
        {
            return _wrapper.IsAuthenticated && IsCanCast(targetId);
        }

        // PORTED_RVA: 0x8935db4
        private bool IsCanCast(int targetId)
        {
            return _spellCastChecker.CheckCommon(_characterModel.EntityForBehavior, _spellDescription, _characterModel.SpellCastController)
                & _spellCastChecker.CheckUid(_characterModel.EntityForBehavior, _spellDescription, targetId)
                & _spellDescription.SpellTarget.CheckCastUid(_characterModel.EntityForBehavior, targetId, _spellDescription);
        }
    }
}
