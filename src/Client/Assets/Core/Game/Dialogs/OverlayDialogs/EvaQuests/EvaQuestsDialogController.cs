// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestsDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests
{
    public class EvaQuestsDialogController : global::Assets.Core.Game.Dialogs.ModalDialogController
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _npcAvatarIcon;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _localizeDescription;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _timer;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _closeButton;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _cancelButton;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItemContainer[] _itemContainers;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItem> _questItems = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItem>();
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.IEvaQuestInfo> _selection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.IEvaQuestInfo>();
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.Descriptions.EvaQuestDialogViewDescription _dialogDescription;
        private global::Assets.Core.Models.Users.PlayerStorageModel _evaStorageModel;

        // PORTED_RVA: 0x4f92fd8
        protected override void OnShow()
        {
            base.OnShow();
            string modelId = GetParam<string>("model_id", "eva_quests_model");
            string contentId = GetParam<string>("content_id", "season_14_eva_quests_dialog");
            _evaStorageModel = _manager.Player.PlayerStorages.GetModel(modelId);
            _dialogDescription = new global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.Descriptions.EvaQuestDialogViewDescription(
                _manager,
                _manager.References.ContentViews[contentId].ParamsNode);
            _npcAvatarIcon.sprite = _manager.LoadManager.GetSprite(_dialogDescription.AvatarIcon);
            RegenerateDialog();
            if (_dialogDescription.ResetTsAmount.Generate(_manager.Player, _manager.Player.Context.Arguments) - _manager.TsNow.Now <= 0.0)
            {
                ResetTimer();
                UpdateTimer();
            }
            Attach();
        }

        // PORTED_RVA: 0x4f93cd0
        private void RegenerateDialog()
        {
            _selection.Item = null;
            UpdateTimer();
            GenerateNewQuestItems();
            UpdateItemStates();
            UpdateDescriptionText(_selection.Item);
            UpdateButtons();
        }

        // PORTED_RVA: 0x4f93e58
        private void UpdateTimer()
        {
            double resetTs = _dialogDescription.ResetTsAmount.Generate(_manager.Player);
            _timer.text = global::Utils.TextHelper.ParsTimeWithoutSeconds(global::System.Math.Max(0.0, resetTs + 1.0 - _manager.TsNow.Now));
        }

        // PORTED_RVA: 0x4f94d44
        protected override void OnConfirmButtonClick()
        {
            PlayClickSound();
            if (_selection.Item == null ||
                _selection.Item.GetQuestState() == global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.Completed ||
                _selection.Item.GetQuestState() == global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.InProcess)
            {
                return;
            }
            _manager.Player.QuestsCollection.StartNewQuest(_selection.Item.Id);
            UpdateItemStates();
            UpdateDescriptionText(_selection.Item);
            UpdateButtons();
        }

        // PORTED_RVA: 0x4f94b2c
        private void UpdateButtons()
        {
            ConfirmButton.interactable = _selection.Item != null &&
                                         _selection.Item.GetQuestState() != global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.Completed &&
                                         _selection.Item.GetQuestState() != global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.InProcess;
            bool isNotActive = _selection.Item == null || _selection.Item.GetQuestState() != global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.InProcess;
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(ConfirmButton.gameObject, isNotActive);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_cancelButton.gameObject, !isNotActive);
        }

        // PORTED_RVA: 0x4f94f84
        private void OnSecondsRateTick()
        {
            if (_dialogDescription.ResetTsAmount.Generate(_manager.Player, _manager.Player.Context.Arguments) - _manager.TsNow.Now <= 0.0)
            {
                RegenerateDialog();
                ResetTimer();
            }
            UpdateTimer();
        }

        // PORTED_RVA: 0x4f95130
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4f95140
        private void OnCloseButtonClick()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4f95150
        private void OnCancelButtonClick()
        {
            PlayClickSound();
            _manager.Player.QuestsCollection.CancelQuest(_selection.Item.Id);
            _selection.Item = null;
        }

        // PORTED_RVA: 0x4f94f54
        private void OnSelectionSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.IEvaQuestInfo> self, global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.IEvaQuestInfo oldItem, global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.IEvaQuestInfo newItem)
        {
            UpdateItemStates();
            UpdateDescriptionText(newItem);
            UpdateButtons();
        }

        // PORTED_RVA: 0x4f94820
        private void UpdateItemStates()
        {
            foreach (global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItem item in _questItems)
            {
                item.UpdateQuest(_selection.Item);
            }
        }

        // PORTED_RVA: 0x4f94974
        private void UpdateDescriptionText(global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.IEvaQuestInfo quest)
        {
            string term = quest == null ? _dialogDescription.LocalizeDescription : _dialogDescription.EvaQuestViews[quest.Id].LocalizeDescription;
            _localizeDescription.text = global::I2.Loc.LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true);
        }

        // PORTED_RVA: 0x4f93d64
        private void ResetTimer()
        {
            _dialogDescription.ResetTimerReward.Award(_manager.Player, _manager.Player.Context.Arguments);
        }

        // PORTED_RVA: 0x4f94204
        private void GenerateNewQuestItems()
        {
            global::System.Collections.Generic.IList<string> quests = _dialogDescription.GenerateQuests(_manager, _evaStorageModel);
            DisposeQuestItems();
            int i = 0;
            while (i < _itemContainers.Length && i < quests.Count)
            {
                global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItem item = new global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItem(
                    _manager, _dialogDescription, _itemContainers[i], _selection, quests[i]);
                item.Init();
                _questItems.Add(item);
                i++;
            }
            for (; i < _itemContainers.Length; i++)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_itemContainers[i].Root, false);
            }
            foreach (global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItem questItem in _questItems.Where(q => q.QuestInfo.GetQuestState() == global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.InProcess))
            {
                _selection.Item = questItem.QuestInfo;
            }
        }

        // PORTED_RVA: 0x4f95688
        private void DisposeQuestItems()
        {
            foreach (global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItem item in _questItems)
            {
                item.Dispose();
            }
            _questItems.Clear();
        }

        // PORTED_RVA: 0x4f94040
        private void Attach()
        {
            _closeButton.onClick.AddListener(OnCloseButtonClick);
            _cancelButton.onClick.AddListener(OnCancelButtonClick);
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _selection.Selected += OnSelectionSelected;
        }

        // PORTED_RVA: 0x4f95b3c
        private void Detach()
        {
            _closeButton.onClick.RemoveListener(OnCloseButtonClick);
            _cancelButton.onClick.RemoveListener(OnCancelButtonClick);
            _selection.Selected -= OnSelectionSelected;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
        }

        // PORTED_RVA: 0x4f95d00
        protected override void OnHidden()
        {
            base.OnHidden();
            Detach();
            DisposeQuestItems();
        }

        // PORTED_RVA: 0x4f95d24
        protected override global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, object>> GetResult()
        {
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Default<global::System.ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x4f95db8
        public EvaQuestsDialogController()
        {
        }
    }
}
