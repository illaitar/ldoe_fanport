// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts
{
    public sealed class EvaQuestItem
    {
        private readonly global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.Models.EvaQuestViewDescription _view;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.IEvaQuestInfo> _selection;
        private readonly global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItemContainer _container;
        private readonly global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.Descriptions.EvaQuestDialogViewDescription _dialogDescription;

        // PORTED_RVA: 0x4f96544
        public global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestInfo QuestInfo { get; }

        // PORTED_RVA: 0x4f957f4
        public EvaQuestItem(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.Descriptions.EvaQuestDialogViewDescription dialogDescription, global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItemContainer itemContainer, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.IEvaQuestInfo> selection, string quest)
        {
            _manager = manager;
            _selection = selection;
            _container = itemContainer;
            _dialogDescription = dialogDescription;
            _view = _dialogDescription.EvaQuestViews[quest];
            QuestInfo = new global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestInfo(_manager.Player.QuestsCollection, quest);
        }

        // PORTED_RVA: 0x4f95970
        public void Init()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.Root, true);
            _container.DifficultyStateGroup.State = GetDifficulty();
            _container.QuestIcon.sprite = _manager.LoadManager.GetSprite(_view.QuestIconId);
            DrawReward();
            UpdateQuest(QuestInfo);
            _container.SelectButton.onClick.AddListener(OnSelectButtonClick);
        }

        // PORTED_RVA: 0x4f95268
        public void UpdateQuest(global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.IEvaQuestInfo curSelectedQuest)
        {
            _container.SelectButton.interactable = curSelectedQuest?.GetQuestState() != global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.Completed;
            _container.QuestState.State = QuestInfo.GetViewState(QuestInfo == curSelectedQuest);
        }

        // PORTED_RVA: 0x4f967ac
        private void DrawReward()
        {
            int[] counts = new int[]
            {
                _container.BpRewards.Count,
                _view.BattlePassPoints.Count,
                _container.RewardIcons.Count,
                _view.RewardIconIds.Count
            };
            int minCount = counts[0];
            for (int i = 1; i < counts.Length; i++)
            {
                if (counts[i] < minCount)
                {
                    minCount = counts[i];
                }
            }
            for (int i = 0; i < minCount; i++)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.BpRewards[i].gameObject, true);
                _container.BpRewards[i].text = _view.BattlePassPoints[i].ToString();
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.RewardIcons[i].gameObject, true);
                _container.RewardIcons[i].sprite = _manager.LoadManager.GetSprite(_view.RewardIconIds[i]);
            }
            for (int i = minCount; i < _container.BpRewards.Count; i++)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.BpRewards[i].gameObject, false);
            }
            for (int i = minCount; i < _container.RewardIcons.Count; i++)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.RewardIcons[i].gameObject, false);
            }
        }

        // PORTED_RVA: 0x4f96b24
        private void OnSelectButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_turn_tab_click");
            if (!CheckSelect())
            {
                return;
            }
            _selection.Item = QuestInfo;
            _container.QuestState.State = 1;
        }

        // PORTED_RVA: 0x4f96be0
        private bool CheckSelect()
        {
            return QuestInfo.GetQuestState() != global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.Completed;
        }

        // PORTED_RVA: 0x4f9654c
        private int GetDifficulty()
        {
            if (_dialogDescription.EvaQuest["hard"].Contains(QuestInfo.Id))
            {
                return 2;
            }
            return _dialogDescription.EvaQuest["medium"].Contains(QuestInfo.Id) ? 1 : 0;
        }

        // PORTED_RVA: 0x4f95aa4
        public void Dispose()
        {
            _container.SelectButton.onClick.RemoveListener(OnSelectButtonClick);
        }
    }
}
