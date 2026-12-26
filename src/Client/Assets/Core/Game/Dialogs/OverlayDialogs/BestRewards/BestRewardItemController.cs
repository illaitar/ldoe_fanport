// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BestRewards.BestRewardItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BestRewards
{
    public class BestRewardItemController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private BestRewardItemContainer _container;

        private GameManager _manager;
        private BestRewardsItemViewDescription _rewardViewDescription;

        // PORTED_RVA: 0x4fa7e44
        public void Init(GameManager manager, BestRewardsItemViewDescription rewardItem)
        {
            _manager = manager;
            _rewardViewDescription = rewardItem;
            SetIcon();
            SetAmount();
            SetStatus(rewardItem);
            SetElementalModifier(rewardItem);
        }

        // PORTED_RVA: 0x4fa7fb0
        private void SetStatus(BestRewardsItemViewDescription rewardItem)
        {
            _container.ClaimedStatus.SetSafeActive(rewardItem.ClaimedRequirement.Check(_manager.Player));
            _container.LockStatus.enabled = !rewardItem.AvailableRequirement.Check(_manager.Player);
        }

        // PORTED_RVA: 0x4fa7e9c
        private void SetIcon()
        {
            _container.Icon.sprite = _manager.LoadManager.GetSprite(_rewardViewDescription.Sprite);
        }

        // PORTED_RVA: 0x4fa7eec
        private void SetAmount()
        {
            int count = Convert.ToInt32(_rewardViewDescription.Stack.Item2);
            _container.Amount.enabled = count > 1;
            if (count > 1)
            {
                _container.Amount.text = _rewardViewDescription.Stack.Item2;
            }
        }

        // PORTED_RVA: 0x4fa8140
        private void SetElementalModifier(BestRewardsItemViewDescription rewardItem)
        {
            WeaponStackSlotsHelper
                .GetElementalAttackViewDescription(_manager.References, rewardItem.Stack.Item1)
                .Draw(_container, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x4fa826c
        public void OnPointerDown(PointerEventData eventData)
        {
            if (string.IsNullOrEmpty(_rewardViewDescription.Stack.Item1))
            {
                return;
            }

            if (_manager.References.InventoryStacks.ContainsKey(_rewardViewDescription.Stack.Item1))
            {
                _manager.ModelView.TooltipModelView.ShowStackTooltipByTag(
                    _rewardViewDescription.Stack.Item1,
                    _container.ImageRect.position,
                    Vector3.up * _container.ImageRect.rect.height * 0.5f);
            }
            else if (_manager.References.ResourceViewDescriptions.ContainsKey(_rewardViewDescription.Stack.Item1))
            {
                _manager.ModelView.TooltipModelView.ShowResourceTooltip(
                    _rewardViewDescription.Stack.Item1,
                    _container.ImageRect.position,
                    Vector3.up * _container.ImageRect.rect.height * 0.5f);
            }
        }

        // PORTED_RVA: 0x4fa85e0
        public void OnPointerUp(PointerEventData eventData)
        {
            if (!string.IsNullOrEmpty(_rewardViewDescription.Stack.Item1))
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x4fa8630
        public override void Dispose()
        {
            if (_manager != null)
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x4fa86c4
        public BestRewardItemController()
        {
        }
    }
}
