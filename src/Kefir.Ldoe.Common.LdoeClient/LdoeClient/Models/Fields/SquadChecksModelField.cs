// PORTED_CLASS: LdoeClient.Models.Fields.SquadChecksModelField
using System;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.SquadChecksModel;

namespace LdoeClient.Models.Fields
{
    public class SquadChecksModelField : ISquadChecksModelField, IListener
    {
        private readonly IUpdater<IEntity> _updater;
        private readonly ISquadChecksModel _squadChecksModel;
        private bool _isDirty;

        // PORTED_RVA: 0x89b0664
        // PORTED_RVA: 0x89b0700
        public event Action Changed;

        // PORTED_RVA: 0x89b0b74
        public ISquadChecksModel SquadChecksModel => _squadChecksModel;

        // PORTED_RVA: 0x89b079c
        public SquadChecksModelField(IUpdater<IEntity> updater, ISquadChecksModel squadChecksModel)
        {
            _updater = updater;
            _squadChecksModel = squadChecksModel;
        }

        // PORTED_RVA: 0x89b07e0
        private void OnSquadChecksChanged()
        {
            _isDirty = true;
        }

        // PORTED_RVA: 0x89b07ec
        public void AddListener()
        {
            _updater.Updated += OnUpdated;
            _squadChecksModel.Updated += OnSquadChecksChanged;
        }

        // PORTED_RVA: 0x89b0998
        private void OnUpdated(long ts)
        {
            if (_isDirty)
            {
                _isDirty = false;
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x89b09c0
        public void RemoveListener()
        {
            _updater.Updated -= OnUpdated;
            _squadChecksModel.Updated -= OnSquadChecksChanged;
        }
    }
}
