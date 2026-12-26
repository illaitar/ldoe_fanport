// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.CatCurtainPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Cats.Crossbreeding;
using Assets.Core.Game.Dialogs.Cats.Playpen;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class CatCurtainPanelController : BaseCoreController
    {
        private const string PREFAB_KEY_PLAYPEN_LIST = "prefab_CatHousePlaypenList";

        private readonly GameManager _manager;
        private readonly CatCurtainPanelContainer _container;
        private readonly CatsDisplaySettings _displaySettings;
        private readonly string _chooseCatTerm;
        private readonly Action<int> _onAddCatAction;
        private readonly CatsListController _catsListController;
        private readonly Selection<int> _selection;
        private int _currentSelectedId;

        // PORTED_RVA: 0x5167e74
        public CatCurtainPanelController(GameManager manager, CatCurtainPanelContainer container, CatsDisplaySettings displaySettings, string chooseCatTerm, Action<int> onAddCatAction)
        {
            _selection = new Selection<int>();
            _manager = manager;
            _container = container;
            _displaySettings = displaySettings;
            _chooseCatTerm = chooseCatTerm;
            _onAddCatAction = onAddCatAction;
            _catsListController = new CatsListController(_manager, _manager.Player.CatsModel, _selection, _container.ItemsRoot, PREFAB_KEY_PLAYPEN_LIST, _displaySettings);
        }

        // PORTED_RVA: 0x5168018
        protected override void OnActivate()
        {
            _catsListController.Activate();
            Attach();
            _container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x516805c
        private void Attach()
        {
            _selection.Selected += OnCatSelected;
            _container.CloseCurtainButton.onClick.AddListener(OnCloseButtonClick);
            _container.AddCatButton.onClick.AddListener(OnAddCatClick);
        }

        // PORTED_RVA: 0x51681c4
        private void OnCatSelected(Selection<int> self, int oldItem, int newItem)
        {
            bool found = _manager.Player.CatsModel.TryGetCatByIndex(newItem, out CatInventoryStackBase cat);
            _container.AddCatButton.interactable = found;
            bool isCurrent = _displaySettings.DontSelectCurrent && _currentSelectedId == newItem;
            bool inHouse = _displaySettings.DontSelectInHouse && cat is CatInventoryStack catStack && catStack.InHouse;
            _container.ButtonState.State = (inHouse || isCurrent) ? 1 : 0;
            _container.InfoState.State = isCurrent ? 1 : 0;
        }

        // PORTED_RVA: 0x5168318
        public void Show(CurtainPanelShowModel curtainPanelShowData)
        {
            if (curtainPanelShowData.Filter == null)
            {
                _catsListController.RefreshItems();
            }
            else
            {
                _catsListController.UpdateFilterAndRefreshItems(curtainPanelShowData.Filter);
            }

            _currentSelectedId = curtainPanelShowData.CurrentSelected;
            _catsListController.UpdateCurrentSelectedId(_currentSelectedId);
            _container.Root.SetActive(true);
            _container.AddCatButtonLabel.Term = _chooseCatTerm;
            _container.Label.text = LocalizationManager.GetTermTranslation(curtainPanelShowData.LabelTerm, true, 0, true, false, null, null, true);
            _container.ItemsAmount.text = _catsListController.GetActiveItemsCountItems().ToString();
            _container.StateImage.State = (int)curtainPanelShowData.IconState;
            _container.PositionState.State = curtainPanelShowData.PositionState;

            int firstIndex = _catsListController.GetFirstActiveCatIndexOrDefault();
            _selection.Item = firstIndex;
            _container.AddCatButton.interactable = firstIndex >= 0;
            _container.CatsListScroll.normalizedPosition = Vector2.up;
        }

        // PORTED_RVA: 0x516857c
        public void Hide()
        {
            _selection.Item = 0;
            _container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x51685ec
        public void SortCatsList(string sortId, bool ascending, string sortRuleLabelTerm)
        {
            _catsListController?.Sort(sortId, ascending, sortRuleLabelTerm);
        }

        // PORTED_RVA: 0x5168604
        private void OnCloseButtonClick()
        {
            Hide();
        }

        // PORTED_RVA: 0x5168608
        private void OnAddCatClick()
        {
            int selected = _selection.Item;
            if (selected < 0)
            {
                return;
            }

            _onAddCatAction?.Invoke(selected);
            Hide();
        }

        // PORTED_RVA: 0x516867c
        private void Detach()
        {
            _selection.Selected -= OnCatSelected;
            _container.CloseCurtainButton.onClick.RemoveListener(OnCloseButtonClick);
            _container.AddCatButton.onClick.RemoveListener(OnAddCatClick);
        }

        // PORTED_RVA: 0x51687e4
        protected override void OnDeactivate()
        {
            Detach();
            _catsListController.Deactivate();
            if (_container != null)
            {
                UnityEngine.Object.Destroy(_container);
            }
        }
    }
}
