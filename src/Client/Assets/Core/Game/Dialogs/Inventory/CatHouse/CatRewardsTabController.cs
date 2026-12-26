// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.CatRewardsTabController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class CatRewardsTabController : BaseCoreController
    {
        private readonly int _rank;
        private readonly Selection<int> _selection;
        private readonly CatRewardsTabContainer _container;

        // PORTED_RVA: 0x5164c50
        public CatRewardsTabController(int rank, Selection<int> selection, CatRewardsTabContainer container)
        {
            _rank = rank;
            _selection = selection;
            _container = container;
        }

        // PORTED_RVA: 0x51651a0
        protected override void OnActivate()
        {
            UpdateState();
            _container.Button.onClick.AddListener(OnTabClicked);
            _selection.Selected += OnSelectionChanged;
        }

        // PORTED_RVA: 0x5165324
        private void OnTabClicked()
        {
            if (_selection.Item != _rank)
            {
                _selection.Item = _rank;
            }
        }

        // PORTED_RVA: 0x516539c
        private void OnSelectionChanged(Selection<int> self, int oldItem, int newItem)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x51652b8
        private void UpdateState()
        {
            _container.ActiveState.State = _selection.Item != _rank ? 1 : 0;
        }

        // PORTED_RVA: 0x51653a0
        protected override void OnDeactivate()
        {
            _container.Button.onClick.RemoveListener(OnTabClicked);
            _selection.Selected -= OnSelectionChanged;
        }
    }
}
