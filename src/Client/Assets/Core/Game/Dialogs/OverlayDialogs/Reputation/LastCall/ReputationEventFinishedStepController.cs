// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.ReputationEventFinishedStepController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.Descriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall
{
    public sealed class ReputationEventFinishedStepController : BaseCoreController, IReputationStepController
    {
        private readonly GameManager _manager;
        private readonly ReputationLastCallDialogContainer _container;
        private readonly ReputationEventFinishedStepDescription _description;
        private readonly IEnumerable<SingleRewardInfo> _rewardInfos;
        private IList<RewardCell> _rewardCells;

        // PORTED_RVA: 0x4f64458
        // PORTED_RVA: 0x4f64508
        public event Action<bool> Completed;

        // PORTED_RVA: 0x4f645b8
        public ReputationEventFinishedStepController(
            GameManager manager,
            ReputationLastCallDialogContainer container,
            ReputationEventFinishedStepDescription description,
            IEnumerable<SingleRewardInfo> rewardInfos)
        {
            _manager = manager;
            _container = container;
            _description = description;
            _rewardInfos = rewardInfos;
        }

        // PORTED_RVA: 0x4f6462c
        protected override void OnActivate()
        {
            InitView();
            Attach();
        }

        // PORTED_RVA: 0x4f64858
        private void Attach()
        {
            _container.GetRewardsButton.onClick.AddListener(CallCompleted);
        }

        // PORTED_RVA: 0x4f64644
        private void InitView()
        {
            _container.SetTitle(
                _description.TitleTerm,
                _description.DescriptionTerm,
                _manager.LoadManager.GetSprite(_description.BackgroundIcon));
            _container.SetGetRewardsButton(GetRewardsButtonState.Simple, _description.GetRewardsButtonLabelTerm, null);
            _container.SetVipPoints(0);
            _container.SetReputationLevel(null);
            _rewardCells = RewardsDrawer.CreateAndDrawRewards<RewardCell>(
                _manager,
                _rewardInfos,
                _container.RewardsRoot,
                new Left<string, GameObject>("prefab_LastCallItemCell"));
            _container.SetRewardsCount(_description.RewardsCountTerm, _rewardCells.Count);
        }

        // PORTED_RVA: 0x4f64eac
        private void CallCompleted()
        {
            Completed?.Invoke(true);
        }

        // PORTED_RVA: 0x4f64ecc
        private void Detach()
        {
            _container.GetRewardsButton.onClick.RemoveListener(CallCompleted);
        }

        // PORTED_RVA: 0x4f64f64
        protected override void OnDeactivate()
        {
            Detach();
            foreach (RewardCell rewardCell in _rewardCells)
            {
                rewardCell.Dispose();
                UnityEngine.Object.Destroy(rewardCell.gameObject);
            }

            _rewardCells.Clear();
        }
    }
}
