// PORTED_CLASS: Assets.Core.Game.Dialogs.Inbox.InboxDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.Container;
using Assets.Core.Game.Shop.Controllers;
using Assets.Core.Game.Shop.Controllers.InboxItems;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inbox
{
    public class InboxDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InboxDialogContainer Container;
        private SortedInboxItemsViewCollection _inboxItemsCollection;
        private InboxCollectionSorter _collectionSorter;
        private bool _needToSetupScroll;
        private IDisposable _searchInputBlock;
        private int _allItemsFilterIndex;
        private readonly IList<InboxFilterTabController> _tabs = new List<InboxFilterTabController>();
        private readonly IDictionary<int, string> _dropdownCategories = new Dictionary<int, string>();
        private readonly IDictionary<string, TMP_Dropdown.OptionData> _dropdownOptionData = new Dictionary<string, TMP_Dropdown.OptionData>();

        // PORTED_RVA: 0x4ff6938
        public override string DialogId => "inbox_dialog";

        // PORTED_RVA: 0x4ff6978
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4ff697c
        private void InitInboxScroll()
        {
            Container.InfinityScroll.SetCollection(Manager, _collectionSorter.CurrentFilteredItems);
            Container.InfinityScroll.SetScroll(Container.ContentScrollRect);
            Container.InfinityScroll.Content = Container.ContentRoot;
            Container.InfinityScroll.Setup(Container.InfinityScroll.ItemGenerate);
            UpdateInboxScroll();
        }

        // PORTED_RVA: 0x4ff6a84
        private void UpdateInboxScroll()
        {
            if (!IsShow)
            {
                _needToSetupScroll = true;
            }
            else
            {
                SetupScroll();
            }
        }

        // PORTED_RVA: 0x4ff6a9c
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4ff6ab4
        protected override void OnShow()
        {
            Container.CloseButton.onClick.AddListener(CloseDialog);
            _inboxItemsCollection = new SortedInboxItemsViewCollection(Manager);
            _inboxItemsCollection.Changed += OnInboxChanged;
            _collectionSorter = new InboxCollectionSorter(Manager);
            _collectionSorter.Init(_inboxItemsCollection);
            _collectionSorter.FilterChanged += OnSortedCollectionChanged;
            InitInboxScroll();
            SetupFilteringDropdown();
            SetupFilteringTabs();
            SetupSearch();
            SetActiveCameraDrag(false);
            Container.Root.SetActive(true);
            Player.AddStateTrigger(PlayerStateTriggers.InboxOpen);
            SetDropdownDefaultValue();
            RefreshTabs();
            if (_needToSetupScroll)
            {
                SetupScroll();
            }

            Container.SetCanvasGroupActive(true);
            if (Manager.SoundManager != null && Manager.SoundManager.IsInited)
            {
                Manager.SoundManager.PlaySound("sounds_interface_dialog_window");
            }

            UpdateEmptyStates();
            Container.InfinityScroll.AttachCurrentScroll();
            Container.InfinityScroll.UpdateByScrollPosition();
            UpdateTabsNewState();
            Manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
            UpdateItemsStatus();
        }

        // PORTED_RVA: 0x4ff6ee0
        private void SetupFilteringDropdown()
        {
            if (Container.Dropdown == null)
            {
                return;
            }

            _allItemsFilterIndex = 0;
            foreach (KeyValuePair<string, InboxFilterCategoryDescription> pair in Manager.References.ShopInboxItemsDescription.FilteringCategories)
            {
                TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData();
                optionData.text = LocalizationManager.GetTermTranslation(pair.Value.NameTerm);
                _dropdownCategories[Container.Dropdown.options.Count] = pair.Key;
                if (pair.Key == "all")
                {
                    _allItemsFilterIndex = Container.Dropdown.options.Count;
                }

                Container.Dropdown.options.Add(optionData);
                _dropdownOptionData[pair.Value.NameTerm] = optionData;
            }

            SetDropdownDefaultValue();
            Container.Dropdown.onValueChanged.AddListener(OnFilterItemChanged);
        }

        // PORTED_RVA: 0x4ff75d0
        private void SetupFilteringTabs()
        {
            foreach (InboxFilterTabContainer tabContainer in Container.TabContainers)
            {
                SetupTab(tabContainer);
            }
        }

        // PORTED_RVA: 0x4ff7704
        private void SetupSearch()
        {
            if (Container.SearchView == null)
            {
                return;
            }

            Container.SearchView.Attach();
            Container.SearchView.Selected += OnSearchInputSelected;
            Container.SearchView.Deselected += OnSearchInputDeselected;
            Container.SearchView.SearchTextChanged += OnSearchTextChanged;
        }

        // PORTED_RVA: 0x4ff78ac
        private void SetDropdownDefaultValue()
        {
            if (Container.Dropdown == null)
            {
                return;
            }

            Container.Dropdown.value = _allItemsFilterIndex;
            Container.Dropdown.RefreshShownValue();
        }

        // PORTED_RVA: 0x4ff795c
        private void RefreshTabs()
        {
            foreach (InboxFilterTabController tab in _tabs)
            {
                bool isSync = Player.Character.States["is_sync"].Activated;
                tab.SwitchTab(isSync ? "sync" : "single");
            }
        }

        // PORTED_RVA: 0x4ff7db4
        private void SetupScroll()
        {
            Container.InfinityScroll.DisposeItems();
            Container.InfinityScroll.Setup(_collectionSorter.CurrentFilteredItems.Count);
            UpdateItemsStatus();
            UpdateEmptyStates();
            _needToSetupScroll = false;
        }

        // PORTED_RVA: 0x4ff7ed8
        private void UpdateEmptyStates()
        {
            int totalCount = _inboxItemsCollection.Count;
            int filteredCount = _collectionSorter.CurrentFilteredItems.Count;
            bool hasSearchText = _collectionSorter.HasSearchText;
            Container.InboxEmptyPanel.SetSafeActive(totalCount == 0);
            if (Container.SearchNotFoundState != null)
            {
                Container.SearchNotFoundState.State = totalCount != 0 && filteredCount <= 0 && hasSearchText ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4ff8070
        private void UpdateTabsNewState()
        {
            foreach (InboxFilterTabController tab in _tabs)
            {
                tab.UpdateNewState("single", _inboxItemsCollection.HaveNewSingleItems());
                tab.UpdateNewState("sync", _inboxItemsCollection.HaveNewSyncItems());
            }
        }

        // PORTED_RVA: 0x4ff83a0
        private void UpdateItemsStatus()
        {
            for (int i = Container.InfinityScroll.ItemsList.Count - 1; i >= 0; i--)
            {
                Container.InfinityScroll.ItemsList[i].UpdateStatus();
            }
        }

        // PORTED_RVA: 0x4ff8448
        private void OnSecondRateTick()
        {
            UpdateItemsStatus();
        }

        // PORTED_RVA: 0x4ff844c
        private void SetupTab(InboxFilterTabContainer tabContainer)
        {
            InboxFilterTabController tab;
            if (_tabs.Count == 0)
            {
                string term = DialogDescription.Params.GetString("single_tab_name_term", string.Empty);
                tab = new InboxFilterTabController("single", term, tabContainer, _collectionSorter);
            }
            else
            {
                string term = DialogDescription.Params.GetString("sync_tab_name_term", string.Empty);
                tab = new InboxFilterTabController("sync", term, tabContainer, _collectionSorter);
            }

            _tabs.Add(tab);
            tab.Init(_tabs);
        }

        // PORTED_RVA: 0x4ff8678
        private void OnInboxChanged(SortedInboxItemsViewCollection inbox)
        {
            UpdateInboxScroll();
            UpdateTabsNewState();
        }

        // PORTED_RVA: 0x4ff86a8
        private void UpdateInbox()
        {
            UpdateItemsStatus();
        }

        // PORTED_RVA: 0x4ff86c0
        private void OnSortedCollectionChanged(bool isNewTabSelected)
        {
            UpdateInboxScroll();
            if (isNewTabSelected)
            {
                ScrollToTop();
            }
        }

        // PORTED_RVA: 0x4ff870c
        public void ScrollToTop()
        {
            Container.ContentScrollRect.normalizedPosition = new Vector2(0f, 1f);
        }

        // PORTED_RVA: 0x4ff8728
        private void OnFilterItemChanged(int dropdownIndex)
        {
            _collectionSorter.ChangeFilterCategory(_dropdownCategories[dropdownIndex]);
        }

        // PORTED_RVA: 0x4ff8c90
        private void OnSearchInputSelected()
        {
            if (_searchInputBlock == null)
            {
                _searchInputBlock = Manager.InputController.BlockInput();
            }
        }

        // PORTED_RVA: 0x4ff8cd8
        private void OnSearchInputDeselected()
        {
            ReleaseSearchInputBlock();
        }

        // PORTED_RVA: 0x4ff8cdc
        private void ReleaseSearchInputBlock()
        {
            _searchInputBlock?.Dispose();
            _searchInputBlock = null;
        }

        // PORTED_RVA: 0x4ff8d88
        private void OnSearchTextChanged(string text)
        {
            if (_collectionSorter.SetSearchText(text))
            {
                ScrollToTop();
            }
        }

        // PORTED_RVA: 0x4ff8dbc
        protected override void OnHide()
        {
            _inboxItemsCollection.SetAllItemsViewed();
            ReleaseSearchInputBlock();
            SetActiveCameraDrag(true);
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x4ff8e10
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4ff8e18
        protected override void OnDispose()
        {
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            ReleaseSearchInputBlock();
            if (Container.SearchView != null)
            {
                Container.SearchView.Selected -= OnSearchInputSelected;
                Container.SearchView.Deselected -= OnSearchInputDeselected;
                Container.SearchView.SearchTextChanged -= OnSearchTextChanged;
                Container.SearchView.Detach();
            }

            _inboxItemsCollection.Changed -= OnInboxChanged;
            foreach (InfinityInboxItemGenericController item in Container.InfinityScroll.ItemsList)
            {
                item.Dispose();
            }

            _collectionSorter.FilterChanged -= OnSortedCollectionChanged;
            _collectionSorter.Dispose();
            _inboxItemsCollection.Dispose();
            Manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
        }

        // PORTED_RVA: 0x4ff9634
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4ff963c
        public InboxDialog()
        {
        }
    }
}
