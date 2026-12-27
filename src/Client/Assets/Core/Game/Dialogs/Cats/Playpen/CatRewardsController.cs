// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatRewardsController
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Cats.NewKitten;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatRewardsController : BaseCoreController
    {
        private enum HideRewardsRankTextsState
        {
            NotHide = 0,
            Hide = 1
        }

        public enum RewardState
        {
            Generated = 0,
            Locked = 1,
            NotGenerated = 2
        }

        private readonly GameManager _manager;
        private readonly List<CatRewardItemContainer> _rewardsList;
        private readonly CatData _catData;
        private readonly (string, string) _randomRewardTooltipData;
        private readonly TooltipModelView _tooltipModelView;
        private readonly Button _selectButton;
        private readonly bool _hideRewardsTexts;
        private CancellationTokenSource _cts;

        // PORTED_RVA: 0x5281250, 0x52812ec
        public event Action OnRewardClicked;

        // PORTED_RVA: 0x52804c8
        public CatRewardsController(
            GameManager manager,
            List<CatRewardItemContainer> rewardsList,
            CatData catData,
            (string, string) randomRewardTooltipData,
            Button selectButton = null,
            bool hideRewardsTexts = false)
        {
            _manager = manager;
            _rewardsList = rewardsList;
            _catData = catData;
            _randomRewardTooltipData = randomRewardTooltipData;
            _selectButton = selectButton;
            _hideRewardsTexts = hideRewardsTexts;
            _tooltipModelView = _manager.ModelView.TooltipModelView;
        }

        // PORTED_RVA: 0x5281388
        protected override void OnActivate()
        {
            _cts = new CancellationTokenSource();
            TryToInitRewardsAsync(_cts.Token);
            Attach();
        }

        // PORTED_RVA: 0x5281674
        protected override void OnDeactivate()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
            Detach();
            DisposeRewards();
            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x52814d8
        private void Attach()
        {
            foreach (CatRewardItemContainer reward in _rewardsList)
            {
                reward.GuiClickController.AddOnTapAction(OnRandomRewardClicked);
            }
        }

        // PORTED_RVA: 0x52816e0
        private void Detach()
        {
            foreach (CatRewardItemContainer reward in _rewardsList)
            {
                reward.GuiClickController.RemoveOnTapAction(OnRandomRewardClicked);
            }
        }

        // PORTED_RVA: 0x5281ab8
        private void OnRandomRewardClicked(PointerEventData eventData, bool state)
        {
            if (state)
            {
                ShowRandomRewardTooltip(eventData.position);
                OnRewardClicked?.Invoke();
            }
            else
            {
                _tooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x5281b14
        private void ShowRandomRewardTooltip(Vector2 eventDataPosition)
        {
            _tooltipModelView.ShowTooltip(_randomRewardTooltipData.Item1, _randomRewardTooltipData.Item2, eventDataPosition, Vector3.zero);
        }

        // PORTED_RVA: 0x5281414, 0x5281bc4, 0x5282064
        private async void TryToInitRewardsAsync(CancellationToken token)
        {
            if (_catData == null)
            {
                return;
            }

            CatsHelper.DisposeCatRewards(_rewardsList);
            List<(bool, IWeightReward)> catRewards = _manager.Player.CatsModel.GetCatRewards(_catData);

            for (int i = 0; i < _rewardsList.Count && !token.IsCancellationRequested; i++)
            {
                CatRewardItemContainer container = _rewardsList[i];
                CatsHelper.InitSingleCatReward(_manager, catRewards, container, i, true);
                container.RewardCell.OnClick += OnRewardCellClicked;
                if (container.RewardRankActiveState != null)
                {
                    container.RewardRankActiveState.State = _hideRewardsTexts ? (int)HideRewardsRankTextsState.Hide : (int)HideRewardsRankTextsState.NotHide;
                }

                container.TargetButton = _selectButton;
                if (i % 3 == 0)
                {
                    await Task.Yield();
                }
            }
        }

        // PORTED_RVA: 0x528187c
        private void DisposeRewards()
        {
            CatsHelper.DisposeCatRewards(_rewardsList);
            foreach (CatRewardItemContainer container in _rewardsList)
            {
                container.RewardCell.OnClick -= OnRewardCellClicked;
                if (container.RewardRankActiveState != null)
                {
                    container.RewardRankActiveState.State = _hideRewardsTexts ? (int)HideRewardsRankTextsState.Hide : (int)HideRewardsRankTextsState.NotHide;
                }

                container.TargetButton = null;
            }
        }

        // PORTED_RVA: 0x5281ba8
        private void OnRewardCellClicked(RewardCell obj)
        {
            OnRewardClicked?.Invoke();
        }
    }
}
