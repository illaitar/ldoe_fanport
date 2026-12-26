// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadTabSelectionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadTabSelectionController : IController
    {
        private readonly GameManager _manager;
        private readonly ITrophyRoadModel _model;
        private readonly Selection<ITrophyRoadSection> _tabSelection;
        private bool _newBaseWindowOpenSent;

        // PORTED_RVA: 0x4da64c4
        public TrophyRoadTabSelectionController(GameManager manager, TrophyRoadDialogModel dialogModel)
        {
            _manager = manager;
            _model = manager.Player.TrophyRoad;
            _tabSelection = dialogModel.SectionSelection;
        }

        // PORTED_RVA: 0x4da6534
        public void Activate()
        {
            _newBaseWindowOpenSent = false;
            _tabSelection.Selected += OnTabSelected;
        }

        // PORTED_RVA: 0x4da65dc
        public void Deactivate()
        {
            _tabSelection.Selected -= OnTabSelected;
        }

        // PORTED_RVA: 0x4da6680
        private void OnTabSelected(Selection<ITrophyRoadSection> self, ITrophyRoadSection oldSection, ITrophyRoadSection newSection)
        {
            if (newSection == null)
            {
                return;
            }

            _model.MarkSectionSeen(newSection);
            if (_newBaseWindowOpenSent || newSection.Description.Id != "chapters_second")
            {
                return;
            }

            _newBaseWindowOpenSent = true;
            _manager.AnalyticsManager.CustomTrack(true, true, "new_base_tr", "window_open", newSection.Description.Id);
        }
    }
}
