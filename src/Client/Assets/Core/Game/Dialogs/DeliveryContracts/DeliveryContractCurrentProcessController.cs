// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractCurrentProcessController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.DeliveryContracts
{
    public class DeliveryContractCurrentProcessController : DeliveryContractCurrentControllerBase
    {
        private IInventories _inventories;

        // PORTED_RVA: 0x51f7638
        public DeliveryContractCurrentProcessController(GameManager manager, DeliveryContractsViewModel viewModel, DeliveryContractViewDescription viewDescription, DeliveryContractItemContainer container)
            : base(manager, viewModel, viewDescription, container)
        {
        }

        // PORTED_RVA: 0x51f763c
        protected override void OnInit()
        {
            ResourceViewDescription rewardView = _manager.References.ResourceViewDescriptions[_viewDescription.RewardResourceId];
            _container.RewardIcon.sprite = _manager.LoadManager.GetSprite(rewardView.Icon);
            if (!string.IsNullOrEmpty(_viewDescription.AdditionalRewardResourceId))
            {
                ResourceViewDescription addRewardView = _manager.References.ResourceViewDescriptions[_viewDescription.AdditionalRewardResourceId];
                _container.AdditionalRewardIcon.sprite = _manager.LoadManager.GetSprite(addRewardView.Icon);
            }
            _inventories = _manager.Player.PlayerInventories.Get(_viewModel.ViewDescription.PlayerInventoryId);
            UpdateRewardItems();
            _container.ButtonsStateGroup.State = _viewModel.CanFinalize ? 4 : 5;
        }

        // PORTED_RVA: 0x51f77d4
        private void UpdateRewardItems()
        {
            _viewModel.UpdateRewardItems();
            DisposePossibleReward();
            for (int i = 0; i < _viewModel.RewardItems.Count; i++)
            {
                (int state, string stackId, int amount) = _viewModel.RewardItems[i];
                _container.PossibleRewards[i].Init(_manager, state, stackId, amount);
            }
        }

        // PORTED_RVA: 0x51f78b8
        public void UpdateView()
        {
            _container.ButtonsStateGroup.State = _viewModel.CanFinalize ? 4 : 5;
        }

        // PORTED_RVA: 0x51f8af0
        private void OnFinalizeButtonClick()
        {
            if (!_viewModel.CheckInventory())
            {
                _container.Notify.Show(LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full", true));
                return;
            }
            _inventories.InventoryChanged -= InventoriesOnInventoryChanged;
            _viewModel.FinalizeContract();
            _manager.SoundManager.PlaySound("audio_sounds_interface_cargo_delivered");
        }

        // PORTED_RVA: 0x51f8908
        private void DisposePossibleReward()
        {
            foreach (DeliveryContractPossibleRewardController reward in _container.PossibleRewards)
            {
                reward.Dispose();
            }
        }

        // PORTED_RVA: 0x51f9c6c
        private void InventoriesOnInventoryChanged(IInventories inventories)
        {
            UpdateRewardItems();
        }

        // PORTED_RVA: 0x51f9c70
        protected override void OnAttach()
        {
            _inventories.InventoryChanged += InventoriesOnInventoryChanged;
            _container.FinalizeButton.onClick.AddListener(OnFinalizeButtonClick);
        }

        // PORTED_RVA: 0x51f9dd0
        protected override void OnDetach()
        {
            _inventories.InventoryChanged -= InventoriesOnInventoryChanged;
            _container.FinalizeButton.onClick.RemoveListener(OnFinalizeButtonClick);
        }

        // PORTED_RVA: 0x51f9f30
        protected override void OnDispose()
        {
            DisposePossibleReward();
        }
    }
}
