// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.AfkModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.AfkTs;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class AfkModel
    {
        private readonly IField<long> _tsField;

        // PORTED_RVA: 0x8a4ffe0
        public event Action TsChanged;

        // PORTED_RVA: 0x8a5013c
        public long Ts
        {
            get
            {
                return _tsField.Value;
            }
        }

        // PORTED_RVA: 0x8a44d70
        public AfkModel(IUpdater<IBattleCharacterEntity> updater, IAfkTs afkTs)
        {
            _tsField = new GenericField<IAfkTs, long>(
                updater,
                handler => afkTs.TsChanged += handler,
                handler => afkTs.TsChanged -= handler,
                () => afkTs.Ts);
        }

        // PORTED_RVA: 0x8a50120
        private void OnTsChanged(string entityId, long oldValue, long newValue)
        {
            if (TsChanged != null)
            {
                TsChanged();
            }
        }

        // PORTED_RVA: 0x8a474c4
        public void AddListener()
        {
            _tsField.ValueChanged += OnTsChanged;
            _tsField.AddListener();
        }

        // PORTED_RVA: 0x8a4848c
        public void RemoveListener()
        {
            _tsField.ValueChanged -= OnTsChanged;
            _tsField.RemoveListener();
        }
    }
}
