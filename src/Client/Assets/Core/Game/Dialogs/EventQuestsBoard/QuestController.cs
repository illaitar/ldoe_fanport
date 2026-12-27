// PORTED_CLASS: Assets.Core.Game.Dialogs.EventQuestsBoard.QuestController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.EventQuestsBoard.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.EventQuestsBoard
{
    public class QuestController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [Space]
        public CustomText Name;
        [Space]
        public Image Icon;
        [Space]
        public GameObject CompleteGo;
        public GameObject UnselectedGo;

        private GameManager _manager;
        private Selection<QuestController> _selection;

        // PORTED_RVA: 0x519bd28
        // PORTED_RVA: 0x519bd30
        public EventQuestsBoardItemViewDescription View { get; private set; }

        // PORTED_RVA: 0x5199634
        public void Init(GameManager manager, Selection<QuestController> selection)
        {
            _manager = manager;
            _selection = selection;
            Attach();
        }

        // PORTED_RVA: 0x5199d38
        public void UpdateView(EventQuestsBoardItemViewDescription viewQuest)
        {
            View = viewQuest;
            Name.text = LocalizationManager.GetTermTranslation(View.Name, true);
            Icon.sprite = _manager.LoadManager.GetSprite(View.Icon);
            bool complete = _manager.References.Requirements[View.RequirementId].Requirement.Check(_manager.Player);
            CompleteGo.SetSafeActive(complete);
        }

        // PORTED_RVA: 0x519bddc
        public void OnPointerClick(PointerEventData eventData)
        {
            if (_selection.Item != this)
            {
                _manager.SoundManager.PlaySound("sounds_interface_paper_read");
                _selection.Item = this;
            }
        }

        // PORTED_RVA: 0x519bebc
        private void OnSelected(Selection<QuestController> self, QuestController oldItem, QuestController newItem)
        {
            UnselectedGo.SetSafeActive(newItem != this);
        }

        // PORTED_RVA: 0x519bd38
        private void Attach()
        {
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x519bf3c
        private void Detach()
        {
            _selection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x519bfe0
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x519bfe4
        public QuestController()
        {
        }
    }
}
