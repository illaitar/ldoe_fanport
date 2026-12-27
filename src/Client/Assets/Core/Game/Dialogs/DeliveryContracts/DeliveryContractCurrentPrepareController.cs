// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractCurrentPrepareController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.DeliveryContracts
{
    public class DeliveryContractCurrentPrepareController : DeliveryContractCurrentControllerBase
    {
        // PORTED_RVA: 0x51f6ad4
        public DeliveryContractCurrentPrepareController(GameManager manager, DeliveryContractsViewModel viewModel, DeliveryContractViewDescription viewDescription, DeliveryContractItemContainer container)
            : base(manager, viewModel, viewDescription, container)
        {
        }

        // PORTED_RVA: 0x51f6ad8
        protected override void OnInit()
        {
            ResourceViewDescription rewardView = _manager.References.ResourceViewDescriptions[_viewDescription.RewardResourceId];
            _container.RewardIcon.sprite = _manager.LoadManager.GetSprite(rewardView.Icon);
            if (!string.IsNullOrEmpty(_viewDescription.AdditionalRewardResourceId))
            {
                ResourceViewDescription addRewardView = _manager.References.ResourceViewDescriptions[_viewDescription.AdditionalRewardResourceId];
                _container.AdditionalRewardIcon.sprite = _manager.LoadManager.GetSprite(addRewardView.Icon);
            }
            for (int i = 0; i < _viewDescription.PossibleRewards.Count; i++)
            {
                _container.PossibleRewards[i].Init(_manager, _viewDescription.PossibleRewards[i]);
            }
            _container.ButtonsStateGroup.State = 3;
            UpdateButton();
        }

        // PORTED_RVA: 0x51f6da8
        private void UpdateButton()
        {
            _container.CancelButton.interactable = !_viewModel.CanStart();
        }

        // PORTED_RVA: 0x51f6ee0
        private void OnCancelButtonClick()
        {
            _viewModel.CancelPreparing();
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
        }

        // PORTED_RVA: 0x51f72a0
        private void OnSlotsChanged()
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x51f72a4
        protected override void OnAttach()
        {
            _viewModel.SlotsChanged += OnSlotsChanged;
            _container.CancelButton.onClick.AddListener(OnCancelButtonClick);
        }

        // PORTED_RVA: 0x51f7438
        protected override void OnDetach()
        {
            _viewModel.SlotsChanged -= OnSlotsChanged;
            _container.CancelButton.onClick.RemoveListener(OnCancelButtonClick);
        }

        // PORTED_RVA: 0x51f75cc
        protected override void OnDispose()
        {
            foreach (DeliveryContractPossibleRewardController reward in _container.PossibleRewards)
            {
                reward.Dispose();
            }
        }
    }
}
