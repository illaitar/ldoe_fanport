// PORTED_CLASS: Assets.Core.Game.Dialogs.EventQuestsBoard.EventQuestsBoardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.EventQuestsBoard.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.EventQuestsBoard
{
    public class EventQuestsBoardController : ControllerBase
    {
        [Space]
        public GameObject Root;
        [Space]
        public CustomText StatusLabel;
        [Space]
        public Button BackButton;
        [Space]
        public QuestInfoController QuestInfo;
        [Space]
        public QuestController[] Quests;

        private GameManager _manager;
        private Selection<QuestBoardState> _selection;
        private EventQuestsBoardViewDescription _view;
        private readonly Selection<QuestController> _questSelection = new Selection<QuestController>();

        // PORTED_RVA: 0x5199574
        public void Init(GameManager manager, Selection<QuestBoardState> selection, EventQuestsBoardViewDescription view)
        {
            _view = view;
            _manager = manager;
            _selection = selection;

            for (int i = 0; i < Quests.Length; i++)
            {
                Quests[i].Init(_manager, _questSelection);
            }

            QuestInfo.Init(_manager, _questSelection);
            Attach();
        }

        // PORTED_RVA: 0x5199834
        private void OnSelected(Selection<QuestBoardState> self, QuestBoardState oldItem, QuestBoardState newItem)
        {
            Root.SetSafeActive(newItem == QuestBoardState.Board);
            if (newItem != QuestBoardState.Board)
            {
                return;
            }

            UpdateView();
            _questSelection.Item = Quests.FirstOrDefault();
        }

        // PORTED_RVA: 0x51998e0
        private void UpdateView()
        {
            IRequirement requirement = _manager.References.Requirements[_view.AssaultSelectionRequirementId].Requirement;
            List<string> list = requirement.Check(_manager.Player) ? _view.AssaultQuests : _view.StealthQuests;
            int i = 0;
            foreach (string questId in list)
            {
                Quests[i++].UpdateView(_view.Quests[questId]);
            }

            foreach (string questId in _view.DefaultQuests)
            {
                Quests[i++].UpdateView(_view.Quests[questId]);
            }

            UpdateStatus();
        }

        // PORTED_RVA: 0x519a40c
        private void OnBackButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            BackButton.interactable = false;
            YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            dialog.Setup("event_quests_board_back_to_selection_dialog");
            dialog.AddOnConfirm(OnBackDialogClose);
            dialog.Show();
        }

        // PORTED_RVA: 0x519a560
        private void OnBackDialogClose(bool result)
        {
            BackButton.interactable = true;
            if (!result)
            {
                return;
            }

            _manager.References.Rewards[_view.CancelRewardId].Reward.Award(_manager.Player);
            _selection.Item = QuestBoardState.Selection;
        }

        // PORTED_RVA: 0x519a72c
        private void OnQuestInfoChanged()
        {
            UpdateStatus();
        }

        // PORTED_RVA: 0x5199f94
        private void UpdateStatus()
        {
            string term = "season_07_robbery_preparation_status_poor";
            ColorUtility.TryParseHtmlString("#ff5e5e", out Color color);
            bool allMainDone = true;
            for (int i = 0; i < 3; i++)
            {
                allMainDone &= _manager.References.Requirements[Quests[i].View.RequirementId].Requirement.Check(_manager.Player);
            }

            if (allMainDone)
            {
                ColorUtility.TryParseHtmlString("#ffcc5e", out color);
                term = "season_07_robbery_preparation_status_good";
                bool allDone = true;
                for (int i = 0; i < Quests.Length; i++)
                {
                    allDone &= _manager.References.Requirements[Quests[i].View.RequirementId].Requirement.Check(_manager.Player);
                }

                if (allDone)
                {
                    ColorUtility.TryParseHtmlString("#47f235", out color);
                    term = "season_07_robbery_preparation_status_excellent";
                }
            }

            StatusLabel.color = color;
            StatusLabel.text = LocalizationManager.GetTermTranslation(term, true);
        }

        // PORTED_RVA: 0x51996d4
        private void Attach()
        {
            _selection.Selected += OnSelected;
            QuestInfo.Changed += OnQuestInfoChanged;
            BackButton.onClick.AddListener(OnBackButtonClick);
        }

        // PORTED_RVA: 0x519a7cc
        private void Detach()
        {
            _selection.Selected -= OnSelected;
            QuestInfo.Changed -= OnQuestInfoChanged;
            BackButton.onClick.RemoveListener(OnBackButtonClick);
        }

        // PORTED_RVA: 0x519a9c8
        public override void Dispose()
        {
            Detach();
            for (int i = 0; i < Quests.Length; i++)
            {
                Quests[i].Dispose();
            }

            QuestInfo.Dispose();
        }

        // PORTED_RVA: 0x519aa4c
        public EventQuestsBoardController()
        {
        }
    }
}
