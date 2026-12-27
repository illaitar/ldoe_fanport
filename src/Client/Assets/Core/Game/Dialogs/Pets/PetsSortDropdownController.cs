// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.PetsSortDropdownController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.InventoryModels.InventoriesSorters;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Pets
{
    public class PetsSortDropdownController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private TMP_Dropdown _dropdown;

        private const int _noneOptionIndex = -1;
        private const int _disabledSortDirectionState = 0;
        private const int _isInversedSortDirectionState = 1;
        private const int _isDirectSortDirectionState = 2;

        private PetsDialogViewDescription _view;
        private readonly List<PetsSortOption> _options;
        private int _selectedOptionIndex;
        private bool _isInversedSortDirection;

        // PORTED_RVA: 0x4ee66ec, 0x4ee86bc
        public event Action<IInventoriesSorter, bool> InventoriesSorterSelected;

        // PORTED_RVA: 0x4ee6568
        public void Init(PetsDialogViewDescription view)
        {
            _view = view;
            _dropdown.options = view.PetsSortRules.Select(rule => new TMP_Dropdown.OptionData(LocalizationManager.GetTermTranslation(rule.LabelTerm, true))).ToList();
            _selectedOptionIndex = _noneOptionIndex;
            _isInversedSortDirection = _view.IsInversedPetsSortByDefault;
            CallInited();
        }

        // PORTED_RVA: 0x4ee9b24
        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            OnDropdownOptionsListShow();
        }

        // PORTED_RVA: 0x4ee9b44
        private void OnDropdownOptionsListShow()
        {
            SelectOptionWithIndex(_selectedOptionIndex);
            UpdateSortDirectionStateForOption(_selectedOptionIndex);
        }

        // PORTED_RVA: 0x4ee7e30
        public void SetInteractable(bool interactable)
        {
            _dropdown.interactable = interactable;
        }

        // PORTED_RVA: 0x4ee9c40
        public void AddOption(PetsSortOption option)
        {
            option.Clicked += OnOptionClicked;
            _options.Add(option);
        }

        // PORTED_RVA: 0x4ee9dfc
        public void RemoveOption(PetsSortOption option)
        {
            option.Clicked -= OnOptionClicked;
            _options.Remove(option);
        }

        // PORTED_RVA: 0x4ee7d24
        public void ResetSelectedOption()
        {
            SelectOptionWithIndex(_noneOptionIndex);
        }

        // PORTED_RVA: 0x4ee9f60
        private void OnOptionClicked(PetsSortOption option)
        {
            int targetOptionIndex = _dropdown.value;
            UpdateInversedSortDirection(targetOptionIndex);
            SelectOptionWithIndex(targetOptionIndex);
            InventoriesSorterSelected?.Invoke(_view.PetsSortRules[targetOptionIndex].InventoriesSorter, _isInversedSortDirection);
        }

        // PORTED_RVA: 0x4eea07c
        private void UpdateInversedSortDirection(int sortOptionIndex)
        {
            _isInversedSortDirection = _selectedOptionIndex == sortOptionIndex
                ? !_isInversedSortDirection
                : _view.IsInversedPetsSortByDefault;
        }

        // PORTED_RVA: 0x4ee9b64
        private void SelectOptionWithIndex(int targetOptionIndex)
        {
            _selectedOptionIndex = targetOptionIndex;
            _dropdown.value = targetOptionIndex;
        }

        // PORTED_RVA: 0x4ee9b84
        private void UpdateSortDirectionStateForOption(int targetOptionIndex)
        {
            int activeState = _isInversedSortDirection ? _isInversedSortDirectionState : _isDirectSortDirectionState;
            for (int i = 0; i < _options.Count; i++)
            {
                _options[i].SortDirectionState.State = targetOptionIndex == i ? activeState : _disabledSortDirectionState;
            }
        }

        // PORTED_RVA: 0x4eea0b0
        public override void Dispose()
        {
            SelectOptionWithIndex(_noneOptionIndex);
            _options.Clear();
        }

        // PORTED_RVA: 0x4eea12c
        public PetsSortDropdownController()
        {
            InventoriesSorterSelected = delegate { };
            _options = new List<PetsSortOption>();
        }
    }
}
