// PORTED_CLASS: Assets.Core.Game.Dialogs.EventQuestsBoard.EventQuestsBoardDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.EventQuestsBoard.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Content;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.EventQuestsBoard
{
    public class EventQuestsBoardDialog : DialogController
    {
        public EventQuestsBoardDialogContainer Container;
        private EventQuestsBoardViewDescription _view;
        private readonly Selection<QuestBoardState> _selection = new Selection<QuestBoardState>();

        // PORTED_RVA: 0x519aad4
        public override string DialogId => "event_quests_board";

        // PORTED_RVA: 0x519ab14
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x519ab2c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x519ab30
        protected override void OnShow()
        {
            string contentViewId = GetParam<string>("content_view");
            ContentView contentView = Manager.References.ContentViews[contentViewId];
            _view = new EventQuestsBoardViewDescription(contentView.ParamsNode);
            Container.QuestsSelection.Init(Manager, _selection, _view);
            Container.QuestsBoard.Init(Manager, _selection, _view);
            Attach();
            bool selected = Manager.References.Requirements[_view.SelectionRequirementId].Requirement.Check(Manager.Player);
            _selection.Item = selected ? QuestBoardState.Board : QuestBoardState.Selection;
            Container.Root.SetActive(true);
        }

        // PORTED_RVA: 0x519b498
        protected override void OnHide()
        {
            InnerDispose();
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x519b514
        private void OnCancelClick()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x519b580
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x519b400
        private void Attach()
        {
            Container.CloseButton.onClick.AddListener(OnCancelClick);
        }

        // PORTED_RVA: 0x519b584
        private void Detach()
        {
            Container.CloseButton.onClick.RemoveListener(OnCancelClick);
        }

        // PORTED_RVA: 0x519b4c8
        private void InnerDispose()
        {
            Detach();
            Container.QuestsSelection.Dispose();
            Container.QuestsBoard.Dispose();
        }

        // PORTED_RVA: 0x519b61c
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x519b620
        public EventQuestsBoardDialog()
        {
        }
    }
}
