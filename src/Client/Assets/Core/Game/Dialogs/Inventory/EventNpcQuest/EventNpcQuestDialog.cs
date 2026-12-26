// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcQuest.EventNpcQuestDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.EventNpcQuest.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcQuest
{
    public class EventNpcQuestDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private readonly Selection<EventNpcQuestRewardViewDescription> _selection = new Selection<EventNpcQuestRewardViewDescription>();
        private IRequirement _requirement;
        private EventNpcQuestContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private EventNpcQuestViewDescription _viewDescription;

        // PORTED_RVA: 0x50df600
        public override string DialogId => "event_npc_quest";

        // PORTED_RVA: 0x50df640
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50df658
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50df65c
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<EventNpcQuestContainer>("event_npc_quest");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            SceneController.SetEnableFog(false);
            _buttonsHandler = new InventoryButtonsHandler(Manager, SceneController, InventoryUiController);
            _viewDescription = new EventNpcQuestViewDescription(Manager.References.ContentViews[GetParam<string>("content_view")].ParamsNode);
            _requirement = Manager.References.Requirements[_viewDescription.RequirementId].Requirement;
            bool check = _requirement.Check(Player);
            _container.Image.sprite = Manager.LoadManager.GetSprite(_viewDescription.Image);
            _container.Message.text = LocalizationManager.GetTermTranslation(_viewDescription.Message);
            string questTerm = check ? _viewDescription.GetDescription : _viewDescription.QuestDescription;
            _container.QuestLabel.text = LocalizationManager.GetTermTranslation(questTerm);
            for (int i = 0; i < _viewDescription.Rewards.Count; i++)
            {
                _container.Rewards[i].Init(Manager, _viewDescription.Rewards[i], _selection, check);
            }
            UpdateButtonState();
            _container.HintGo.SetSafeActive(!check);
            Attach();
        }

        // PORTED_RVA: 0x50e04dc
        private void UpdateButtonState()
        {
            _container.GetButton.interactable = _requirement.Check(Player) && _selection.Item != null;
        }

        // PORTED_RVA: 0x50e0748
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            SceneController.SetEnableFog(true);
            InnerDispose();
        }

        // PORTED_RVA: 0x50e09e8
        private void OnGetButtonClick()
        {
            if (_selection.Item == null)
            {
                return;
            }
            if (!Manager.References.Requirements[_selection.Item.RequirementId].Requirement.Check(Player))
            {
                _container.Notify.Show(LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full"));
                return;
            }
            Manager.References.Rewards[_selection.Item.RewardId].Reward.Award(Player);
            _selection.Item = null;
            CloseDialog();
        }

        // PORTED_RVA: 0x50e0d90
        private void OnSelected(Selection<EventNpcQuestRewardViewDescription> self, EventNpcQuestRewardViewDescription oldItem, EventNpcQuestRewardViewDescription newItem)
        {
            UpdateButtonState();
        }

        // PORTED_RVA: 0x50e0d94
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50e05d8
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.GetButton.onClick.AddListener(OnGetButtonClick);
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x50e0d9c
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_container != null)
            {
                _container.GetButton.onClick.RemoveListener(OnGetButtonClick);
            }
            _selection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x50e0894
        private void InnerDispose()
        {
            _selection.Item = null;
            Detach();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }
            _buttonsHandler = null;
            if (_container == null)
            {
                return;
            }
            for (int i = 0; i < _viewDescription.Rewards.Count; i++)
            {
                _container.Rewards[i].Dispose();
            }
            _container = null;
        }

        // PORTED_RVA: 0x50e0f48
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50e0f4c
        public EventNpcQuestDialog()
        {
        }
    }
}
