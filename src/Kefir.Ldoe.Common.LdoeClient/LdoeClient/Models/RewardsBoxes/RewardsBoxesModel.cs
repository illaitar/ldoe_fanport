// PORTED_CLASS: LdoeClient.Models.RewardsBoxes.RewardsBoxesModel
using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.RewardsBox;

namespace LdoeClient.Models.RewardsBoxes
{
    public class RewardsBoxesModel : IRewardsBoxesModel, IEnumerable<IRewardsBoxModel>, IEnumerable
    {
        private readonly IDictionary<string, RewardsBoxModel> _models = new Dictionary<string, RewardsBoxModel>();
        private readonly ITickModel _tickModel;

        // PORTED_RVA: 0x89677a4
        public event Action<IRewardsBoxModel> Added;

        // PORTED_RVA: 0x8967904
        public event Action<IRewardsBoxModel> Removed;

        // PORTED_RVA: 0x89508dc
        public RewardsBoxesModel(IUpdater<IUserEntity> updater, IModels<IRewardsBox> models, ITickModel tickModel, INow userNow)
        {
            _tickModel = tickModel;
            foreach (IRewardsBox model in models)
            {
                RewardsBoxModel rewardsBoxModel = new RewardsBoxModel(updater, model, userNow);
                _models.Add(rewardsBoxModel.Id, rewardsBoxModel);
            }
        }

        // PORTED_RVA: 0x8967a64
        private void OnEnableChanged(IRewardsBoxModel model, bool value)
        {
            if (value)
            {
                CallAdded(model);
            }
            else
            {
                CallRemoved(model);
            }
        }

        // PORTED_RVA: 0x8967ac4
        private void OnTick()
        {
            foreach (RewardsBoxModel model in _models.Values)
            {
                model.Tick();
            }
        }

        // PORTED_RVA: 0x8967a8c
        private void CallAdded(IRewardsBoxModel model)
        {
            Added?.Invoke(model);
        }

        // PORTED_RVA: 0x8967aa8
        private void CallRemoved(IRewardsBoxModel model)
        {
            Removed?.Invoke(model);
        }

        // PORTED_RVA: 0x8967ddc
        public IEnumerator<IRewardsBoxModel> GetEnumerator()
        {
            foreach (IRewardsBoxModel model in _models.Values)
            {
                if (model.Enabled)
                {
                    yield return model;
                }
            }
        }

        // PORTED_RVA: 0x8967e70
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8952d40
        public void AddListeners()
        {
            _tickModel.Tick += OnTick;
            foreach (RewardsBoxModel model in _models.Values)
            {
                model.EnableChanged += OnEnableChanged;
                model.AddListeners();
            }
        }

        // PORTED_RVA: 0x8953f8c
        public void RemoveListeners()
        {
            _tickModel.Tick -= OnTick;
            foreach (RewardsBoxModel model in _models.Values)
            {
                model.EnableChanged -= OnEnableChanged;
                model.RemoveListeners();
            }
        }
    }
}
