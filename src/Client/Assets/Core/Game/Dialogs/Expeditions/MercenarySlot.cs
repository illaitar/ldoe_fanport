// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenarySlot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport.BattlerTransportSlot;
using Models.Model.Battler.Transport.Data;
using Models.Model.Mercenaries.Mercenary;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenarySlot
    {
        private readonly GameManager _manager;
        private readonly Expedition _expedition;
        private readonly IBattlerTransportSlot _battlerTransportSlot;

        // PORTED_RVA: 0x5195c88
        public BattlerTransportMercenarySlotDescription Description { get; }

        // PORTED_RVA: 0x5195c90
        public BattlerTransportSlotType Type => _battlerTransportSlot.Description.Type;

        // PORTED_RVA: 0x5195da4
        // PORTED_RVA: 0x5195dac
        public bool IsMercenarySet { get; private set; }

        // PORTED_RVA: 0x5195db4
        // PORTED_RVA: 0x5195dbc
        public IMercenary CurrentMercenary { get; private set; }

        // PORTED_RVA: 0x5195dc4
        public MercenarySlot(
            GameManager manager,
            BattlerTransportMercenarySlotDescription description,
            Expedition expedition,
            IBattlerTransportSlot battlerTransportSlot)
        {
            Description = description;
            _manager = manager;
            _expedition = expedition;
            _battlerTransportSlot = battlerTransportSlot;
        }

        // PORTED_RVA: 0x5195e38
        public void SetMercenaryInSlot(string id)
        {
            if (_manager == null || _expedition == null)
            {
                return;
            }

            IEither<IValue, IMercenary> mercenaryEither = _manager.Player.NewMercenaries.GetMercenary(id);
            if (!mercenaryEither.IsRight)
            {
                return;
            }

            CurrentMercenary = mercenaryEither.AsRight;
            _battlerTransportSlot.SetMercenary(mercenaryEither.AsRight);
            IsMercenarySet = true;
            _expedition.OnMercenaryInSlotChanged();
        }

        // PORTED_RVA: 0x5192d9c
        public void UnsetSetMercenaryInSlot()
        {
            if (_manager == null || _expedition == null)
            {
                return;
            }

            _battlerTransportSlot.Clear();
            CurrentMercenary = null;
            IsMercenarySet = false;
            _expedition.OnMercenaryInSlotChanged();
        }
    }
}
