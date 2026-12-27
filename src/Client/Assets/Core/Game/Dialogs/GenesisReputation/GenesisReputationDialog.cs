// PORTED_CLASS: Assets.Core.Game.Dialogs.GenesisReputation.GenesisReputationDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.GenesisReputation.Containers;
using Assets.Core.Game.Dialogs.GenesisReputation.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Resources;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GenesisReputation
{
    public class GenesisReputationDialog : ModalDialogController
    {
        [SerializeField]
        private GenesisReputationDialogContainer _container;
        private GenesisReputationDialogViewDescription _viewDescription;
        private GenesisTabDescription _currentTabDescription;
        private IExperienceResource _currentExperience;

        // PORTED_RVA: 0x5171300
        protected override void OnInit()
        {
            _container.GenesisProgressInfoController.Init(_manager);
            _container.GenesisSpecialRewardCellsController.Init(_manager);
            AddListeners();
        }

        // PORTED_RVA: 0x51715dc
        protected override void OnShow()
        {
            string contentView = GetParam<string>("content_view", null);
            if (string.IsNullOrEmpty(contentView))
            {
                contentView = "genesis_reputation_dialog";
            }

            _viewDescription = new GenesisReputationDialogViewDescription(_manager.References.ContentViews[contentView].ParamsNode);
            _container.GenesisTabsPanelController.Init(_viewDescription, _manager);
            _container.NpcImage.sprite = _manager.LoadManager.GetSprite(_viewDescription.NpcIconId);
            _container.NpcBubbleState.State = _viewDescription.NpcBubbleState;
            _container.Root.SetActive(true);

            object tabIndexParam = GetParam<object>("tab_index", null);
            IAmount tabIndexAmount = FactoryManager.Factory.Build<IAmount>(new object[] { tabIndexParam });
            int tabIndex = (int)tabIndexAmount.Generate(_manager.Player, _manager.Player.Context.Arguments);
            if (tabIndex >= _viewDescription.GenesisTabDescriptions.Count)
            {
                tabIndex = 0;
            }

            VisualizeDescription(_viewDescription.GenesisTabDescriptions[tabIndex], false);
        }

        // PORTED_RVA: 0x5172074
        private void OnTabSelected(GenesisTabDescription description)
        {
            VisualizeDescription(description, false);
        }

        // PORTED_RVA: 0x517204c
        private void VisualizeDescription(GenesisTabDescription description, bool animate = false)
        {
            UpdateData(description);
            UpdateDialog(animate);
        }

        // PORTED_RVA: 0x5172090
        private void UpdateData(GenesisTabDescription description)
        {
            _currentTabDescription = description;
            _currentExperience = _manager.Player.Get<IResourceCollection>("resources").Get<IExperienceResource>(_currentTabDescription.ExperienceId);
        }

        // PORTED_RVA: 0x51721d0
        private void UpdateDialog(bool animate)
        {
            if (_currentTabDescription.WorkRequirement.Check(_manager.Player))
            {
                DrawDialog(animate);
            }
            else
            {
                LockDialog();
            }
        }

        // PORTED_RVA: 0x51722c4
        private void DrawDialog(bool animate)
        {
            _container.GenesisTabsPanelController.VisualizeDescription(_currentTabDescription);
            _container.GenesisProgressInfoController.VisualizeDescription(_currentTabDescription, animate);
            _container.GenesisSpecialRewardCellsController.VisualizeDescription(_currentTabDescription);
            _container.DialogHeaderLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.DialogLabel, true);
            UpdateBubbleMessage();
            UpdateTakeRewardButton();
            _container.LockTabState.State = 0;
        }

        // PORTED_RVA: 0x517240c
        private void LockDialog()
        {
            _container.GenesisTabsPanelController.VisualizeDescription(_currentTabDescription);
            UpdateBubbleMessage();
            LockRewardButton();
            _container.LockTabState.State = 1;
        }

        // PORTED_RVA: 0x51726dc
        private void UpdateBubbleMessage()
        {
            _container.BubbleLabel.text = LocalizationManager.GetTermTranslation(_currentTabDescription.Message, true);
        }

        // PORTED_RVA: 0x5172788
        private void UpdateTakeRewardButton()
        {
            _container.TakeRewardButton.interactable = _currentExperience.CurrentLevelIndex < _currentExperience.RecountedLevelIndex;
        }

        // PORTED_RVA: 0x51728c0
        private void LockRewardButton()
        {
            _container.TakeRewardButton.interactable = false;
        }

        // PORTED_RVA: 0x51728e8
        private void OnTakeRewardButtonClick()
        {
            IRequirement requirement = GetTakeRewardRequirement();
            if (!requirement.Check(_manager.Player))
            {
                ShowNotifyFullInventory();
                return;
            }

            _currentExperience.LevelUp(_manager.Player, _currentExperience.CurrentLevelIndex + 1);
            VisualizeDescription(_currentTabDescription, true);
        }

        // PORTED_RVA: 0x5172c90
        private void ShowNotifyFullInventory()
        {
            _container.AnimationOfNotifyFullInventory.StopAndReset();
            _container.AnimationOfNotifyFullInventory.Play();
        }

        // PORTED_RVA: 0x5172ae8
        private IRequirement GetTakeRewardRequirement()
        {
            if (_currentExperience.IsMaxLevel)
            {
                return _currentTabDescription.TakeInfinityRewardRequirement;
            }

            return _currentTabDescription.TakeRewardsRequirements[_currentExperience.CurrentLevelIndex];
        }

        // PORTED_RVA: 0x5172cdc
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x5172cec
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x51714e4
        private void AddListeners()
        {
            _container.TakeRewardButton.onClick.AddListener(OnTakeRewardButtonClick);
            _container.GenesisTabsPanelController.TabSelected += OnTabSelected;
        }

        // PORTED_RVA: 0x5172dc4
        private void RemoveListeners()
        {
            _container.TakeRewardButton.onClick.RemoveListener(OnTakeRewardButtonClick);
            _container.GenesisTabsPanelController.TabSelected -= OnTabSelected;
        }

        // PORTED_RVA: 0x5172f6c
        protected override void OnDispose()
        {
            RemoveListeners();
            _container.GenesisTabsPanelController.Dispose();
            _container.GenesisProgressInfoController.Dispose();
            _container.GenesisSpecialRewardCellsController.Dispose();
        }

        // PORTED_RVA: 0x5172fd4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x5173068
        public GenesisReputationDialog()
        {
        }
    }
}
