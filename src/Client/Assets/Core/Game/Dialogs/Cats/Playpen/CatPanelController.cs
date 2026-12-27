// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatPanelController
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatPanelController : BaseCoreController
    {
        private enum HaveCateStates
        {
            NoCats = 0,
            ChooseCat = 1,
            ShowCat = 2
        }

        private readonly GameManager _manager;
        private readonly Selection<int> _selection;
        private readonly CatPanelContainer _container;
        private readonly CatsModel _catsModel;
        private readonly CatsListDialogDescription _dialogDescription;
        private CatInfoController _catInfoController;

        // PORTED_RVA: 0x5280d60
        public CatPanelController(
            GameManager manager,
            Selection<int> selection,
            CatPanelContainer container,
            CatsModel catsModel,
            CatsListDialogDescription dialogDescription)
        {
            _manager = manager;
            _selection = selection;
            _container = container;
            _catsModel = catsModel;
            _dialogDescription = dialogDescription;
        }

        // PORTED_RVA: 0x5280df0
        protected override void OnActivate()
        {
            _catInfoController = new CatInfoController(_manager, _selection, _container, _catsModel, _dialogDescription);
            _catInfoController.Activate();
            UpdateHaveCatState();
            _catInfoController.Refresh();
            Attach();
        }

        // PORTED_RVA: 0x5280eb0
        private void UpdateHaveCatState()
        {
            HaveCateStates state = _catsModel.TryGetCatByIndex(_selection.Item, out _)
                ? HaveCateStates.ShowCat
                : (_catsModel.HaveCats() ? HaveCateStates.ChooseCat : HaveCateStates.NoCats);
            _container.HaveCatsState.State = (int)state;
        }

        // PORTED_RVA: 0x5280f4c
        private void Attach()
        {
            _selection.Selected += OnSelectedCatChanged;
            _catsModel.CatAdded += OnCatAdded;
            _catsModel.CatRemoved += OnCatRemoved;
        }

        // PORTED_RVA: 0x52810a8
        protected override void OnDeactivate()
        {
            Detach();
            _catInfoController.Deactivate();
        }

        // PORTED_RVA: 0x52810cc
        private void Detach()
        {
            _selection.Selected -= OnSelectedCatChanged;
            _catsModel.CatAdded -= OnCatAdded;
            _catsModel.CatRemoved -= OnCatRemoved;
        }

        // PORTED_RVA: 0x5281228
        private void OnCatAdded((int, CatInventoryStackBase) catStackData)
        {
            UpdateHaveCatState();
        }

        // PORTED_RVA: 0x528122c
        private void OnCatRemoved(CatInventoryStackBase stack)
        {
            UpdateHaveCatState();
        }

        // PORTED_RVA: 0x5281230
        private void OnSelectedCatChanged(Selection<int> self, int oldItem, int newItem)
        {
            UpdateHaveCatState();
            _catInfoController.Refresh();
        }
    }
}
