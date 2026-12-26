// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorLogicController
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using I2.Loc;
using Extensions;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public class ExtractorLogicController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly LocationObjectModel _locationObject;
        private readonly ExtractorDialogDescription _dialogDescription;
        private readonly Selection<ExtractorDifficultyDescription> _difficultyPreviewSelection;
        private readonly Selection<ExtractorDifficultyDescription> _difficultyCurrentSelection;
        private readonly ExtractorDialogContainer _container;
        private readonly Action _onStartAction;
        private readonly LocationSbyteObjectComponentDescription _refreshAttemptsComponent;
        private readonly LocationIntObjectComponentDescription _startCountComponent;
        private readonly LocationSbyteObjectComponentDescription _extractingStateComponent;
        private readonly LocationSbyteObjectComponentDescription _extractingDifficultyComponent;
        private readonly LocationIntObjectComponentDescription _workTimeComponent;
        private readonly DataItem<int> _cooldownComponentResource;
        private readonly DataItem<sbyte> _refreshAttemptsComponentResource;
        private readonly LocationModel _currentLocation;
        private readonly StaticResource _upgradeLevelPlayerResource;
        private TimerViewController _timer;
        private readonly double _locationCooldownResourceValue;
        private const string RefreshAttemptsComponentKey = "refresh_attempts";
        private const string StartCountComponentKey = "start_count";
        private const string ExtractingStateComponentKey = "extracting_state";
        private const string ExtractingDifficultyComponentKey = "extracting_difficulty";
        private const string WorkTimeComponentKey = "work_time";

        // PORTED_RVA: 0x517dfa4
        public ExtractorLogicController(
            GameManager manager,
            LocationObjectModel locationObject,
            ExtractorDialogDescription dialogDescription,
            Selection<ExtractorDifficultyDescription> difficultyPreviewSelection,
            Selection<ExtractorDifficultyDescription> difficultyCurrentSelection,
            ExtractorDialogContainer container,
            Action onStartAction)
        {
            _manager = manager;
            _locationObject = locationObject;
            _dialogDescription = dialogDescription;
            _difficultyPreviewSelection = difficultyPreviewSelection;
            _difficultyCurrentSelection = difficultyCurrentSelection;
            _container = container;
            _onStartAction = onStartAction;
            _currentLocation = _manager.LocationsManager.Current;
            _upgradeLevelPlayerResource = _manager.Player.Resources.Get<StaticResource>(_dialogDescription.UpgradeLevelPlayerResource);
            _refreshAttemptsComponent = _locationObject.Description.Components.Get<LocationSbyteObjectComponentDescription>(RefreshAttemptsComponentKey);
            _startCountComponent = _locationObject.Description.Components.Get<LocationIntObjectComponentDescription>(StartCountComponentKey);
            _extractingStateComponent = _locationObject.Description.Components.Get<LocationSbyteObjectComponentDescription>(ExtractingStateComponentKey);
            _extractingDifficultyComponent = _locationObject.Description.Components.Get<LocationSbyteObjectComponentDescription>(ExtractingDifficultyComponentKey);
            _workTimeComponent = _locationObject.Description.Components.Get<LocationIntObjectComponentDescription>(WorkTimeComponentKey);
            _cooldownComponentResource = _startCountComponent.GetLocationResource(_currentLocation, _locationObject);
            _refreshAttemptsComponentResource = _refreshAttemptsComponent.GetLocationResource(_currentLocation, _locationObject);

            GlobalMapLocationViewDescription locationView = _manager.References.GlobalMapsView[_manager.Player.GlobalMapMovement.GlobalMapDescription.Id]
                .Locations[_manager.Player.GlobalMapMovement.GlobalMapLocationDescription.Id];
            string cooldownResourceId = locationView.CooldownTimerResource;
            if (!string.IsNullOrEmpty(cooldownResourceId))
            {
                _locationCooldownResourceValue = _manager.Player.Resources.Get<IResource>(cooldownResourceId).GetAmount();
            }
        }

        // PORTED_RVA: 0x517fdac
        protected override void OnActivate()
        {
            UpdateRefreshCost();
            UpdateLimitsState();
            UpdateButtonsState();
            UpdateTips();
            UpdateLimits();
            InitTimer();
            _cooldownComponentResource.OnChange += OnCooldownResourceChanged;
            _refreshAttemptsComponentResource.OnChange += OnRefreshAttemptsChanged;
            _container.RefreshButton.onClick.AddListener(RefreshExtractorButtonClicked);
            _container.StartButton.onClick.AddListener(StartExtractor);
            _container.UpgradeButton.onClick.AddListener(UpgradeExtractor);
            _difficultyCurrentSelection.Selected += OnChangeDifficultyCurrentSelection;
            _difficultyPreviewSelection.Selected += OnChangeDifficultyPreviewSelection;
        }

        // PORTED_RVA: 0x5180928
        protected override void OnDeactivate()
        {
            _cooldownComponentResource.OnChange -= OnCooldownResourceChanged;
            _refreshAttemptsComponentResource.OnChange -= OnRefreshAttemptsChanged;
            _container.RefreshButton.onClick.RemoveListener(RefreshExtractorButtonClicked);
            _container.StartButton.onClick.RemoveListener(StartExtractor);
            _container.UpgradeButton.onClick.RemoveListener(UpgradeExtractor);
            _difficultyCurrentSelection.Selected -= OnChangeDifficultyCurrentSelection;
            _difficultyPreviewSelection.Selected -= OnChangeDifficultyPreviewSelection;
            DisposeTimer();
        }

        // PORTED_RVA: 0x5180750
        private void InitTimer()
        {
            if (!IsLocationCooldown())
            {
                return;
            }

            global::Assets.Core.UI.Common.TimerView.Timers.ITimer timer = new AmountTimer(_manager.Player, new SimpleAmount(_locationCooldownResourceValue));
            _timer = new TimerViewController(_manager, timer, _container.TimerView, new SimpleTimerViewFormatter());
            _timer.Activate();
            _timer.Finished += OnTimerFinished;
        }

        // PORTED_RVA: 0x5180c20
        private void DisposeTimer()
        {
            if (_timer == null)
            {
                return;
            }

            _timer.Finished -= OnTimerFinished;
            _timer.Deactivate();
        }

        // PORTED_RVA: 0x5180d8c
        private void OnTimerFinished()
        {
            UpdateButtonsState();
            UpdateTips();
        }

        // PORTED_RVA: 0x5180da4
        private void RefreshExtractorButtonClicked()
        {
            RefreshExtractor();
        }

        // PORTED_RVA: 0x51810d8
        private void OnConfirmRefresh(bool result, IActionDescription action)
        {
            if (!result)
            {
                return;
            }

            if (!action.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                return;
            }

            action.Make(_manager.Player, _manager.EntityContext.Arguments);
            int startCount = _startCountComponent.GetAmount(_currentLocation, _locationObject);
            _startCountComponent.SetAmount(_currentLocation, _locationObject, startCount + 1);
            sbyte refreshAttempts = _refreshAttemptsComponent.GetAmount(_currentLocation, _locationObject);
            _refreshAttemptsComponent.SetAmount(_currentLocation, _locationObject, (sbyte)(refreshAttempts - 1));

            if (action.Price is InventoryStacksPrice stacksPrice && stacksPrice.Stacks.Any())
            {
                int priceAmount = stacksPrice.Stacks.First().Value.GetValue();
                SendExtractorsTrack("refresh", priceAmount);
            }
        }

        // PORTED_RVA: 0x5180da8
        private void RefreshExtractor()
        {
            if (!IsRefreshAvailable())
            {
                return;
            }

            ActionStacksPayDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ActionStacksPayDialogController>("action_stacks_pay");
            IActionDescription action = _manager.References.Actions[_dialogDescription.RefreshExtractorActionId];
            bool checkRequirement = action.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            dialog.Setup(_manager.Player.Character, action, _dialogDescription.RefreshDialogContentViewId, checkRequirement);
            dialog.AddOnConfirm(result => OnConfirmRefresh(result, action));
            dialog.Show();
        }

        // PORTED_RVA: 0x518161c
        private void UpgradeExtractor()
        {
            ExtractorDifficultyDescription preview = _difficultyPreviewSelection.Item;
            if (preview == null || string.IsNullOrEmpty(preview.UpgradeAction))
            {
                return;
            }

            ExtractorDifficultyDescription difficultyToUpgrade = GetDifficultyToUpgrade();
            if (difficultyToUpgrade == null)
            {
                return;
            }

            ActionStacksPayDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ActionStacksPayDialogController>("action_stacks_pay");
            IActionDescription action = _manager.References.Actions[difficultyToUpgrade.UpgradeAction];
            bool checkRequirement = action.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            dialog.Setup(_manager.Player.Character, action, _dialogDescription.UpgradeDialogContentViewId, checkRequirement);
            dialog.AddOnConfirm(result => OnConfirmUpgradeClick(result, difficultyToUpgrade));
            dialog.Show();
        }

        // PORTED_RVA: 0x518048c
        private void UpdateTips()
        {
            int timerState;
            int tipsState;
            if (_difficultyPreviewSelection.Item != null && _upgradeLevelPlayerResource.GetAmount() < _difficultyPreviewSelection.Item.DifficultyLevel)
            {
                int currentLevel = (int)_upgradeLevelPlayerResource.GetAmount();
                timerState = 0;
                if (_difficultyPreviewSelection.Item.DifficultyLevel - currentLevel < 2)
                {
                    tipsState = currentLevel == 0 ? 1 : 3;
                }
                else
                {
                    tipsState = 2;
                }
            }
            else if (!IsExtractorStarted())
            {
                timerState = 0;
                tipsState = 0;
            }
            else if (!IsLocationCooldown())
            {
                timerState = 0;
                tipsState = 6;
            }
            else
            {
                timerState = 1;
                tipsState = IsRefreshAvailable() ? 5 : 4;
            }

            _container.TipsTimerState.State = timerState;
            _container.TipsState.State = tipsState;
        }

        // PORTED_RVA: 0x5180cc4
        private bool IsLocationCooldown()
        {
            return _manager.TsNow.Now < _locationCooldownResourceValue;
        }

        // PORTED_RVA: 0x5181988
        private ExtractorDifficultyDescription GetDifficultyToUpgrade()
        {
            int level = (int)_upgradeLevelPlayerResource.GetAmount();
            if (level >= _dialogDescription.Difficulties.Count - 1)
            {
                return null;
            }
            return _dialogDescription.Difficulties[level + 1];
        }

        // PORTED_RVA: 0x5181aa4
        private void StartExtractor()
        {
            ExtractorDifficultyDescription difficulty = _difficultyCurrentSelection.Item;
            if (difficulty == null)
            {
                return;
            }

            _manager.ProducerService.Manager.StartUnique(
                _dialogDescription.ProducerId,
                _manager.ProducerService.Scopes.ForLocation(_currentLocation),
                new ProducerStartArgs(new Dictionary<string, object> { { "extractor_difficulty", difficulty.DifficultyLevel } }));

            _extractingDifficultyComponent.SetAmount(_currentLocation, _locationObject, (sbyte)difficulty.DifficultyLevel);
            _workTimeComponent.SetAmount(_currentLocation, _locationObject, difficulty.WorkTime);
            _extractingStateComponent.SetAmount(_currentLocation, _locationObject, 1);
            _onStartAction?.Invoke();
        }

        // PORTED_RVA: 0x5181ce0
        private void OnConfirmUpgradeClick(bool result, ExtractorDifficultyDescription difficultyToUpgrade)
        {
            if (!result)
            {
                return;
            }

            if (!_manager.References.Actions.TryGetValue(difficultyToUpgrade.UpgradeAction, out IActionDescription action))
            {
                return;
            }

            if (!action.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                return;
            }

            action.Make(_manager.Player, _manager.EntityContext.Arguments);
            int startCount = _startCountComponent.GetAmount(_currentLocation, _locationObject);
            _startCountComponent.SetAmount(_currentLocation, _locationObject, startCount + 1);
            int level = difficultyToUpgrade.DifficultyLevel;
            SendExtractorsTrack("upgrade", level + 1, level + 1);
        }

        // PORTED_RVA: 0x5181f94
        private void OnChangeDifficultyCurrentSelection(
            Selection<ExtractorDifficultyDescription> self,
            ExtractorDifficultyDescription oldItem,
            ExtractorDifficultyDescription newItem)
        {
            UpdateButtonsState();
            UpdateTips();
        }

        // PORTED_RVA: 0x5181fac
        private void OnChangeDifficultyPreviewSelection(
            Selection<ExtractorDifficultyDescription> self,
            ExtractorDifficultyDescription oldItem,
            ExtractorDifficultyDescription newItem)
        {
            UpdateButtonsState();
            UpdateTips();
        }

        // PORTED_RVA: 0x5181598
        private bool IsRefreshAvailable()
        {
            return _refreshAttemptsComponent.Amount < 0 || _refreshAttemptsComponent.GetAmount(_currentLocation, _locationObject) > 0;
        }

        // PORTED_RVA: 0x5181a40
        private bool IsExtractorStarted()
        {
            return _startCountComponent.GetAmount(_currentLocation, _locationObject) <= 0;
        }

        // PORTED_RVA: 0x5181fc4
        private void OnCooldownResourceChanged(int arg1, int arg2)
        {
            UpdateButtonsState();
            UpdateTips();
        }

        // PORTED_RVA: 0x518037c
        private void UpdateButtonsState()
        {
            int lockState;
            int buttonsState;
            if (_difficultyPreviewSelection.Item != null && _upgradeLevelPlayerResource.GetAmount() < _difficultyPreviewSelection.Item.DifficultyLevel)
            {
                lockState = 0;
                buttonsState = 1;
            }
            else if (!IsExtractorStarted())
            {
                lockState = 0;
                buttonsState = 0;
            }
            else if (!IsLocationCooldown())
            {
                buttonsState = 3;
                lockState = 1;
            }
            else
            {
                lockState = 0;
                buttonsState = IsRefreshAvailable() ? 2 : 3;
            }

            _container.LockButtonsLabelState.State = lockState;
            _container.ButtonsState.State = buttonsState;
        }

        // PORTED_RVA: 0x5181fdc
        private void OnRefreshAttemptsChanged(sbyte arg1, sbyte arg2)
        {
            UpdateLimits();
        }

        // PORTED_RVA: 0x5180314
        private void UpdateLimitsState()
        {
            _container.RefreshLimitsState.State = _refreshAttemptsComponent.Amount >= 0 ? 1 : 0;
        }

        // PORTED_RVA: 0x51800cc
        private void UpdateRefreshCost()
        {
            IActionDescription action = _manager.References.Actions[_dialogDescription.RefreshExtractorActionId];
            if (!(action.Price is InventoryStacksPrice stacksPrice) || !stacksPrice.Stacks.Any())
            {
                return;
            }

            KeyValuePair<string, IntPrivate> firstStack = stacksPrice.Stacks.First();
            string iconId = _manager.References.InventoryStackViews[firstStack.Key].Sprite;
            _container.RefreshCost.text = firstStack.Value.GetValue().ToString();
            _container.RefreshCostResourceIcon.sprite = _manager.LoadManager.GetSprite(iconId);
        }

        // PORTED_RVA: 0x5180600
        private void UpdateLimits()
        {
            string limitFormat = LocalizationManager.GetTermTranslation("furniture_extractor_limit");
            sbyte remaining = _refreshAttemptsComponent.GetAmount(_currentLocation, _locationObject);
            _container.RefreshLimitsText.text = string.Format(limitFormat, remaining, _refreshAttemptsComponent.Amount);
        }

        // PORTED_RVA: 0x518144c
        private void SendExtractorsTrack(string label, int value, int? extractorLevel = null)
        {
            int level = extractorLevel ?? GetCurrentExtractorLevel();
            string locationId = _manager.LocationsManager.GetCurrentLocationId();
            ExtractorLocationObjectDescription description = (ExtractorLocationObjectDescription)_locationObject.Description;
            _manager.AnalyticsManager.SendExtractorsTrack(
                label,
                GetExtractorId(),
                GetInterestPointId(),
                value,
                level,
                locationId,
                description.AnalyticsCategory);
        }

        // PORTED_RVA: 0x5181fe0
        private string GetExtractorId()
        {
            return _locationObject.LocationObjectId;
        }

        // PORTED_RVA: 0x5181ff8
        private string GetInterestPointId()
        {
            return _manager.AnalyticsManager.GetPointOfInterestId(_locationObject);
        }

        // PORTED_RVA: 0x5182024
        private int GetCurrentExtractorLevel()
        {
            return (int)_upgradeLevelPlayerResource.GetAmount() + 1;
        }
    }
}
