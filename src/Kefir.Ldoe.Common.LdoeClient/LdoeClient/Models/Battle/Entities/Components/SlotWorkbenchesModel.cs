// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.SlotWorkbenchesModel
#pragma warning disable 0649
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.SlotWorkbenchEntities;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class SlotWorkbenchesModel : ISlotWorkbenchesModel
    {
        private Action<ISlotWorkbenchModel> Added;
        private Action<ISlotWorkbenchModel> Removed;
        private readonly IUpdater<IBattleCharacterEntity> _mainUpdater;
        private readonly ISlotWorkbenchEntities _entities;
        private readonly INow _battleNow;
        private readonly ITimers _timers;
        private readonly Dictionary<string, SlotWorkbenchModel> _workbenches = new Dictionary<string, SlotWorkbenchModel>();

        // PORTED_RVA: 0x8a575c8
        public SlotWorkbenchesModel(IUpdater<IBattleCharacterEntity> mainUpdater, ISlotWorkbenchEntities entities, INow battleNow, ITimers timers)
        {
            _mainUpdater = mainUpdater;
            _entities = entities;
            _battleNow = battleNow;
            _timers = timers;
        }

        // PORTED_RVA: 0x8a576b0
        public ISlotWorkbenchModel GetWorkbench(string entityId)
        {
            return _workbenches[entityId];
        }

        // PORTED_RVA: 0x8a57708
        private SlotWorkbenchModel AddWorkbenchModel(ISlotWorkbenchEntity entity)
        {
            SlotWorkbenchModel model = new SlotWorkbenchModel(_mainUpdater, entity, _battleNow, _timers);
            model.AddListener();
            _workbenches.Add(entity.Id, model);
            return model;
        }

        // PORTED_RVA: 0x8a57838
        private SlotWorkbenchModel RemoveWorkbenchModel(string entityId)
        {
            SlotWorkbenchModel model = _workbenches[entityId];
            model.RemoveListener();
            _workbenches.Remove(entityId);
            return model;
        }

        // PORTED_RVA: 0x8a578cc
        private void OnAdded(ISlotWorkbenchEntities entities, ISlotWorkbenchEntity entity)
        {
            SlotWorkbenchModel model = AddWorkbenchModel(entity);
            if (Added != null)
            {
                Added(model);
            }
        }

        // PORTED_RVA: 0x8a57904
        private void OnRemoved(ISlotWorkbenchEntities entities, ISlotWorkbenchEntity entity)
        {
            SlotWorkbenchModel model = RemoveWorkbenchModel(entity.Id);
            if (Removed != null)
            {
                Removed(model);
            }
        }

        // PORTED_RVA: 0x8a579d8
        public void AddListener()
        {
            foreach (ISlotWorkbenchEntity entity in _entities)
            {
                AddWorkbenchModel(entity);
            }

            _entities.Added += OnAdded;
            _entities.Removed += OnRemoved;
        }

        // PORTED_RVA: 0x8a57ddc
        public void RemoveListener()
        {
            _entities.Added -= OnAdded;
            _entities.Removed -= OnRemoved;
            foreach (SlotWorkbenchModel model in _workbenches.Values)
            {
                model.RemoveListener();
            }

            _workbenches.Clear();
        }
    }
}
