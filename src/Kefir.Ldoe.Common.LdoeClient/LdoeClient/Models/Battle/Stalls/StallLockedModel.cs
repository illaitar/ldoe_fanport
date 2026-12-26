// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallLockedModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Stall;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallLockedModel
    {
        private readonly IField<bool> _lockedField;

        public event Action LockedChanged;

        // PORTED_RVA: 0x8a25a58
        public StallLockedModel(IUpdater<IBattleWorldEntity> updater, IStall stall)
        {
            // PORTED_RVA: 0x8a25efc
            // PORTED_RVA: 0x8a25fa4
            // PORTED_RVA: 0x8a26050
            _lockedField = new GenericField<IStall, bool>(
                updater,
                handler => stall.LockedChanged += handler,
                handler => stall.LockedChanged -= handler,
                () => stall.IsLocked);
        }

        // PORTED_RVA: 0x8a25c10
        private void OnLockedChange(string entityid, bool oldvalue, bool newvalue)
        {
            LockedChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a25c2c
        public void AddListener()
        {
            _lockedField.AddListener();
            _lockedField.ValueChanged += OnLockedChange;
        }

        // PORTED_RVA: 0x8a25d90
        public void RemoveListener()
        {
            _lockedField.RemoveListener();
            _lockedField.ValueChanged -= OnLockedChange;
        }
    }
}
