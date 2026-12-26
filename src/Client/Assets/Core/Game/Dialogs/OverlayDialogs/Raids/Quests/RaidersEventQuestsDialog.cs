// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Raids.Quests.RaidersEventQuestsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Resources;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Raids.Quests
{
    public class RaidersEventQuestsDialog : YesNowNotifyDialog
    {
        [Space]
        public RectTransform LayoutTransform;
        public ContentSizeFitter ContentSize;
        [Space]
        public Button SkipQuestButton;
        public Button RejectButton;
        public Button CompleteQuestButton;
        [Space]
        public GameObject ConfirmButtonGo;
        public GameObject RejectButtonGo;
        public GameObject SkipQuestButtonGo;
        public GameObject SkipQuestAmountGo;
        public GameObject CompleteQuestButtonGo;
        [Space]
        public CustomText SkipQuestAmountLabel;
        [Space]
        public CustomText MessageLabel;
        public CustomText NotificationLabel;
        [Space]
        public GameObject QuestsPanelGo;
        [Space]
        public CustomText ReputationAmountLabel;
        public Image ReputationBar;
        [Space]
        public GameObject ResourceAmountGo;
        public CustomText ResourceAmountLabel;
        public List<RaidersEventQuestController> Quests;
        private RaidersEventQuestWindowViewDescription _viewDescription;
        private Arguments _arguments;
        private IActionDescription _action;
        private IActionDescription _rejectAction;
        private LimitedResource _reputationRresource;
        private RaidersEventQuestController _currentSelection;
        private RaidersEventQuestController _lastSkipSelection;
        private Framework.Legacy.Ecs.Resource.IResource _skipResource;
        private const string AmountMask = "{0}/{1}";
        private readonly Selection<RaidersEventQuestController> _selection = new Selection<RaidersEventQuestController>();
        private IServerCommandModel _commandModel;

        // PORTED_RVA: 0x4f71e30
        protected override void OnInit()
        {
            base.OnInit();
            _viewDescription = new RaidersEventQuestWindowViewDescription(_manager.References.ContentViews["raiders_event_quest_window"].ParamsNode);
            _action = _manager.References.Actions[_viewDescription.ActionId];
            _rejectAction = _manager.References.Actions[_viewDescription.RejectActionId];
            _reputationRresource = _manager.Player.Resources.Get<LimitedResource>(_viewDescription.ReputationResourceId);
            BattleController battleController = (BattleController)_manager.GameSceneManager.CurrentScene.SceneController;
            _arguments = new Arguments();
            _arguments.AddEntity("character", battleController.Character);
            _arguments.AddEntity("location", battleController.Location);
            SkipQuestButton.onClick.AddListener(OnSkipQuestClick);
            RejectButton.onClick.AddListener(OnRejectClick);
            CompleteQuestButton.onClick.AddListener(OnCompleteQuestsClick);
            _selection.Selected += OnSelected;
            _commandModel = _manager.Player.ServerCommandModel;
            _skipResource = _manager.Player.Context.SyncModels.UserModel.Resources["coins"];
        }

        // PORTED_RVA: 0x4f724a0
        private void OnRejectClick()
        {
            YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            dialog.Setup(_viewDescription.RejectDialogCaption, _viewDescription.RejectDialogDescription, _viewDescription.RejectDialogConfirm);
            dialog.AddOnConfirm(OnRejectDialogResult);
            dialog.Show();
        }

        // PORTED_RVA: 0x4f725b0
        private void OnRejectDialogResult(bool result)
        {
            if (!result)
            {
                return;
            }

            if (!_rejectAction.Check(_manager.Player, _arguments))
            {
                return;
            }

            _rejectAction.Make(_manager.Player, _arguments);
            Hide();
        }

        // PORTED_RVA: 0x4f72730
        // PORTED_RVA: 0x4f74834
        private void OnSkipQuestClick()
        {
            if (_currentSelection == null)
            {
                return;
            }

            ISyncPriceAction skipAction = _manager.References.SyncActions[_currentSelection.QuestViewDescription.SkipPriceActionId];
            ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
            dialog.SetText(_viewDescription.ConfirmPaymentDialogContentViewId, skipAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments).ToString());
            dialog.SetResource(skipAction.SyncPrice.ResourceId);
            dialog.AddOnConfirm(result => OnConfirmSkipQuest(result, skipAction));
            dialog.Show();
        }

        // PORTED_RVA: 0x4f72b58
        private void OnConfirmSkipQuest(bool result, ISyncPriceAction skipAction)
        {
            if (!result)
            {
                return;
            }

            if (!skipAction.Check(_manager.Player))
            {
                if (_manager.SoundManager != null)
                {
                    _manager.SoundManager.PlaySound("sounds_interface_main_click");
                }

                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", new Dictionary<string, object> { { "category", "money" } });
                Hide();
                return;
            }

            _selection.Item = _currentSelection;
            _lastSkipSelection = _currentSelection;
            skipAction.Make("riders", _manager.Player);
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_other_raiders_quest_complete");
            }
        }

        // PORTED_RVA: 0x4f72ee4
        private void OnCompleteQuestsClick()
        {
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
            }

            if (!_action.Check(_manager.Player, _arguments))
            {
                return;
            }

            _action.Make(_manager.Player, _arguments);
            QuestsPanelGo.SetSafeActive(false);
            CompleteQuestButtonGo.SetSafeActive(false);
            ConfirmButtonGo.SetSafeActive(true);
            MessageLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.CompleteWessage, true, 0, true, false, null, null, true);
            NotificationLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.CompleteNotification, true, 0, true, false, null, null, true);
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_other_raiders_quest_complete");
            }

            UpdateLayout();
            _manager.AnalyticsManager.CustomTrack(true, true, "pvp", "quests_complete", string.Empty, 1);
        }

        // PORTED_RVA: 0x4f732c8
        protected override void OnShow()
        {
            base.OnShow();
            Attach();
            int index = 0;
            foreach (KeyValuePair<string, RaidersEventQuestViewDescription> kvp in _viewDescription.Quests)
            {
                if (_manager.Player.Resources[kvp.Key].GetAmount() > 0d)
                {
                    Quests[index].Init(_manager, kvp.Value, _selection, _arguments);
                    index++;
                }
            }

            UpdateDialogState();
            NotificationLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.WelcomeNotification, true, 0, true, false, null, null, true);
            ReputationAmountLabel.text = string.Format(AmountMask, _reputationRresource.GetAmount(), _reputationRresource.Maximum);
            ReputationBar.fillAmount = (float)(_reputationRresource.GetAmount() / _reputationRresource.Maximum);
            ResourceAmountLabel.text = _skipResource.Amount.ToString();
            _selection.Item = null;
        }

        // PORTED_RVA: 0x4f73ba8
        private void OnSkipResourceAmountChanged(Framework.Legacy.Ecs.Resource.IResource resource1, long oldValue, long newValue)
        {
            ResourceAmountLabel.text = newValue.ToString();
        }

        // PORTED_RVA: 0x4f73a78
        private void UpdateDialogState()
        {
            bool canComplete = _action.Check(_manager.Player, _arguments);
            QuestsPanelGo.SetSafeActive(true);
            RejectButtonGo.SetSafeActive(!canComplete);
            SkipQuestButtonGo.SetSafeActive(!canComplete);
            CompleteQuestButtonGo.SetSafeActive(canComplete);
            ConfirmButtonGo.SetSafeActive(false);
            UpdateLayout();
        }

        // PORTED_RVA: 0x4f7323c
        private void UpdateLayout()
        {
            ContentSize.enabled = true;
            ContentSize.SetLayoutVertical();
            LayoutRebuilder.ForceRebuildLayoutImmediate(LayoutTransform);
        }

        // PORTED_RVA: 0x4f73be8
        protected override void OnHide()
        {
            base.OnHide();
            Detach();
            foreach (RaidersEventQuestController quest in Quests)
            {
                quest.Dispose();
            }
        }

        // PORTED_RVA: 0x4f73f98
        private void OnSelected(Selection<RaidersEventQuestController> self, RaidersEventQuestController oldItem, RaidersEventQuestController newItem)
        {
            _currentSelection = newItem;
            string messageTerm;
            if (newItem == null)
            {
                messageTerm = _viewDescription.WelcomeMessage;
                SkipQuestAmountGo.SetSafeActive(false);
                ResourceAmountGo.SetSafeActive(false);
                SkipQuestButton.interactable = false;
            }
            else
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
                messageTerm = newItem.CheckComplete() ? newItem.QuestViewDescription.Message1 : newItem.QuestViewDescription.Message2;
                UpdateSkipInfo(newItem);
            }

            MessageLabel.text = LocalizationManager.GetTermTranslation(messageTerm, true, 0, true, false, null, null, true);
            UpdateLayout();
        }

        // PORTED_RVA: 0x4f73818
        private void Attach()
        {
            _skipResource.AmountChanged += OnSkipResourceAmountChanged;
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x4f73d30
        private void Detach()
        {
            _skipResource.AmountChanged -= OnSkipResourceAmountChanged;
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
        }

        // PORTED_RVA: 0x4f74304
        private void OnActionClear()
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x4f74424
        private void OnActionAdded(IClientCommand command)
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x4f74308
        private void UpdateButton()
        {
            if (_lastSkipSelection != null)
            {
                _lastSkipSelection.UpdateState();
                UpdateSkipInfo(_lastSkipSelection);
            }
            else
            {
                SkipQuestButton.interactable = _commandModel.IsEmpty;
            }

            UpdateDialogState();
        }

        // PORTED_RVA: 0x4f74138
        private void UpdateSkipInfo(RaidersEventQuestController currenQuestController)
        {
            bool incomplete = !currenQuestController.CheckComplete();
            SkipQuestAmountGo.SetSafeActive(incomplete);
            ResourceAmountGo.SetSafeActive(incomplete);
            SkipQuestAmountLabel.text = currenQuestController.SkipAmount.Generate(_manager.Player, _arguments).ToString();
            SkipQuestButton.interactable = _commandModel.IsEmpty && incomplete;
        }

        // PORTED_RVA: 0x4f74428
        public override void Dispose()
        {
            Detach();
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }

            if (_skipResource != null)
            {
                _skipResource.AmountChanged -= OnSkipResourceAmountChanged;
            }

            SkipQuestButton.onClick.RemoveListener(OnSkipQuestClick);
            RejectButton.onClick.RemoveListener(OnRejectClick);
            CompleteQuestButton.onClick.RemoveListener(OnCompleteQuestsClick);
            foreach (RaidersEventQuestController quest in Quests)
            {
                quest.Dispose();
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4f747ac
        public RaidersEventQuestsDialog()
        {
        }
    }
}
