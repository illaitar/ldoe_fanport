// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.StandardMultipleOfferRewardCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using UnityEngine;

namespace Assets.Core.Game.Shop.RewardInfo
{
    [RequireComponent(typeof(StandardMultipleOfferRewardCellContainer))]
    public sealed class StandardMultipleOfferRewardCell : RewardCell
    {
        private StandardMultipleOfferRewardCellContainer _rewardContainer;

        // PORTED_RVA: 0x48d47fc
        protected override void OnInit()
        {
            base.OnInit();
            _rewardContainer = _container as StandardMultipleOfferRewardCellContainer;
        }

        // PORTED_RVA: 0x48d4880
        protected override void OnDraw()
        {
            base.OnDraw();
            UpdateRewardWithChoiceView();
            if (_rewardContainer != null && _rewardContainer.HiddenRewardButton != null)
            {
                _rewardContainer.HiddenRewardButton.onClick.AddListener(OnHiddenRewardButtonClick);
            }
        }

        // PORTED_RVA: 0x48d49e4
        protected override void OnHide()
        {
            base.OnHide();
            if (_rewardContainer != null)
            {
                _rewardContainer.SetRewardWithChoiceState(false, false, 0);
                if (_rewardContainer.HiddenRewardButton != null)
                {
                    _rewardContainer.HiddenRewardButton.onClick.RemoveListener(OnHiddenRewardButtonClick);
                }
            }
        }

        // PORTED_RVA: 0x48d4c44
        private void OnHiddenRewardButtonClick()
        {
            if (TryGetRewardWithChoice(out RewardWithChoiceReward reward))
            {
                OpenRewardWithChoiceDialog(reward);
            }
        }

        // PORTED_RVA: 0x48d4c80
        public void UpdateRewardSizeState(StandardMultipleOfferRewardSize size)
        {
            if (_rewardContainer != null)
            {
                _rewardContainer.SetRewardSizeState(size);
            }
        }

        // PORTED_RVA: 0x48d4cc4
        public void UpdateModulesCountView(bool hasModules, string modulesCountText)
        {
            if (_rewardContainer != null)
            {
                _rewardContainer.SetActiveWeaponSlots(hasModules);
                _rewardContainer.SetWeaponSlots(modulesCountText);
            }
        }

        // PORTED_RVA: 0x48d497c
        private void UpdateRewardWithChoiceView()
        {
            if (_rewardContainer != null)
            {
                bool hasChoice = TryGetRewardWithChoice(out _);
                bool selected = hasChoice && IsRewardWithChoiceSelected();
                _rewardContainer.SetRewardWithChoiceState(hasChoice, selected, _info != null ? _info.Rarity : 0);
            }
        }

        // PORTED_RVA: 0x48d4d08
        private bool IsRewardWithChoiceSelected()
        {
            return _info != null
                && _info.AdditionalData != null
                && _info.AdditionalData.TryGetValue("reward_with_choice_selected_option_id", out object value)
                && value is string str
                && !string.IsNullOrEmpty(str);
        }

        // PORTED_RVA: 0x48d4e14
        public StandardMultipleOfferRewardCell()
        {
        }
    }
}
