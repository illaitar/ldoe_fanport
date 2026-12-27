// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonRewardsPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Game.Shop.Controllers.ShopPacks.Dialogs;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Resources;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public class MidSeasonRewardsPanelController : MidSeasonPanelControllerBase
    {
        private MidSeasonRewardsPanelDescription _description;
        private IRequirementObserver _requirementObserver;
        private IInventories _storageRewardsInventory;
        [SerializeField]
        private MidSeasonRewardsPanelContainer _container;

        // PORTED_RVA: 0x4fc1848
        protected override void OnInit()
        {
            _container.RegularRewardController.Init(_manager, _dialogId);
            _container.SpecialRewardController.Init(_manager, _dialogId);
            _container.VipButton.onClick.AddListener(OnVipButtonClick);
        }

        // PORTED_RVA: 0x4fc1910
        protected override void OnShow(MidSeasonViewDescription description)
        {
            _description = description.RewardsPanelDescription;
            _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                _description.PremiumButtonActiveRequirement.Type,
                _manager.Player,
                _description.PremiumButtonActiveRequirement);
            UpdateVipButton(_requirementObserver);
            _requirementObserver.Attach();
            _requirementObserver.Completed += UpdateVipButton;
            _requirementObserver.Incompleted += UpdateVipButton;
            _storageRewardsInventory = _manager.Player.PlayerInventories.Get(_description.PlayerInventoryForStorageRewardsId);
            UpdateVipNotification(_storageRewardsInventory);
            _storageRewardsInventory.InventoryChanged += UpdateVipNotification;
            _container.DescriptionText.text = LocalizationManager.GetTermTranslation(_description.DescriptionId);
            _container.RegularRewardController.Show(_description.RegularReward);
            _container.SpecialRewardController.Show(_description.SpecialReward);
        }

        // PORTED_RVA: 0x4fc201c
        protected override void OnHide()
        {
            _requirementObserver.Detach();
            _requirementObserver.Completed -= UpdateVipButton;
            _requirementObserver.Incompleted -= UpdateVipButton;
            _requirementObserver = null;
            _storageRewardsInventory.InventoryChanged -= UpdateVipNotification;
            _storageRewardsInventory = null;
        }

        // PORTED_RVA: 0x4fc1e98
        private void UpdateVipButton(IRequirementObserver observer)
        {
            bool check = _description.PremiumButtonActiveRequirement.Check(_manager.Player);
            _container.VipButtonGo.SetActive(check);
            _container.VipButtonActiveGo.SetSafeActive(!check);
        }

        // PORTED_RVA: 0x4fc1f9c
        private void UpdateVipNotification(IInventories inventories)
        {
            if (_description == null)
            {
                return;
            }

            int count = GetStorageRewards();
            _container.VipNotification.SetActive(count > 0);
            _container.VipNotificationText.text = count.ToString();
        }

        // PORTED_RVA: 0x4fc22e8
        private int GetStorageRewards()
        {
            int count = _storageRewardsInventory.OccupiedCellsCount();
            foreach (string currencyId in _description.StoredCurrenciesIds)
            {
                if (_manager.Player.Get<IResourceCollection>("resources")[currencyId].GetAmount() > 0.0)
                {
                    count++;
                }
            }

            return count;
        }

        // PORTED_RVA: 0x4fc2644
        private void OnVipButtonClick()
        {
            if (_description == null)
            {
                return;
            }

            _description.PremiumClickReward.Award(_manager.Player, _manager.Player.Context.Arguments);
            ShopPackDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ShopPackDialogController>(_description.PremiumShopPackId);
            dialog.Setup(_description.ShopPackStandardViewDescription);
            dialog.Show();
        }

        // PORTED_RVA: 0x4fc27cc
        protected override void OnDispose()
        {
            _container.VipButton.onClick.RemoveListener(OnVipButtonClick);
            if (_requirementObserver != null)
            {
                _requirementObserver.Detach();
                _requirementObserver.Completed -= UpdateVipButton;
                _requirementObserver.Incompleted -= UpdateVipButton;
                _requirementObserver = null;
            }

            if (_storageRewardsInventory != null)
            {
                _storageRewardsInventory.InventoryChanged -= UpdateVipNotification;
                _storageRewardsInventory = null;
            }

            _container.RegularRewardController.Dispose();
            _container.SpecialRewardController.Dispose();
        }

        // PORTED_RVA: 0x4fc2b3c
        public MidSeasonRewardsPanelController()
        {
        }
    }
}
