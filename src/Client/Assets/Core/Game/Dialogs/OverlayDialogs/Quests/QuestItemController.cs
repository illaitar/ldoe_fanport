// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Quests.QuestItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Quests
{
    public class QuestItemController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        public GameObject Root;
        public Image Icon;
        public GameObject NotCompletedGo;
        public GameObject CompletedGo;
        public Image Selector;
        private GameManager _manager;
        private Selection<QuestItemController> _selector;

        // PORTED_RVA: 0x4f75b18
        // PORTED_RVA: 0x4f75b20
        public RandomQuestViewDescription Description { get; private set; }

        // PORTED_RVA: 0x4f75b28
        public void Init(GameManager manager, Selection<QuestItemController> selector, RandomQuestViewDescription description)
        {
            if (InitedController)
            {
                return;
            }

            Description = description;
            _selector = selector;
            _manager = manager;
            Root.SetSafeActive(true);
            UpdateSelector(_selector.Item);
            UpdateComplete();
            Icon.sprite = _manager.LoadManager.GetSprite(description.Image);
            Icon.SetNativeSize();
            _selector.Selected += OnSelectionChanged;
            CallInited();
        }

        // PORTED_RVA: 0x4f75d38
        private void UpdateComplete()
        {
            bool isCompleted = _manager.References.Requirements[Description.RequirementId].Requirement.Check(_manager.Player);
            NotCompletedGo.SetSafeActive(!isCompleted);
            CompletedGo.SetSafeActive(isCompleted);
        }

        // PORTED_RVA: 0x4f75ed8
        private void OnSelectionChanged(Selection<QuestItemController> self, QuestItemController olditem, QuestItemController newitem)
        {
            Selector.enabled = this == newitem;
        }

        // PORTED_RVA: 0x4f75cb4
        private void UpdateSelector(QuestItemController item)
        {
            Selector.enabled = this == item;
        }

        // PORTED_RVA: 0x4f75ee0
        public void OnPointerClick(PointerEventData eventData)
        {
            _selector.Item = this;
        }

        // PORTED_RVA: 0x4f75f34
        public override void Dispose()
        {
            Root.SetSafeActive(false);
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
        }

        // PORTED_RVA: 0x4f75f6c
        public QuestItemController()
        {
        }
    }
}
