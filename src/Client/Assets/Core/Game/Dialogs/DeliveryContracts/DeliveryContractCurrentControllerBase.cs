// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractCurrentControllerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Resources;
using Client.UI.Common.ToolTip;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.DeliveryContracts
{
    public abstract class DeliveryContractCurrentControllerBase
    {
        private IResource _rewardResource;
        private IResource _additionalRewardResource;
        protected readonly GameManager _manager;
        protected readonly DeliveryContractsViewModel _viewModel;
        protected readonly DeliveryContractItemContainer _container;
        protected readonly DeliveryContractViewDescription _viewDescription;
        private readonly ToolTipController _rewardResourceToolTip;

        // PORTED_RVA: 0x51f4ba0
        protected DeliveryContractCurrentControllerBase(GameManager manager, DeliveryContractsViewModel viewModel, DeliveryContractViewDescription viewDescription, DeliveryContractItemContainer container)
        {
            _manager = manager;
            _viewModel = viewModel;
            _container = container;
            _viewDescription = viewDescription;
            _rewardResourceToolTip = new ToolTipController(_manager.ModelView.TooltipModelView, _container.RewardGuiClickController, (RectTransform)_container.RewardGuiClickController.transform);
        }

        // PORTED_RVA: 0x51f4cf4
        public void Init()
        {
            _rewardResource = _manager.Player.Resources[_viewDescription.RewardResourceId];
            _container.DifficultyStateGroup.State = _viewDescription.Difficulty;
            _container.PremiumStateGroup.State = _viewDescription.IsPremium ? 1 : 0;
            _container.CaptionLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.Caption, true);
            _container.DescriptionLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.Description, true);
            _container.PossibleRewardsButton.gameObject.SetSafeActive(_viewModel.ViewDescription.ShowPossibleRewards);
            PlayCounter(_container.RewardCounter, (float)_rewardResource.GetAmount(), true);
            ResourceViewDescription rewardView = _manager.References.ResourceViewDescriptions[_rewardResource.Id];
            string rewardIcon = string.IsNullOrEmpty(rewardView.IconSmall) ? _viewDescription.Icon : rewardView.IconSmall;
            _container.RewardIcon.sprite = _manager.LoadManager.GetSprite(rewardIcon);
            _container.Icon.sprite = _manager.LoadManager.GetSprite(_viewDescription.Icon);
            if (!string.IsNullOrEmpty(_viewDescription.AdditionalRewardResourceId))
            {
                _additionalRewardResource = _manager.Player.Resources[_viewDescription.AdditionalRewardResourceId];
                PlayCounter(_container.AdditionalRewardCounter, (float)_additionalRewardResource.GetAmount(), true);
                ResourceViewDescription addRewardView = _manager.References.ResourceViewDescriptions[_additionalRewardResource.Id];
                _container.AdditionalRewardIcon.sprite = _manager.LoadManager.GetSprite(addRewardView.IconSmall);
            }
            else
            {
                _additionalRewardResource = null;
            }
            _rewardResourceToolTip.SetResourceInfo(_viewDescription.RewardResourceId);
            _rewardResourceToolTip.Activate();
            OnInit();
            Attach();
        }

        // PORTED_RVA: 0x51f55d4
        private void RewardResourceOnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            PlayCounter(_container.RewardCounter, (float)newValue);
            PlayCounterChanged(_container.RewardColorAnimation, _container.RewardScaleAnimation, newValue > oldValue);
        }

        // PORTED_RVA: 0x51f56a8
        private void AdditionalRewardResourceOnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            PlayCounter(_container.AdditionalRewardCounter, (float)newValue);
            PlayCounterChanged(_container.AdditionalRewardColorAnimation, _container.AdditionalRewardScaleAnimation, newValue > oldValue);
        }

        // PORTED_RVA: 0x51f537c
        private void PlayCounter(CounterAnimation counter, float value, bool immediately = false)
        {
            counter.Stop();
            counter.From = counter.CurrentValue;
            counter.To = value;
            counter.Play(immediately);
        }

        // PORTED_RVA: 0x51f5628
        private void PlayCounterChanged(ColorAnimation colorAnimation, ScaleAnimation scaleAnimation, bool isIncremented)
        {
            colorAnimation.To = isIncremented ? _container.PositiveColor : _container.NegativeColor;
            colorAnimation.Play();
            scaleAnimation.Play();
        }

        // PORTED_RVA: 0x51f56fc
        private void OnPossibleRewardsButtonClicked()
        {
            ShowPossibleRewards();
        }

        // PORTED_RVA: 0x51f5700
        private void ShowPossibleRewards()
        {
            if (!_viewModel.ViewDescription.ShowPossibleRewards)
            {
                return;
            }
            List<string> eventGroup = _viewModel.ViewDescription.EventGroups[_viewDescription.EventsGroup];
            List<(IReward, float)> eventsRewardData = new List<(IReward, float)>();
            foreach (string eventId in eventGroup)
            {
                DeliveryContractsEventViewDescription evt = _manager.References.DeliveryContractsView.Events[eventId];
                if (_manager.References.Requirements[evt.RequirementId].Requirement.Check(_manager.Player))
                {
                    eventsRewardData.Add((_manager.References.Rewards[evt.RewardId].Reward, (float)evt.Probability));
                }
            }
            foreach (string eventId in _viewDescription.AdditionalEvents)
            {
                DeliveryContractsEventViewDescription evt = _manager.References.DeliveryContractsView.Events[eventId];
                if (_manager.References.Requirements[evt.RequirementId].Requirement.Check(_manager.Player))
                {
                    eventsRewardData.Add((_manager.References.Rewards[evt.RewardId].Reward, (float)evt.Probability));
                }
            }
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "rewards_info", GetRewardsToDraw(eventsRewardData) },
                { "title", _manager.References.DeliveryContractsView.PossibleRewardsTitle },
                { "description", _manager.References.DeliveryContractsView.PossibleRewardsDescription }
            };
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("possible_rewards_list", param));
        }

        // PORTED_RVA: 0x51f61b8
        private IEnumerable<SingleRewardInfo> GetRewardsToDraw(List<(IReward, float)> eventsRewardData)
        {
            Dictionary<(string, double), SingleRewardInfo> result = new Dictionary<(string, double), SingleRewardInfo>();
            foreach ((IReward reward, float probability) in eventsRewardData)
            {
                foreach (SingleRewardInfo info in reward.GetInfo(_manager, _manager.EntityContext.Arguments, true))
                {
                    if (_manager.References.InventoryStacks.ContainsKey(info.Id))
                    {
                        info.SetDropChance(info.DropChance * probability);
                        (string, double) key = (info.Id, info.Amount);
                        if (!result.TryGetValue(key, out SingleRewardInfo existing))
                        {
                            result.Add(key, info);
                        }
                        else if (existing.DropChance < info.DropChance)
                        {
                            result[key] = info;
                        }
                    }
                }
            }
            return result.Values;
        }

        // PORTED_RVA: 0x51f53d4
        private void Attach()
        {
            _rewardResource.AmountChanged += RewardResourceOnAmountChanged;
            _container.PossibleRewardsButton.onClick.AddListener(OnPossibleRewardsButtonClicked);
            if (_additionalRewardResource != null)
            {
                _additionalRewardResource.AmountChanged += AdditionalRewardResourceOnAmountChanged;
            }
            OnAttach();
        }

        // PORTED_RVA: 0x51f6808
        private void Detach()
        {
            _rewardResource.AmountChanged -= RewardResourceOnAmountChanged;
            _container.PossibleRewardsButton.onClick.RemoveListener(OnPossibleRewardsButtonClicked);
            if (_additionalRewardResource != null)
            {
                _additionalRewardResource.AmountChanged -= AdditionalRewardResourceOnAmountChanged;
            }
            OnDetach();
        }

        // PORTED_RVA: 0x51f6a10
        public void Dispose()
        {
            Detach();
            _rewardResourceToolTip.Deactivate();
            _container.RewardCounter.Stop();
            _container.RewardColorAnimation.StopAndReset();
            _container.RewardScaleAnimation.StopAndReset();
            _container.AdditionalRewardCounter.Stop();
            _container.AdditionalRewardColorAnimation.StopAndReset();
            _container.AdditionalRewardScaleAnimation.StopAndReset();
            OnDispose();
        }

        protected abstract void OnInit();
        protected abstract void OnAttach();
        protected abstract void OnDetach();
        protected abstract void OnDispose();
    }
}
