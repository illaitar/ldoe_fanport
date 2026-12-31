// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderUiController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public class BuilderUiController : ControllerBase
    {
        public BuilderUiContainer Container;
        private GameManager _manager;
        private Player _player;
        private BattleController _battleController;
        private EventsInfo _cancelEventsInfo;
        private EventsInfo _submitEventsInfo;
        private EventsInfo _tabulateEventsInfo;
        private readonly Selection<BuilderUiTabControllerBase> _selectedTab = new Selection<BuilderUiTabControllerBase>();
        private readonly Selection<string> _notify = new Selection<string>();
        private readonly Dictionary<string, BuilderUiTabControllerBase> _tabs = new Dictionary<string, BuilderUiTabControllerBase>();
        private readonly List<BuilderUiTabControllerBase> _tabControllers = new List<BuilderUiTabControllerBase>();
        private bool _isEnabled;
        private bool _isClosing;

        // PORTED_RVA: 0x4ca6f00
        public Selection<BuilderUiTabControllerBase> SelectedTab => _selectedTab;

        // PORTED_RVA: 0x4ca6f08
        public void Init(GameManager manager, BattleController battleController)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _player = _manager.Player;
            _battleController = battleController;
            _cancelEventsInfo = _manager.InputController.InputModel.GeneralUI.Cancel;
            _submitEventsInfo = _manager.InputController.InputModel.GeneralUI.Submit;
            _tabulateEventsInfo = _manager.InputController.InputModel.GeneralUI.Tabulate;
            Container.RoofButtonController.Init(_battleController.BuilderController, _selectedTab);
            Container.InfoPanelController.Init(_manager, _selectedTab);
            Container.ShopButtonController.Init(_manager, _battleController, _selectedTab);
            Attach();
        }

        // PORTED_RVA: 0x4ca717c
        private void Attach()
        {
            _notify.Selected += OnNotify;
            _selectedTab.Selected += OnTabSelected;
            _manager.ModelView.BuilderModeModelView.OnCloseBuilderMode += OnBuilderModeClose;
            _cancelEventsInfo.ButtonDownEventSource.Callback += OnCancelPressed;
            _submitEventsInfo.ButtonDownEventSource.Callback += OnCancelPressed;
            _tabulateEventsInfo.ButtonDownEventSource.Callback += OnTabulateButtonClicked;
            Container.BuilderItemsPresenter.ScrollDragBegin += OnBuilderItemsScrollDragBegin;
            Container.CloseButton.onClick.AddListener(OnCloseClick);
        }

        // PORTED_RVA: 0x4ca74ac
        private void Detach()
        {
            _notify.Selected -= OnNotify;
            _selectedTab.Selected -= OnTabSelected;
            _manager.ModelView.BuilderModeModelView.OnCloseBuilderMode -= OnBuilderModeClose;
            _cancelEventsInfo.ButtonDownEventSource.Callback -= OnCancelPressed;
            _submitEventsInfo.ButtonDownEventSource.Callback -= OnCancelPressed;
            _tabulateEventsInfo.ButtonDownEventSource.Callback -= OnTabulateButtonClicked;
            Container.BuilderItemsPresenter.ScrollDragBegin -= OnBuilderItemsScrollDragBegin;
            Container.CloseButton.onClick.RemoveListener(OnCloseClick);
        }

        // PORTED_RVA: 0x4ca77dc
        public void AddCategory(IBuilderCategoryDescription categoryDescription)
        {
            SimpleBuilderCategoryDescription simpleCategory = (SimpleBuilderCategoryDescription)categoryDescription;
            BuilderUiTabControllerBase prefab = _manager.LoadManager.GetLoader(LoaderType.Builder).GetComponent<BuilderUiTabControllerBase>(simpleCategory.TabPrefabAddressables);
            BuilderUiTabControllerBase tab = Object.Instantiate(prefab, Container.TabsContainer, false);
            tab.Init(_manager, _battleController, _selectedTab, _notify, Container.InfoPanelController, categoryDescription);
            tab.SetActive(false);
            _tabs.Add(simpleCategory.Id, tab);
            _tabControllers.Add(tab);
            tab.BuilderItemsDataChanged += OnBuilderItemsDataChanged;
        }

        // PORTED_RVA: 0x4ca7a20
        private void OnBuilderItemsScrollDragBegin()
        {
            if (_selectedTab.Item.SelectedBuilderItem.Item != null)
            {
                _selectedTab.Item.SelectedBuilderItem.Item = null;
            }
        }

        // PORTED_RVA: 0x4ca7b08
        private void OnBuilderItemsDataChanged()
        {
            Container.BuilderItemsPresenter.Setup(_manager, _selectedTab.Item.BuilderItemsData, _selectedTab.Item.Description);
        }

        // PORTED_RVA: 0x4ca7b9c
        public void SelectTab(string tabId)
        {
            if (_tabs.TryGetValue(tabId, out BuilderUiTabControllerBase tab))
            {
                _selectedTab.Item = tab;
            }
        }

        // PORTED_RVA: 0x4ca7c34
        public void SelectBuilderItem(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
            {
                return;
            }

            _selectedTab.Item.TrySelectSubsectionContainedItem(itemId);
            Container.BuilderItemsPresenter.SelectBuilderItemWithId(itemId);
        }

        // PORTED_RVA: 0x4ca7cc8
        private void OnBuilderModeClose()
        {
            _battleController?.BuilderController?.LogBuilderState($"OnBuilderModeClose(closing={_isClosing})");
            Reset();
            if (!_isClosing
                && (_battleController.BattleUiModelView.UiSelection.Item != UiState.Main
                    || _battleController.BuilderController.BuilderMode))
            {
                OnCloseClick();
            }
        }

        // PORTED_RVA: 0x4ca7e68
        private void OnTabulateButtonClicked(PointerEventData eventData)
        {
            if (_battleController.BattleUiModelView.UiSelection.Item == UiState.Main)
            {
                return;
            }

            int index = _tabControllers.IndexOf(_selectedTab.Item);
            int nextIndex = index == _tabControllers.Count - 1 ? 0 : index + 1;
            _selectedTab.Item = _tabControllers[nextIndex];
        }

        // PORTED_RVA: 0x4ca7fb0
        private void OnCancelPressed(PointerEventData eventData)
        {
            if (!_battleController.BuilderController.BuilderMode || _manager.InputController.InputModel.IsSubmitCommited)
            {
                return;
            }

            _battleController?.BuilderController?.LogBuilderState("OnCancelPressed");
            _manager.InputController.InputModel.CommitSubmit();
            OnCloseClick();
        }

        // PORTED_RVA: 0x4ca8010
        private void OnNotify(Selection<string> self, string oldItem, string newItem)
        {
            if (_battleController.BuilderController.HasDraft || Container.NotifyAnimation.IsPlaying)
            {
                return;
            }

            Container.NotifyAnimation.Play();
            Container.Notify.text = newItem;
        }

        // PORTED_RVA: 0x4ca809c
        private void OnTabSelected(Selection<BuilderUiTabControllerBase> self, BuilderUiTabControllerBase oldItem, BuilderUiTabControllerBase newItem)
        {
            if (oldItem != null)
            {
                oldItem.SetActive(false);
            }
            if (newItem != null)
            {
                newItem.SetActive(true);
            }

            Container.BuilderItemsPresenter.Setup(_manager, newItem.BuilderItemsData, newItem.Description);
            UpdatePlayerTrigger(TriggerNameByCategory(oldItem), TriggerNameByCategory(newItem));
        }

        // PORTED_RVA: 0x4ca7ce0
        public void Reset()
        {
            if (_selectedTab.Item != null)
            {
                _selectedTab.Item.Reset();
            }
        }

        // PORTED_RVA: 0x4ca8270
        private void UpdatePlayerTrigger(string oldTrigger, string newTrigger)
        {
            _player.RemoveStateTrigger(oldTrigger);
            _player.AddStateTrigger(newTrigger);
        }

        // PORTED_RVA: 0x4ca81d8
        private static string TriggerNameByCategory(BuilderUiTabControllerBase categoryTab)
        {
            return categoryTab == null ? string.Empty : categoryTab.Container.Id;
        }

        // PORTED_RVA: 0x4ca7d80
        private void OnCloseClick()
        {
            _battleController?.BuilderController?.LogBuilderState($"OnCloseClick(closing={_isClosing})");
            if (_isClosing)
            {
                return;
            }

            _isClosing = true;
            try
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
                _battleController.BattleUiModelView.UiSelection.Item = UiState.Main;
                _battleController.BuilderController.ChangeBuilderMode(false);
            }
            finally
            {
                _isClosing = false;
            }
        }

        // PORTED_RVA: 0x4ca82b0
        public void Enable(bool state)
        {
            _battleController?.BuilderController?.LogBuilderState($"BuilderUi.Enable({state}, prev={_isEnabled}, tabs={_tabs.Count})");
            if (state)
            {
                _manager.Player.AddStateTrigger(PlayerStateTriggers.BuilderOpen);
            }
            else
            {
                _manager.Player.RemoveStateTrigger(PlayerStateTriggers.BuilderOpen);
            }

            Container.RootGo.SetSafeActive(state);
            if (_tabs.Count == 0 || _isEnabled == state)
            {
                return;
            }

            _isEnabled = state;

            if (!state)
            {
                _manager.InputController.InputModel.StateMachine.SetPreviousState();
                _battleController.BuilderController.ShowRoof(false);
                Container.ShopButtonController.Hide();
                if (_selectedTab.Item != null)
                {
                    _selectedTab.Item.SetActive(false);
                }
            }
            else
            {
                _manager.InputController.InputModel.StateMachine.SetState(InputState.Building);
                Container.ShopButtonController.Show();
                Container.NotifyAnimation.Stop();
                Container.NotifyAnimation.CanvasGroup.alpha = 0f;
                _selectedTab.Item = _tabControllers[0];
                Container.RoofButtonController.UpdateState();
                foreach (KeyValuePair<string, BuilderUiTabControllerBase> pair in _tabs)
                {
                    pair.Value.Reset();
                    pair.Value.UpdateTabVisibility();
                    pair.Value.UpdateTabAvailability();
                    pair.Value.SetLabel();
                    pair.Value.SetIcon();
                }
                _manager.AnalyticsManager.OpenBuildingWindow();
            }
        }

        // PORTED_RVA: 0x4ca8724
        public void SetEnableInventory(IInventoryCell cell)
        {
            BuilderUiTabControllerBase suitableTab = _tabs.Values.FirstOrDefault(tab => CheckTabIsSuitable(cell, tab));
            if (suitableTab == null)
            {
                return;
            }

            _selectedTab.Item = suitableTab;
            SelectBuilderItem(cell.Stack.Id);
        }

        // PORTED_RVA: 0x4ca89b4
        private static bool CheckTabIsSuitable(IInventoryCell cell, BuilderUiTabControllerBase tab)
        {
            if (tab is InventoryTabController)
            {
                return true;
            }

            return tab.CheckHasItem(cell.Stack.Id);
        }

        // PORTED_RVA: 0x4ca8b34
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _manager.Player.RemoveStateTrigger(PlayerStateTriggers.BuilderOpen);
            Detach();
            Container.NotifyAnimation.Stop();
            Container.RoofButtonController.Dispose();
            Container.InfoPanelController.Dispose();
            Container.ShopButtonController.Dispose();
            Container.BuilderItemsPresenter.Dispose();
            foreach (BuilderUiTabControllerBase tab in _tabs.Values)
            {
                tab.BuilderItemsDataChanged -= OnBuilderItemsDataChanged;
                tab.Dispose();
            }
            _tabs.Clear();
        }

        // PORTED_RVA: 0x4ca8e18
        public BuilderUiController()
        {
        }
    }
}
