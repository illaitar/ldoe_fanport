// PORTED_CLASS: Assets.Core.Game.Dialogs.EventQuestsBoard.EventQuestsSelectionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.EventQuestsBoard.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.EventQuestsBoard
{
    public class EventQuestsSelectionController : ControllerBase
    {
        [Space]
        public GameObject Root;
        [Space]
        public Button AssaultButton;
        public Button StealthButton;

        private GameManager _manager;
        private Selection<QuestBoardState> _selection;
        private EventQuestsBoardViewDescription _view;

        // PORTED_RVA: 0x519b3b0
        public void Init(GameManager manager, Selection<QuestBoardState> selection, EventQuestsBoardViewDescription view)
        {
            _view = view;
            _manager = manager;
            _selection = selection;
            Attach();
        }

        // PORTED_RVA: 0x519b808
        private void OnSelected(Selection<QuestBoardState> self, QuestBoardState oldItem, QuestBoardState newItem)
        {
            Root.SetSafeActive(newItem == QuestBoardState.Selection);
        }

        // PORTED_RVA: 0x519b81c
        private void OnAssaultButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _manager.References.Rewards[_view.AssaultSelectionRewardId].Reward.Award(_manager.Player);
            _selection.Item = QuestBoardState.Board;
        }

        // PORTED_RVA: 0x519b9f0
        private void OnStealthButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _manager.References.Rewards[_view.StealthSelectionRewardId].Reward.Award(_manager.Player);
            _selection.Item = QuestBoardState.Board;
        }

        // PORTED_RVA: 0x519b6b0
        private void Attach()
        {
            AssaultButton.onClick.AddListener(OnAssaultButtonClick);
            StealthButton.onClick.AddListener(OnStealthButtonClick);
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x519bbc4
        private void Detach()
        {
            AssaultButton.onClick.RemoveListener(OnAssaultButtonClick);
            StealthButton.onClick.RemoveListener(OnStealthButtonClick);
            _selection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x519bd1c
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x519bd20
        public EventQuestsSelectionController()
        {
        }
    }
}
