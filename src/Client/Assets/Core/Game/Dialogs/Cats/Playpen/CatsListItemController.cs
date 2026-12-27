// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatsListItemController
using System;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatsListItemController : BaseCoreController
    {
        private enum SelectedState
        {
            NotSelected = 0,
            Selected = 1
        }

        private enum ActiveState
        {
            Active = 0,
            Inactive = 1
        }

        private readonly GameManager _manager;
        private readonly Selection<int> _selection;
        private readonly CatsListItemContainer _container;
        private readonly CatsModel _catsModel;
        private CatsDisplaySettings _displaySettings;
        private TimerViewController _timer;
        private CatRewardsController _rewardsController;
        private CatInventoryStackBase _catStack;
        private int _catIndex;
        private int _currentSelectedId;

        // PORTED_RVA: 0x5284920, 0x5282a2c
        public event Action<CatsListItemController> CatRemoved;

        // PORTED_RVA: 0x52877d0, 0x52877d8
        public bool IsActive { get; private set; }

        // PORTED_RVA: 0x52877e0
        public int CatIndex => _catIndex;

        // PORTED_RVA: 0x52877e8
        public CatInventoryStackBase CatStack => _catStack;

        // PORTED_RVA: 0x528486c
        public CatsListItemController(
            GameManager manager,
            Selection<int> selection,
            CatsListItemContainer container,
            (int, CatInventoryStackBase) catData,
            CatsModel catsModel,
            CatsDisplaySettings displaySettings)
        {
            _manager = manager;
            _selection = selection;
            _container = container;
            _catStack = catData.Item2;
            _catIndex = catData.Item1;
            _catsModel = catsModel;
            _displaySettings = displaySettings;
        }

        // PORTED_RVA: 0x5283a94
        public void UpdateCat((int, CatInventoryStackBase) catData)
        {
            _catStack = catData.Item2;
            _catIndex = catData.Item1;
            UpdateView();
        }

        // PORTED_RVA: 0x52830ac
        public void UpdateDisplaySettingsAndRefreshActive(CatsDisplaySettings displaySettings)
        {
            _displaySettings = displaySettings;
            UpdateActive();
        }

        // PORTED_RVA: 0x5282584
        public void UpdateCurrentSelected(int currentSelectedId)
        {
            _currentSelectedId = currentSelectedId;
            UpdateCatStatus(_catStack);
        }

        // PORTED_RVA: 0x5283214
        public void RefreshActive()
        {
            UpdateActive();
        }

        // PORTED_RVA: 0x5287b54
        protected override void OnActivate()
        {
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x5287db8
        protected override void OnDeactivate()
        {
            Detach();
            DisposerRewardsController();
            DisposeTimer();
        }

        // PORTED_RVA: 0x5287b6c
        private void Attach()
        {
            _catsModel.CatRemoved += OnCatRemoved;
            _catsModel.CatGrownUp += OnCatGrownUp;
            _catsModel.CatSkippedTimer += OnCatChanged;
            _catsModel.CatChanged += OnCatChanged;
            _selection.Selected += OnItemSelected;
            _container.SelectButton.onClick.AddListener(OnSelectButtonClicked);
        }

        // PORTED_RVA: 0x5287dd8
        private void Detach()
        {
            _catsModel.CatRemoved -= OnCatRemoved;
            _catsModel.CatGrownUp -= OnCatGrownUp;
            _catsModel.CatSkippedTimer -= OnCatChanged;
            _catsModel.CatChanged -= OnCatChanged;
            _selection.Selected -= OnItemSelected;
            _container.SelectButton.onClick.RemoveListener(OnSelectButtonClicked);
        }

        // PORTED_RVA: 0x5288168
        private void OnCatGrownUp((int, CatInventoryStackBase) catInfo)
        {
            if (_catStack == catInfo.Item2)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x528817c
        private void OnCatChanged(IInventoryStack stack)
        {
            if (_catStack == stack)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x5288190
        private void OnCatRemoved(CatInventoryStackBase stack)
        {
            if (_catStack != stack)
            {
                return;
            }

            if (_selection.Item == _catIndex)
            {
                _selection.Item = -1;
            }

            _catStack = null;
            _catIndex = -1;
            UpdateView();
            CatRemoved?.Invoke(this);
        }

        // PORTED_RVA: 0x528825c
        private void InitRewardsController()
        {
            CatData catData = _catStack != null ? _catStack.Data : null;
            _rewardsController = new CatRewardsController(
                _manager,
                _container.RewardsList,
                catData,
                (_displaySettings.RandomRewardTooltipHeader, _displaySettings.RandomRewardTooltipBody),
                _container.SelectButton,
                _displaySettings.HideRankTexts);
            _rewardsController.OnRewardClicked += OnRewardCellClicked;
            _rewardsController.Activate();
        }

        // PORTED_RVA: 0x5288024
        private void DisposerRewardsController()
        {
            if (_rewardsController == null)
            {
                return;
            }

            _rewardsController.OnRewardClicked -= OnRewardCellClicked;
            _rewardsController.Deactivate();
        }

        // PORTED_RVA: 0x52877f0
        private void UpdateView()
        {
            DisposeTimer();
            DisposerRewardsController();
            InitRewardsController();
            UpdateActive();
            if (_catStack == null)
            {
                return;
            }

            InitTimer(_catStack);
            UpdateStaticData(_catStack);
            UpdateGrowTimer(_catStack);
            UpdateCatStatus(_catStack);
        }

        // PORTED_RVA: 0x5287854
        private void UpdateActive()
        {
            IsActive = false;
            if (_catStack == null)
            {
                _container.ActiveState.State = (int)ActiveState.Inactive;
                if (_displaySettings.HideIfNoStack)
                {
                    _container.Root.SetSafeActive(false);
                }

                return;
            }

            bool visible = true;
            if (_catStack is KittenInventoryStack)
            {
                if (!_displaySettings.CatsFilter.ShowKittens)
                {
                    visible = false;
                }
            }
            else if (_catStack is CatInventoryStack adultCat && adultCat.InHouse)
            {
                if (!_displaySettings.CatsFilter.ShowInHouse)
                {
                    visible = false;
                }
            }

            if (visible)
            {
                if (_catStack.Gender == 0 && _displaySettings.CatsFilter.GenderFilter == CatListFilter.CatGenderFilter.Female)
                {
                    visible = false;
                }
                else if (_catStack.Gender == 1 && _displaySettings.CatsFilter.GenderFilter == CatListFilter.CatGenderFilter.Male)
                {
                    visible = false;
                }
            }

            if (!visible)
            {
                _container.ActiveState.State = (int)ActiveState.Inactive;
                _container.Root.SetSafeActive(false);
                return;
            }

            IsActive = true;
            _container.ActiveState.State = (int)ActiveState.Active;
            _container.Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x52885e4
        private void UpdateStaticData(CatInventoryStackBase stack)
        {
            _container.Name.text = stack.Name;
            _container.SetCatIcon(_catsModel.GetIcon(_manager, stack.Data, stack is KittenInventoryStack));
            _container.RankState.State = _catsModel.CalculateRank(stack.Experience);
            _container.GenderState.State = stack.Gender;
            _container.ExperienceString.text = string.Format(
                LocalizationManager.GetTermTranslation(_displaySettings.ExperienceTerm),
                stack.Experience);
        }

        // PORTED_RVA: 0x52883d0
        private void InitTimer(CatInventoryStackBase stack)
        {
            if (!(stack is KittenInventoryStack kittenStack))
            {
                return;
            }

            _timer = new TimerViewController(
                _manager,
                new AmountTimer(_manager.Player, new SimpleAmount(kittenStack.EndTs)),
                _container.TimerView,
                new SimpleTimerViewFormatter());
            _timer.Activate();
            _timer.Finished += OnTimerFinished;
        }

        // PORTED_RVA: 0x52880c4
        private void DisposeTimer()
        {
            if (_timer == null)
            {
                return;
            }

            _timer.Finished -= OnTimerFinished;
            _timer.Deactivate();
        }

        // PORTED_RVA: 0x52888cc
        private void OnRewardCellClicked()
        {
            SelectThisStack();
        }

        // PORTED_RVA: 0x5288948
        private void OnSelectButtonClicked()
        {
            SelectThisStack();
        }

        // PORTED_RVA: 0x52888d0
        private void SelectThisStack()
        {
            _selection.Item = _catIndex;
        }

        // PORTED_RVA: 0x528894c
        private void OnItemSelected(Selection<int> self, int oldItem, int newItem)
        {
            _container.SelectionState.State = _catStack != null && _catIndex == newItem
                ? (int)SelectedState.Selected
                : (int)SelectedState.NotSelected;
        }

        // PORTED_RVA: 0x5288994
        private void OnTimerFinished()
        {
            UpdateGrowTimer(_catStack);
            UpdateCatStatus(_catStack);
        }

        // PORTED_RVA: 0x52887f8
        private void UpdateGrowTimer(CatInventoryStackBase stack)
        {
            bool finished = !(stack is KittenInventoryStack kittenStack) || _catsModel.GetKittenTimeToGrow(_manager, kittenStack) <= 0.0;
            _container.GrowTimerState.State = finished ? 1 : 0;
        }

        // PORTED_RVA: 0x5287a34
        private void UpdateCatStatus(CatInventoryStackBase stack)
        {
            int state;
            if (_catStack != null && _catIndex == _currentSelectedId)
            {
                state = 3;
            }
            else if (stack is KittenInventoryStack kittenStack)
            {
                state = _catsModel.GetKittenTimeToGrow(_manager, kittenStack) <= 0.0 ? 0 : 2;
            }
            else if (stack is CatInventoryStack adultCat && adultCat.InHouse)
            {
                state = 1;
            }
            else
            {
                state = 2;
            }

            _container.CatState.State = state;
        }
    }
}
