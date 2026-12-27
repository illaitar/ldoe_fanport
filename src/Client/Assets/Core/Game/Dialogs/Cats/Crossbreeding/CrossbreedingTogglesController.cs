// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Crossbreeding.CrossbreedingTogglesController
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.UI.Common.TogglePair;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Cats.Crossbreeding
{
    public class CrossbreedingTogglesController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly Selection<int> _maleSelection;
        private readonly Selection<int> _femaleSelection;
        private readonly CrossbreedingCatsDescription _dialogDescription;
        private readonly BreedingCatContainer _container;
        private readonly CatsModel _catsModel;
        private readonly List<int> _selectedRewards = new List<int>();
        private CancellationToken _cancellationToken;
        private int _selectedAppearance;

        // PORTED_RVA: 0x52905f8
        public CrossbreedingTogglesController(
            GameManager manager,
            Selection<int> maleSelection,
            Selection<int> femaleSelection,
            CrossbreedingCatsDescription dialogDescription,
            BreedingCatContainer container)
        {
            _manager = manager;
            _maleSelection = maleSelection;
            _femaleSelection = femaleSelection;
            _dialogDescription = dialogDescription;
            _container = container;
            _catsModel = _manager.Player.CatsModel;
        }

        // PORTED_RVA: 0x529181c
        protected override void OnActivate()
        {
            UpdateStates();
            UpdateToggles(_maleSelection.Item, _container.MaleCatToggleStates);
            UpdateToggles(_femaleSelection.Item, _container.FemaleCatToggleStates);
            UpdateSelectedTogglesData();
            UpdateProgressBar();
            UpdateCrossBreedButtonInteractable();
            _cancellationToken = _container.destroyCancellationToken;
            Attach();
        }

        // PORTED_RVA: 0x529286c
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x5292478
        private void Attach()
        {
            _container.CrossbreedingButton.onClick.AddListener(OnCrossbreedingClick);
            _catsModel.CatAdded += OnCatAdded;
            _catsModel.CatRemoved += OnCatRemoved;
            _catsModel.CatGrownUp += OnCatGrownUp;
            _maleSelection.Selected += OnMaleCatChanged;
            _femaleSelection.Selected += OnFemaleCatChanged;
            _container.AppearanceTogglePairs.Changed += OnToggleChanged;
            foreach (TogglePairView togglePair in _container.RewardsTogglePairsList)
            {
                togglePair.Changed += OnToggleChanged;
            }
        }

        // PORTED_RVA: 0x5292870
        private void Detach()
        {
            _container.CrossbreedingButton.onClick.RemoveListener(OnCrossbreedingClick);
            _catsModel.CatAdded -= OnCatAdded;
            _catsModel.CatRemoved -= OnCatRemoved;
            _catsModel.CatGrownUp -= OnCatGrownUp;
            _maleSelection.Selected -= OnMaleCatChanged;
            _femaleSelection.Selected -= OnFemaleCatChanged;
            _container.AppearanceTogglePairs.Changed -= OnToggleChanged;
            foreach (TogglePairView togglePair in _container.RewardsTogglePairsList)
            {
                togglePair.Changed -= OnToggleChanged;
            }
        }

        // PORTED_RVA: 0x5292c64, 0x5292f50, 0x529390c
        private void OnCrossbreedingClick()
        {
            if (!_catsModel.TryGetCatByIndex(_maleSelection.Item, out CatInventoryStackBase maleCatStack))
            {
                return;
            }

            if (!_catsModel.TryGetCatByIndex(_femaleSelection.Item, out CatInventoryStackBase femaleCatStack))
            {
                return;
            }

            int totalExp = maleCatStack.Experience + femaleCatStack.Experience;
            int kittenRank = _catsModel.CalculateRank(totalExp);
            bool isKittenLevelUp = _catsModel.CalculateRank(maleCatStack.Experience) < kittenRank &&
                                   _catsModel.CalculateRank(femaleCatStack.Experience) < kittenRank;

            CatData kittenData = _catsModel.GenerateCatDataByParentsData(
                maleCatStack,
                femaleCatStack,
                _selectedAppearance,
                _selectedRewards,
                totalExp);

            ConfirmCrossbreedCatsDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmCrossbreedCatsDialog>("confirm_crossbreed_cat");
            dialog.Setup(
                kittenData,
                _selectedAppearance >= 0,
                isKittenLevelUp,
                _dialogDescription.ConfirmDialogHeaderTerm,
                string.Empty,
                "ui_confirm_button",
                true);
            dialog.AddOnConfirm(isConfirmed => OnConfirmRemoveCat(isConfirmed, kittenData, maleCatStack, femaleCatStack));
            dialog.Show();
        }

        // PORTED_RVA: 0x5292f58
        private void OnConfirmRemoveCat(bool isConfirmed, CatData kittenData, CatInventoryStackBase maleCatStack, CatInventoryStackBase femaleCatStack)
        {
            if (!isConfirmed || _cancellationToken.IsCancellationRequested)
            {
                return;
            }

            SendParentsCrossAnalytics(kittenData, maleCatStack, femaleCatStack);
            _catsModel.CrossbreedCats(kittenData, maleCatStack, femaleCatStack);
            _manager.AnalyticsManager.CustomTrack(true, true, "cat_workbench", "window_open", "crossbreeding_cats_dialog", 1, "received_kitten_dialog");
            _maleSelection.Item = -1;
        }

        // PORTED_RVA: 0x52930ec
        private void SendParentsCrossAnalytics(CatData kittenData, CatInventoryStackBase maleCatStack, CatInventoryStackBase femaleCatStack)
        {
            if (maleCatStack == null || femaleCatStack == null || kittenData == null)
            {
                return;
            }

            List<string> maleRewards = maleCatStack.Rewards;
            List<string> femaleRewards = femaleCatStack.Rewards;
            Dictionary<string, object> fields = new Dictionary<string, object>();
            fields.Add("sublabel_1", FormatCrossReward(femaleRewards, maleRewards, _selectedRewards, 0));
            fields.Add("sublabel_2", FormatCrossReward(femaleRewards, maleRewards, _selectedRewards, 1));
            fields.Add("sublabel_3", FormatCrossReward(femaleRewards, maleRewards, _selectedRewards, 2));
            fields.Add("sublabel_4", FormatCrossReward(femaleRewards, maleRewards, _selectedRewards, 3));
            fields.Add("sublabel_5", FormatCrossReward(femaleRewards, maleRewards, _selectedRewards, 4));
            fields.Add("value_2", maleCatStack.Data.Experience.ToString());

            string femaleAppearanceSelected = _selectedAppearance == 1 ? "1" : "0";
            string maleAppearanceSelected = _selectedAppearance == 0 ? "1" : "0";

            AnalyticsManager analyticsManager = _manager.AnalyticsManager;
            string breedParam = string.Concat(new string[]
            {
                _catsModel.GetBreedId(femaleCatStack.Breed, femaleCatStack.Color),
                "_",
                femaleAppearanceSelected,
                "_",
                _catsModel.GetBreedId(maleCatStack.Breed, maleCatStack.Color),
                "_",
                maleAppearanceSelected
            });
            analyticsManager.SendParentsCross(breedParam, femaleCatStack.Data.Experience, fields);
        }

        // PORTED_RVA: 0x529354c
        private static string FormatCrossReward(List<string> femaleRewards, List<string> maleRewards, List<int> selectedRewards, int i)
        {
            string femaleReward = i < femaleRewards.Count ? femaleRewards[i] : string.Empty;
            string maleReward = i < maleRewards.Count ? maleRewards[i] : string.Empty;
            string femaleSelected = i < selectedRewards.Count && selectedRewards[i] == 1 ? "1" : "0";
            string maleSelected = i < selectedRewards.Count && selectedRewards[i] == 0 ? "1" : "0";
            return string.Concat(new string[]
            {
                femaleReward,
                "_",
                femaleSelected,
                "_",
                maleReward,
                "_",
                maleSelected
            });
        }

        // PORTED_RVA: 0x529380c
        private void OnToggleChanged()
        {
            UpdateSelectedTogglesData();
        }

        // PORTED_RVA: 0x5291c78, 0x5293904
        private void UpdateSelectedTogglesData()
        {
            if (!_catsModel.TryGetCatByIndex(_maleSelection.Item, out CatInventoryStackBase maleCat) ||
                !_catsModel.TryGetCatByIndex(_femaleSelection.Item, out CatInventoryStackBase femaleCat))
            {
                _container.HeaderHintState.State = 1;
                return;
            }

            _container.HeaderHintState.State = 0;
            bool isMaleSelected = _container.AppearanceTogglePairs.IsToggleASelected;
            bool isFemaleSelected = _container.AppearanceTogglePairs.IsToggleBSelected;
            _selectedAppearance = (!isMaleSelected && !isFemaleSelected) ? -1 : (isMaleSelected ? 0 : 1);

            int maleRank = _catsModel.CalculateRank(maleCat.Experience);
            int femaleRank = _catsModel.CalculateRank(femaleCat.Experience);
            int maxRank = Math.Max(maleRank, femaleRank);
            _selectedRewards.Clear();

            for (int i = 0; i < _container.RewardsTogglePairsList.Count && i < maxRank; i++)
            {
                TogglePairView togglePair = _container.RewardsTogglePairsList[i];
                bool isRewardA = togglePair.IsToggleASelected;
                bool isRewardB = togglePair.IsToggleBSelected;
                int selectedReward = isRewardA ? 0 : (isRewardB ? 1 : -1);
                _selectedRewards.Add(selectedReward);
            }

            string appearanceTerm = (!isMaleSelected && !isFemaleSelected)
                ? _dialogDescription.CrossbreedingHeaderHintNotSelectedSubstring
                : (isMaleSelected ? _dialogDescription.CrossbreedingHeaderHintMaleSubstring : _dialogDescription.CrossbreedingHeaderHintFemaleSubstring);

            int selectedCount = maxRank - _selectedRewards.Count(r => r == -1);
            string countText = string.Format("{0}/{1}", selectedCount, maxRank);
            string headerFormat = LocalizationManager.GetTermTranslation(_dialogDescription.CrossbreedingHeaderHint, true);
            string appearanceText = LocalizationManager.GetTermTranslation(appearanceTerm, true);
            _container.HeaderHintText.text = string.Format(headerFormat, appearanceText, countText);
        }

        // PORTED_RVA: 0x52918e0
        private void UpdateStates()
        {
            bool haveCats = _catsModel.HaveCatsForBreeding();
            _container.ShopButtonState.State = haveCats ? 0 : 1;
            _container.ReadyToBreedPanelState.State = haveCats ? 1 : 0;
        }

        // PORTED_RVA: 0x5293810
        private void OnCatAdded((int, CatInventoryStackBase) catData)
        {
            UpdateStates();
        }

        // PORTED_RVA: 0x5293814
        private void OnCatRemoved(CatInventoryStackBase catStack)
        {
            UpdateStates();
        }

        // PORTED_RVA: 0x5293818
        private void OnCatGrownUp((int, CatInventoryStackBase) catInfo)
        {
            UpdateStates();
        }

        // PORTED_RVA: 0x529381c
        private void OnFemaleCatChanged(Selection<int> self, int oldItem, int newItem)
        {
            UpdateToggles(newItem, _container.FemaleCatToggleStates);
            UpdateSelectedTogglesData();
            UpdateProgressBar();
            UpdateCrossBreedButtonInteractable();
        }

        // PORTED_RVA: 0x5293858
        private void OnMaleCatChanged(Selection<int> self, int oldItem, int newItem)
        {
            UpdateToggles(newItem, _container.MaleCatToggleStates);
            UpdateSelectedTogglesData();
            UpdateProgressBar();
            UpdateCrossBreedButtonInteractable();
        }

        // PORTED_RVA: 0x52923c0
        private void UpdateCrossBreedButtonInteractable()
        {
            _container.CrossbreedingButton.interactable =
                _catsModel.TryGetCatByIndex(_maleSelection.Item, out _) &&
                _catsModel.TryGetCatByIndex(_femaleSelection.Item, out _);
        }

        // PORTED_RVA: 0x5292190
        private void UpdateProgressBar()
        {
            if (!_catsModel.TryGetCatByIndex(_maleSelection.Item, out CatInventoryStackBase maleCat) ||
                !_catsModel.TryGetCatByIndex(_femaleSelection.Item, out CatInventoryStackBase femaleCat))
            {
                _container.ProgressBarState.State = 1;
                return;
            }

            int totalExp = maleCat.Experience + femaleCat.Experience;
            int rank = _catsModel.CalculateRank(totalExp);
            (int, int) borders = _catsModel.CalculateRankBorders(totalExp);
            _container.ProgressBarState.State = 0;
            _container.KittenProgressBar.fillAmount = borders.Item1 == borders.Item2 ? 1f : (float)totalExp / (float)borders.Item2;
            _container.KittenExperienceText.text = string.Format("{0}/{1}", totalExp, borders.Item2);
            _container.ProgressBarRankState.State = rank;
        }

        // PORTED_RVA: 0x5291950
        private void UpdateToggles(int newItem, List<StateElementBase> toggleStates)
        {
            _container.AppearanceTogglePairs.ClearToggles();
            foreach (TogglePairView togglePair in _container.RewardsTogglePairsList)
            {
                togglePair.ClearToggles();
            }

            if (!_catsModel.TryGetCatByIndex(newItem, out CatInventoryStackBase catStack))
            {
                foreach (StateElementBase toggleState in toggleStates)
                {
                    toggleState.State = 0;
                }
                return;
            }

            int rank = _catsModel.CalculateRank(catStack.Experience);
            for (int i = 0; i < toggleStates.Count; i++)
            {
                toggleStates[i].State = i < rank ? 1 : 0;
            }
        }
    }
}
