// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.NewBuildPanelItemContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public sealed class NewBuildPanelItemContainer : MonoBehaviour, IStackPricesContainer, ICommunicationsUiContainer
    {
        private enum ResourcesLayoutState
        {
            Disabled = 0,
            OnePair = 1,
            TwoPairs = 2,
            ThreePairs = 3,
            Single = 4,
        }

        private enum InfoIconState
        {
            Disabled = 0,
            Locked = 1,
            Equipped = 2,
            Available = 3,
        }

        private enum NewMaxItemState
        {
            Disabled = 0,
            NewItemAvailable = 1,
            MaxItemsWasBuilt = 2,
        }

        private enum SelectionState
        {
            EnoughResourcesSelected = 0,
            NotEnoughResourcesSelected = 1,
            Disabled = 2,
        }

        private enum AvailabilityState
        {
            NotAvailable = 0,
            Available = 1,
        }

        [SerializeField]
        private GameObject _rootGo;
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private CustomText _name;
        [SerializeField]
        private CustomText _totalAmount;
        [Space]
        [SerializeField]
        private Button _selfButton;
        [Space]
        [SerializeField]
        private StateElementBase _itemState;
        [SerializeField]
        private StateElementBase _iconState;
        [SerializeField]
        private StateElementBase _selectedBgState;
        [SerializeField]
        private StateElementBase _newState;
        [SerializeField]
        private StateElementBase _availabilityState;
        [Space]
        [SerializeField]
        private List<ArchitectPriceContainer> _prices;
        [SerializeField]
        private List<CommunicationUiSlot> _communicationUiSlots;
        [Space]
        [SerializeField]
        private UIElementObject _uIElementObject;
        private int _currentOccupiedSlot;

        // PORTED_RVA: 0x4cba460
        public string Id => _uIElementObject.Id;

        // PORTED_RVA: 0x4cba478
        public GameObject RootGo => _rootGo;

        // PORTED_RVA: 0x4cba480
        public Button SelfButton => _selfButton;

        // PORTED_RVA: 0x4cba488
        public IList<ArchitectPriceContainer> Prices => _prices;

        // PORTED_RVA: 0x4cba490
        public void SetStaticView(string labelText, Sprite spriteItem)
        {
            _name.SetText(labelText);
            _icon.sprite = spriteItem;
        }

        // PORTED_RVA: 0x4cba4d0
        public void SetTotalAmount(int value)
        {
            _totalAmount.text = value.ToString();
        }

        // PORTED_RVA: 0x4cba510
        public void ChangeUIId(string newId)
        {
            _uIElementObject.ChangeUIId(newId);
        }

        // PORTED_RVA: 0x4cba528
        public CommunicationUiSlot GetCommunicationViewSlot()
        {
            if (_currentOccupiedSlot < _communicationUiSlots.Count)
            {
                return _communicationUiSlots[_currentOccupiedSlot++];
            }
            return null;
        }

        // PORTED_RVA: 0x4cba5ac
        public void ClearCommunicationsSlots()
        {
            foreach (CommunicationUiSlot slot in _communicationUiSlots)
            {
                slot.RootGo.SetSafeActive(false);
            }
            _currentOccupiedSlot = 0;
        }

        // PORTED_RVA: 0x4cba6f0
        public void DisableUnusedSlots()
        {
            for (int i = _currentOccupiedSlot; i < _communicationUiSlots.Count; i++)
            {
                _communicationUiSlots[i].RootGo.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4cba784
        public void SetResourcesLayoutState(bool isSelected, bool hasItem, int recipesCount)
        {
            if (!isSelected)
            {
                _itemState.State = (int)ResourcesLayoutState.Disabled;
            }
            else if (!hasItem)
            {
                _itemState.State = recipesCount < 5
                    ? (recipesCount > 2 ? (int)ResourcesLayoutState.TwoPairs : (int)ResourcesLayoutState.OnePair)
                    : (int)ResourcesLayoutState.ThreePairs;
            }
            else
            {
                _itemState.State = (int)ResourcesLayoutState.Single;
            }
        }

        // PORTED_RVA: 0x4cba7dc
        public void SetInfoIconState(bool checkBuilderRequirement, bool hasItem, bool hasResourcesToBuild)
        {
            if (!checkBuilderRequirement)
            {
                _iconState.State = (int)InfoIconState.Locked;
            }
            else if (!hasItem)
            {
                _iconState.State = hasResourcesToBuild ? (int)InfoIconState.Available : (int)InfoIconState.Disabled;
            }
            else
            {
                _iconState.State = (int)InfoIconState.Equipped;
            }
        }

        // PORTED_RVA: 0x4cba828
        public void SetNewMaxState(bool checkBuilderRequirement, bool isNewItemUnlocked, bool isMaxItemsWasBuilt)
        {
            if (isMaxItemsWasBuilt)
            {
                _newState.State = (int)NewMaxItemState.MaxItemsWasBuilt;
            }
            else
            {
                _newState.State = (checkBuilderRequirement && isNewItemUnlocked) ? (int)NewMaxItemState.NewItemAvailable : (int)NewMaxItemState.Disabled;
            }
        }

        // PORTED_RVA: 0x4cba87c
        public void SetSelectedBackgroundState(bool isSelected, bool hasItem, bool hasResourcesToBuild)
        {
            if (!isSelected)
            {
                _selectedBgState.State = (int)SelectionState.Disabled;
            }
            else
            {
                _selectedBgState.State = (hasItem || hasResourcesToBuild) ? (int)SelectionState.EnoughResourcesSelected : (int)SelectionState.NotEnoughResourcesSelected;
            }
        }

        // PORTED_RVA: 0x4cba8d0
        public void SetAvailabilityState(bool checkBuilderRequirement, bool isMaxItemsWasBuilt)
        {
            _availabilityState.State = (checkBuilderRequirement && !isMaxItemsWasBuilt) ? (int)AvailabilityState.Available : (int)AvailabilityState.NotAvailable;
        }

        // PORTED_RVA: 0x4cba908
        public NewBuildPanelItemContainer()
        {
        }
    }
}
