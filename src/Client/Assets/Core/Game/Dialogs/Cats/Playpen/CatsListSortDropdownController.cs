// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatsListSortDropdownController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatsListSortDropdownController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private TMP_Dropdown _dropdown;

        private CatsListDialogDescription _dialogDescription;
        private readonly List<CatsSortOption> _options = new List<CatsSortOption>();
        private const int _noneOptionIndex = -1;
        private const string _sortPrefsKey = "cats_list_sort_index";
        private int _selectedOptionIndex;
        private CatsListController _catsListController;
        private CatsModel _catsModel;

        // PORTED_RVA: 0x52889b4, 0x52889bc
        public string CurrentSortLabelTerm { get; private set; }

        // PORTED_RVA: 0x52892c8
        public CatsListSortDropdownController()
        {
        }

        // PORTED_RVA: 0x5286988, 0x52893c0
        public void Init(
            GameManager manager,
            CatsListController catsListController,
            CatsListDialogDescription dialogDescription,
            CatsModel catsModel)
        {
            if (InitedController)
            {
                return;
            }

            _dialogDescription = dialogDescription;
            _catsListController = catsListController;
            _dropdown.options = _dialogDescription.CatsSortRules
                .Select(rule => new TMP_Dropdown.OptionData(LocalizationManager.GetTermTranslation(rule.LabelTerm)))
                .ToList();
            _catsModel = catsModel;
            _selectedOptionIndex = _noneOptionIndex;
            ApplySavedSort();
            _catsModel.CatReleased += OnCatReleased;
            CallInited();
        }

        // PORTED_RVA: 0x5288a44
        private void OnCatReleased(CatInventoryStackBase cat)
        {
            ReapplySort();
        }

        // PORTED_RVA: 0x5288a74
        public override void Dispose()
        {
            _catsModel.CatReleased -= OnCatReleased;
            SelectOptionWithIndex(_noneOptionIndex);
            foreach (CatsSortOption option in _options)
            {
                option.Clicked -= OnOptionClicked;
            }

            _options.Clear();
            CallDisposed();
        }

        // PORTED_RVA: 0x5288d58
        public void OnPointerClick(PointerEventData eventData)
        {
            SelectOptionWithIndex(_selectedOptionIndex);
        }

        // PORTED_RVA: 0x5288d60
        private void OnDropdownOptionsListShow()
        {
            SelectOptionWithIndex(_selectedOptionIndex);
        }

        // PORTED_RVA: 0x5288d68
        private void SelectOptionWithIndex(int targetOptionIndex)
        {
            _selectedOptionIndex = targetOptionIndex;
            _dropdown.value = targetOptionIndex;
        }

        // PORTED_RVA: 0x5288d88
        public void AddOption(CatsSortOption option)
        {
            option.Clicked += OnOptionClicked;
            _options.Add(option);
        }

        // PORTED_RVA: 0x5288f44
        public void RemoveOption(CatsSortOption option)
        {
            option.Clicked -= OnOptionClicked;
            _options.Remove(option);
        }

        // PORTED_RVA: 0x5288ca0
        public void ResetSelectedOption()
        {
            SelectOptionWithIndex(_noneOptionIndex);
        }

        // PORTED_RVA: 0x5288ff8
        private void OnOptionClicked(CatsSortOption option)
        {
            int index = _dropdown.value;
            SelectOptionWithIndex(index);
            LdoePlayerPrefs.SetInt(_sortPrefsKey, index);
            CatsSortRuleDescription rule = _dialogDescription.CatsSortRules[index];
            CurrentSortLabelTerm = rule.LabelTerm;
            _catsListController.Sort(rule.SortId, rule.IsAscending, rule.LabelTerm);
        }

        // PORTED_RVA: 0x52889c4
        private void ApplySavedSort()
        {
            _selectedOptionIndex = LdoePlayerPrefs.GetInt(_sortPrefsKey, _noneOptionIndex);
            TryApplySortRule();
        }

        // PORTED_RVA: 0x5288a48
        private void ReapplySort()
        {
            if (!TryApplySortRule())
            {
                _catsListController.SortDefault();
            }
        }

        // PORTED_RVA: 0x5289138
        private bool TryApplySortRule()
        {
            if (_selectedOptionIndex == _noneOptionIndex || _dialogDescription.CatsSortRules.Count <= _selectedOptionIndex)
            {
                return false;
            }

            _dropdown.value = _selectedOptionIndex;
            CatsSortRuleDescription rule = _dialogDescription.CatsSortRules[_selectedOptionIndex];
            CurrentSortLabelTerm = rule.LabelTerm;
            _catsListController.Sort(rule.SortId, rule.IsAscending, rule.LabelTerm);
            return true;
        }
    }
}
