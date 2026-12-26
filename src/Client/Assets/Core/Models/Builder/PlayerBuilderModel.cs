// PORTED_CLASS: Assets.Core.Models.Builder.PlayerBuilderModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Horde;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Builder
{
    public class PlayerBuilderModel : IPlayerBuilderModel, Model.IModel, SerializableModels.ISerializableObject
    {
        private bool _hordeAttacked;
        private IHordeDescription _horde;

        // PORTED_RVA: 0x5e740f4
        // PORTED_RVA: 0x5e74190
        public event PlayerBuilderModelAttackedHandler Attacked;

        // PORTED_RVA: 0x5e740ec
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5e74378
        public bool HordeAttacked => _hordeAttacked;

        // PORTED_RVA: 0x5e74380
        public IHordeDescription Horde => _horde;

        // PORTED_RVA: 0x5e7422c
        public PlayerBuilderModel(IDictionary<string, object> initNode)
        {
            _hordeAttacked = initNode.GetBool("horde_attacked", false);
            string hordeId = initNode.GetString("horde_id", string.Empty);
            if (!string.IsNullOrEmpty(hordeId))
            {
                _horde = References.Instance.Hordes[hordeId];
            }
        }

        // PORTED_RVA: 0x5e74388
        public void HordeAttack(string hordeId)
        {
            IHordeDescription horde = References.Instance.Hordes[hordeId];
            if (_horde == null || horde.Priority > _horde.Priority)
            {
                _hordeAttacked = true;
                _horde = References.Instance.Hordes[hordeId];
                MarkChanged();
            }
        }

        // PORTED_RVA: 0x5e7464c
        public void ConfirmHordeAttack()
        {
            _hordeAttacked = false;
            IHordeDescription horde = _horde;
            _horde = null;
            CallAttacked(horde);
        }

        // PORTED_RVA: 0x5e74584
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5e74680
        private void CallAttacked(IHordeDescription hordeDescription)
        {
            Attacked?.Invoke(this, hordeDescription);
            MarkChanged();
        }

        // PORTED_RVA: 0x5e746b0
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("horde_attacked", _hordeAttacked);
            writer.NextValue();
            writer.WriteKeyValue("horde_id", _horde != null ? _horde.Id : string.Empty);
            writer.WriteDictionaryEnd();
        }
    }
}
