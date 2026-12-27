// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryLevelUpController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks.LevelUpDialog
{
    public class MercenaryLevelUpController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryLevelUpContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Models.Model.Mercenaries.Mercenary.IMercenary _currentMercenary;
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemController _resourceViewPrefab;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemController> _cells = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemController>();
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Models.Model.Mercenaries.Token.MercenaryTokenDescription> _tokenSelection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Models.Model.Mercenaries.Token.MercenaryTokenDescription>();
        private string _levelTerm;
        private int _selectedCount;
        private int _upgradeHoldAddTokenCount;
        private int _maxCountToSelect;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.ControllerBase> _dialogStateSelection;
        private global::Assets.Core.Game.Dialogs.Barracks.GradeUpExperienceController _expController;
        private global::Assets.Core.Manager.AnalyticsManager _analytics;
        private int _prevLvl;

        // PORTED_RVA: 0x52c58f4
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Models.Model.Mercenaries.Mercenary.IMercenary currentMercenary, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.ControllerBase> dialogStateSelection, global::Assets.Core.Game.Dialogs.Barracks.GradeUpExperienceController expController, string levelTerm)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _currentMercenary = currentMercenary;
            _dialogStateSelection = dialogStateSelection;
            _expController = expController;
            _analytics = _manager.Player.Context.AnalyticsManager;
            _upgradeHoldAddTokenCount = _manager.References.NewMercenariesDescription.HoldAddTokensCount;
            _prevLvl = _currentMercenary.ExperienceResource.CurrentLevel;
            _levelTerm = levelTerm;
            _resourceViewPrefab = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).GetComponent<global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemController>("prefab_MercenaryTokenItemView");
            UpdateView();
            _dialogStateSelection.Selected += OnStateSelected;
            _tokenSelection.Selected += OnTokenSelected;
            _manager.Player.NewMercenaries.CollectionUpdated += OnMercenariesUpdated;
            _container.PlusButton.OnClick.AddListener(OnPlusButtonClickHandler);
            _container.PlusButton.OnHold.AddListener(OnPlusButtonHoldHandler);
            _container.MinusButton.OnClick.AddListener(OnMinusButtonClickHandler);
            _container.MinusButton.OnHold.AddListener(OnMinusButtonHoldHandler);
            _container.ApplyTokenButton.onClick.AddListener(OnApplyButtonClickHandler);
            UpdatePlusMinusButtonsInteractable(_tokenSelection.Item);
        }

        // PORTED_RVA: 0x52c6074
        private void OnMercenariesUpdated()
        {
            UpdateMaxCount(_tokenSelection.Item);
            ResetSelectedCount();
            UpdatePlusMinusButtonsInteractable(_tokenSelection.Item);
            UpdateSelectedCountView();
            if (_currentMercenary.ExperienceResource.CurrentLevel <= _prevLvl)
            {
                return;
            }
            var desc = _manager.References.NewMercenariesDescription.Mercenaries[_currentMercenary.ExperienceResource.Id];
            _manager.SoundManager.PlaySound(desc.LevelUpSound);
            _analytics.CustomTrack(true, true, "battler", "hero", "levelup", _currentMercenary.ExperienceResource.CurrentLevel + 1, _currentMercenary.Id);
            _prevLvl = _currentMercenary.ExperienceResource.CurrentLevel;
        }

        // PORTED_RVA: 0x52c6914
        private void OnStateSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.ControllerBase> self, global::Assets.Core.Game.ControllerBase olditem, global::Assets.Core.Game.ControllerBase newitem)
        {
            if (olditem == newitem)
            {
                return;
            }
            bool isSelected = _dialogStateSelection.Item == this;
            SetVisibleCells(isSelected);
            if (isSelected)
            {
                _container.MinusButton.interactable = true;
            }
            _expController.UpdatePreviewBar(0f);
        }

        // PORTED_RVA: 0x52c6b54
        private async void OnApplyButtonClickHandler()
        {
            if (_tokenSelection.Item == null)
            {
                return;
            }
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _container.ApplyTokenButton.interactable = false;
            await global::Assets.Core.Models.NewMercenaries.MercenariesSender.ApplyTokens(_manager.Player, _tokenSelection.Item.Id, _selectedCount, _currentMercenary.Id);
            UpdateMaxCount(_tokenSelection.Item);
            ResetSelectedCount();
            UpdateSelectedCountView();
        }

        // PORTED_RVA: 0x52c6418
        private void UpdateMaxCount(global::Models.Model.Mercenaries.Token.MercenaryTokenDescription tokenDescription)
        {
            var expResource = _currentMercenary.ExperienceResource;
            long currentExp = expResource.Amount;
            int maxLevelExp = expResource.Description.Levels[expResource.MaximumLevel - 1].ExperienceAmount;
            long expPerToken = tokenDescription.ExperienceAmount;
            var tokenEither = _manager.Player.NewMercenaries.GetMercenaryToken(tokenDescription.Id);
            int owned = tokenEither.IsRight ? (int)tokenEither.AsRight.Amount : 0;
            long diff = maxLevelExp - currentExp;
            long needed = expPerToken != 0 ? diff / expPerToken : 0L;
            int maxNeeded = (int)needed;
            if (diff != needed * expPerToken)
            {
                maxNeeded++;
            }
            _maxCountToSelect = global::System.Math.Min(owned, maxNeeded);
        }

        // PORTED_RVA: 0x52c6bfc
        private int GetTokenCount()
        {
            var tokenEither = _manager.Player.NewMercenaries.GetMercenaryToken(_tokenSelection.Item.Id);
            return tokenEither.IsRight ? (int)tokenEither.AsRight.Amount : 0;
        }

        // PORTED_RVA: 0x52c6dc4
        private void OnPlusButtonClickHandler()
        {
            _selectedCount++;
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            RefreshSelectedCount();
        }

        // PORTED_RVA: 0x52c6f2c
        private void OnPlusButtonHoldHandler()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _selectedCount = global::System.Math.Min(_selectedCount + _upgradeHoldAddTokenCount, _maxCountToSelect);
            RefreshSelectedCount();
        }

        // PORTED_RVA: 0x52c6e34
        private void RefreshSelectedCount()
        {
            _selectedCount = global::System.Math.Min(global::System.Math.Max(_selectedCount, 0), GetTokenCount());
            _container.ApplyTokenButton.interactable = _selectedCount > 0 && _selectedCount <= _maxCountToSelect;
            _container.PlusButton.interactable = _selectedCount < _maxCountToSelect;
            UpdatePreviewBar();
            UpdateSelectedCountView();
        }

        // PORTED_RVA: 0x52c6fdc
        private void UpdatePreviewBar()
        {
            var expResource = _currentMercenary.ExperienceResource;
            int prevThreshold = expResource.CurrentLevel == 0
                ? 0
                : expResource.Description.Levels[expResource.CurrentLevel - 1].ExperienceAmount;
            long currentExp = expResource.Amount;
            int nextThreshold = expResource.Description.Levels[expResource.CurrentLevel].ExperienceAmount;
            float value = (float)((currentExp - prevThreshold) + (long)(_tokenSelection.Item.ExperienceAmount * _selectedCount))
                / (float)(nextThreshold - prevThreshold);
            _expController.UpdatePreviewBar(value);
        }

        // PORTED_RVA: 0x52c7244
        private void OnMinusButtonClickHandler()
        {
            _selectedCount--;
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            RefreshSelectedCount();
        }

        // PORTED_RVA: 0x52c72b4
        private void OnMinusButtonHoldHandler()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _selectedCount = global::System.Math.Max(_selectedCount - _upgradeHoldAddTokenCount, 0);
            RefreshSelectedCount();
        }

        // PORTED_RVA: 0x52c6794
        private void UpdateSelectedCountView()
        {
            _container.ApplyTokenCountLabel.text = _selectedCount.ToString();
            var expResource = _currentMercenary.ExperienceResource;
            string levelTerm = global::I2.Loc.LocalizationManager.GetTermTranslation(_levelTerm);
            _expController.UpdateAdditionalViewByExp(expResource, levelTerm, _tokenSelection.Item.ExperienceAmount * _selectedCount);
        }

        // PORTED_RVA: 0x52c7358
        private void OnTokenSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Models.Model.Mercenaries.Token.MercenaryTokenDescription> self, global::Models.Model.Mercenaries.Token.MercenaryTokenDescription olditem, global::Models.Model.Mercenaries.Token.MercenaryTokenDescription newitem)
        {
            UpdateMaxCount(newitem);
            ResetSelectedCount();
            UpdateSelectedCountView();
            UpdatePreviewBar();
            UpdatePlusMinusButtonsInteractable(newitem);
        }

        // PORTED_RVA: 0x52c5e80
        private void UpdatePlusMinusButtonsInteractable(global::Models.Model.Mercenaries.Token.MercenaryTokenDescription tokenDescription)
        {
            bool interactable = false;
            if (tokenDescription != null)
            {
                var tokenEither = _manager.Player.NewMercenaries.GetMercenaryToken(tokenDescription.Id);
                if (tokenEither.IsRight && tokenEither.AsRight.Amount > 0)
                {
                    interactable = true;
                }
            }
            _container.PlusButton.interactable = interactable;
            _container.MinusButton.interactable = interactable;
        }

        // PORTED_RVA: 0x52c6768
        private void ResetSelectedCount()
        {
            _selectedCount = 0;
            _container.ApplyTokenButton.interactable = false;
        }

        // PORTED_RVA: 0x52c5e44
        private void UpdateView()
        {
            if (_currentMercenary == null)
            {
                return;
            }
            UpdateCells();
            UpdateStartSelectData();
            ResetSelectedCount();
            UpdateSelectedCountView();
            UpdatePreviewBar();
        }

        // PORTED_RVA: 0x52c739c
        private void UpdateCells()
        {
            if (_currentMercenary == null)
            {
                return;
            }
            var tokens = global::System.Linq.Enumerable.ToList(_manager.Player.NewMercenaries.GetAllPossibleTokensByMercenary(_currentMercenary));
            foreach (var tokenDesc in tokens)
            {
                var cell = global::UnityEngine.Object.Instantiate(_resourceViewPrefab, _container.TokenContainer);
                cell.Init(_manager, tokenDesc, _tokenSelection);
                _cells.Add(cell);
            }
        }

        // PORTED_RVA: 0x52c763c
        private void UpdateStartSelectData()
        {
            if (_cells.Count < 1)
            {
                _maxCountToSelect = 0;
                return;
            }
            var (tokenDesc, cell) = GetFirstSelectedTokenDescription();
            _tokenSelection.Item = tokenDesc;
            cell.UpdateSelected();
            UpdateMaxCount(tokenDesc);
            ResetSelectedCount();
        }

        // PORTED_RVA: 0x52c770c
        private global::System.ValueTuple<global::Models.Model.Mercenaries.Token.MercenaryTokenDescription, global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemController> GetFirstSelectedTokenDescription()
        {
            global::Models.Model.Mercenaries.Token.MercenaryTokenDescription bestDesc = null;
            global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemController bestCell = null;
            int bestTotalExp = 0;
            foreach (var cell in _cells)
            {
                var tokenEither = _manager.Player.NewMercenaries.GetMercenaryToken(cell.SyncTokenDescription.Id);
                int amount = tokenEither.IsRight ? (int)tokenEither.AsRight.Amount : 0;
                int totalExp = cell.SyncTokenDescription.ExperienceAmount * amount;
                if (bestTotalExp <= totalExp)
                {
                    bestDesc = cell.SyncTokenDescription;
                    bestCell = cell;
                    bestTotalExp = totalExp;
                }
            }
            return (bestDesc, bestCell);
        }

        // PORTED_RVA: 0x52c6a14
        private void SetVisibleCells(bool value)
        {
            foreach (var cell in _cells)
            {
                cell.SetVisible(value);
            }
        }

        // PORTED_RVA: 0x52c7ad0
        private void ClearCells()
        {
            foreach (var cell in _cells)
            {
                cell.Dispose();
                global::UnityEngine.Object.Destroy(cell.gameObject);
            }
            _cells.Clear();
        }

        // PORTED_RVA: 0x52c7c84
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _dialogStateSelection.Selected -= OnStateSelected;
            _tokenSelection.Selected -= OnTokenSelected;
            _manager.Player.NewMercenaries.CollectionUpdated -= OnMercenariesUpdated;
            _container.PlusButton.OnClick.RemoveListener(OnPlusButtonClickHandler);
            _container.PlusButton.OnHold.RemoveListener(OnPlusButtonHoldHandler);
            _container.MinusButton.OnClick.RemoveListener(OnMinusButtonClickHandler);
            _container.MinusButton.OnHold.RemoveListener(OnMinusButtonHoldHandler);
            _container.ApplyTokenButton.onClick.RemoveListener(OnApplyButtonClickHandler);
            ClearCells();
            _container.PlusButton.Dispose();
        }

        // PORTED_RVA: 0x52c800c
        public MercenaryLevelUpController() { }
    }
}
