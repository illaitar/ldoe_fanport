// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.GoToLocationDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Game.Dialogs.GoToLocation.States;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.UI.Common.PriceView;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class GoToLocationDialog : AnimatedDialogController
    {
        [Space]
        [SerializeField]
        private GoToLocationDialogContainer _container;

        private GlobalMapLocationRequirementsDescription _globalMapLocationRequirements;
        private LocationRewardsController _locationRewardsController;
        private IGoToLocationViewState _currentLocationState;
        private Selection<MapPoint> _mapPointSelection;
        private MapPoint _mapPoint;
        private RegionalBossViewController _bossViewController;
        private RegionalEncountersViewController _encounterViewController;
        private SyncPriceButtonController _syncPriceButtonController;

        // PORTED_RVA: 0x5003728
        public override string DialogId => "go_to_location";

        // PORTED_RVA: 0x5003768
        public string CurrentMapPointId => _mapPoint?.Description?.Id ?? string.Empty;

        // PORTED_RVA: 0x50037cc
        protected override void OnInit()
        {
            base.OnInit();
            _globalMapLocationRequirements = new GlobalMapLocationRequirementsDescription(
                Manager.References.ContentViews["global_map_location_requirements"].ParamsNode);
            _locationRewardsController = new LocationRewardsController(Manager, _container.LocationRewardsContainer);
            _locationRewardsController.Activate();
            _container.EnergyController.Init(Manager);
            _container.FuelBarController.Init(Manager);
            _container.CurrencyController.Init(Manager, "auto_tokens", string.Empty,
                Manager.References.ContentViews["auto_tokens_shop_pack"].Name);
            _container.CurrencyController?.gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5003b18
        protected override async IAwaiter<Unit> OnWarmup()
        {
            Root.SetSafeActive(true);
            _locationRewardsController.WarmUp();
            await Task.Delay(10).ContinueInMainThread();
            Root.SetSafeActive(false);
            return Unit.unit;
        }

        // PORTED_RVA: 0x5003be0
        protected override GameObject GetRoot() => Root;

        // PORTED_RVA: 0x5003be8
        protected override void OnShow()
        {
            base.OnShow();
            _container.SetBackgroundRaycast(true);
            _mapPointSelection = GetParam<Selection<MapPoint>>("map_point_selection");
            _mapPoint = GetParam<MapPoint>("map_point");
            _bossViewController = new RegionalBossViewController(
                Manager,
                _mapPointSelection,
                _container.LocationBossEncounterContainer,
                _locationRewardsController);
            _encounterViewController = new RegionalEncountersViewController(
                Manager,
                _mapPointSelection,
                _container.LocationEncounterContainer,
                _locationRewardsController);
            _bossViewController.Activate();
            _encounterViewController.Activate();
            DrawCurrentPoint(_mapPoint.Description);
            Attach();
        }

        // PORTED_RVA: 0x5004338
        private SyncPriceButtonController TryCreateSyncPriceButtonController(GlobalMapLocationDescription mapLocationDescription)
        {
            _container.OrangeButtonPriceView.GameObject.SetSafeActive(false);
            _container.BlueButtonPriceView.GameObject.SetSafeActive(false);
            SyncPriceButtonDescription syncPriceButton = mapLocationDescription.SyncPriceButton;
            if (syncPriceButton == null)
            {
                return null;
            }
            PriceView priceView = syncPriceButton.ButtonColor switch
            {
                SyncPriceButtonDescription.Color.Blue => _container.BlueButtonPriceView,
                SyncPriceButtonDescription.Color.Orange => _container.OrangeButtonPriceView,
                _ => throw new ArgumentOutOfRangeException(),
            };
            SyncPriceButtonController controller = new SyncPriceButtonController(Manager, priceView, syncPriceButton);
            controller.Activate();
            return controller;
        }

        // PORTED_RVA: 0x5003f48
        private void DrawCurrentPoint(GlobalMapLocationDescription mapPointDescription)
        {
            GlobalMapViewDescription globalMapView = Manager.References.GlobalMapsView[Manager.Player.GlobalMapMovement.GlobalMapDescription.Id];
            GlobalMapLocationViewDescription locationView = globalMapView.Locations[mapPointDescription.Id];
            UpdateView(locationView, mapPointDescription);
            UpdateLocationState(mapPointDescription);
            Manager.AnalyticsManager.OpenGoToWindow(locationView.AnaliticsId);
            _locationRewardsController.DrawLocation(mapPointDescription);
        }

        // PORTED_RVA: 0x50040bc
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(CloseDialog);
            TouchController.OnSwipeStart += OnSwipe;
            TouchController.OnSwipe += OnSwipe;
            _currentLocationState.Closed += CloseDialog;
            _container.EnergyController.Attach();
            _mapPointSelection.Selected += OnMapPointSelected;
        }

        // PORTED_RVA: 0x5004f10
        protected override void OnShown()
        {
            base.OnShown();
            _currentLocationState.UpdateView();
        }

        // PORTED_RVA: 0x5004f4c
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(CloseDialog);
            TouchController.OnSwipeStart -= OnSwipe;
            TouchController.OnSwipe -= OnSwipe;
            _currentLocationState.Closed -= CloseDialog;
            _container.EnergyController.Detach();
            if (_mapPointSelection != null)
            {
                _mapPointSelection.Selected -= OnMapPointSelected;
            }
        }

        // PORTED_RVA: 0x50051e4
        private void OnMapPointSelected(Selection<MapPoint> self, MapPoint oldItem, MapPoint newItem)
        {
            if (newItem == null || _mapPoint == newItem)
            {
                return;
            }
            _mapPoint = newItem;
            DrawCurrentPoint(_mapPoint.Description);
        }

        // PORTED_RVA: 0x500524c
        private void OnSwipe(TouchControllerGesture gesture)
        {
            if (_container.IsBackGround(gesture))
            {
                CloseDialog();
            }
        }

        // PORTED_RVA: 0x5004480
        private void UpdateView(GlobalMapLocationViewDescription mapLocationViewDescription, GlobalMapLocationDescription mapPointDescription)
        {
            Manager.Player.OpponentNames.TryGetValue(mapLocationViewDescription.Id, out string opponentName);
            string encounterViewKey = Manager.Player.RegionalEncountersModelProvider.GetEncounterViewKey(mapPointDescription.Id);
            GlobalMapLocationViewOverrideDescription viewOverride = mapLocationViewDescription.TryGetViewOverride(encounterViewKey);
            List<string> threatIds;
            ILabel nameLabel;
            ILabel largeIconLabel;
            if (viewOverride == null)
            {
                threatIds = mapLocationViewDescription.Stats.Threat;
                nameLabel = mapLocationViewDescription.Name;
                largeIconLabel = mapLocationViewDescription.LargeIcon;
            }
            else
            {
                threatIds = viewOverride.Stats.Threat.Count > 0 ? viewOverride.Stats.Threat : mapLocationViewDescription.Stats.Threat;
                nameLabel = viewOverride.Name ?? mapLocationViewDescription.Name;
                largeIconLabel = viewOverride.LargeIcon ?? mapLocationViewDescription.LargeIcon;
            }
            ContentView[] threats = threatIds.Select(id => Manager.References.ContentViews[id]).ToArray();
            string defaultTitleTerm = nameLabel.GetLabel(Manager.Player, Manager.EntityContext.Arguments);
            string largeIconPath = largeIconLabel.GetLabel(Manager.Player, Manager.EntityContext.Arguments);
            _container.SetHeader(opponentName, defaultTitleTerm, Manager.LoadManager.GetSprite(largeIconPath));
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToCell.HasValue)
            {
                var ow = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance;
                _container.SetTitleOverride(ow.GetCellDisplayTitleRu(ow.PendingGoToCell.Value));
            }
            _container.SetWatchtowerAvailability(mapLocationViewDescription.IsWatchtower);
            _container.SetThreatLevel(threats, id => Manager.LoadManager.GetSprite(id));
            UpdateLocationEffects(mapLocationViewDescription);
            UpdateWarningInfo(mapLocationViewDescription, viewOverride);
            _container.EnergyController.UpdateView();
            _syncPriceButtonController?.Deactivate();
            _syncPriceButtonController = TryCreateSyncPriceButtonController(mapPointDescription);
        }

        // PORTED_RVA: 0x50055b0
        private void UpdateLocationEffects(GlobalMapLocationViewDescription locationViewDescription)
        {
            int count = locationViewDescription.LocationEffects.Count;
            bool hasEffects = false;
            for (int i = 0; i < count && i < _container.LocationEffectList.Count; i++)
            {
                GlobalMapLocationEffectDescription effect = locationViewDescription.LocationEffects[i];
                if (effect.Requirement.Check(Manager.Player, Manager.EntityContext.Arguments))
                {
                    Sprite icon = Manager.LoadManager.GetSprite(effect.EffectIcon);
                    double protection = effect.EffectProtectionValue.Generate(Manager.Player, Manager.EntityContext.Arguments);
                    _container.LocationEffectList[i].Draw(icon, protection);
                    hasEffects = true;
                }
            }
            _container.LocationEffectRoot.SetSafeActive(hasEffects);
        }

        // PORTED_RVA: 0x5005930
        private void UpdateWarningInfo(GlobalMapLocationViewDescription locationViewDescription, GlobalMapLocationViewOverrideDescription viewOverride)
        {
            if (viewOverride?.ShowWarningInfo ?? locationViewDescription.ShowWarningInfo)
            {
                _container.WarningInfoState.State = 1;
                _container.WarningInfoLocalize.Term = OverrideOrDefault(viewOverride?.WarningInfoTerm, locationViewDescription.WarningInfoTerm);
                string spritePath = OverrideOrDefault(viewOverride?.WarningInfoImage, locationViewDescription.WarningInfoImage);
                _container.WarningInfoImage.sprite = Manager.LoadManager.GetSprite(spritePath);
                return;
            }
            _container.WarningInfoState.State = 0;
        }

        // PORTED_RVA: 0x5005b68
        private static string OverrideOrDefault(string overrideValue, string defaultValue)
        {
            return string.IsNullOrEmpty(overrideValue) ? defaultValue : overrideValue;
        }

        // PORTED_RVA: 0x5005b94
        private void HideLocationEffects()
        {
            foreach (LocationEffectView effectView in _container.LocationEffectList)
            {
                effectView.Hide();
            }
        }

        // PORTED_RVA: 0x50048bc
        private void UpdateLocationState(GlobalMapLocationDescription mapPointDescription)
        {
            _currentLocationState.Closed -= CloseDialog;
            _currentLocationState.Deactivate();
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToCell.HasValue)
            {
                LocationRequirementDescription availReq = null;
                if (_globalMapLocationRequirements?.LocationRequirements != null)
                {
                    foreach (var kv in _globalMapLocationRequirements.LocationRequirements)
                    {
                        if (kv.Value != null && kv.Value.Type == "available")
                        {
                            availReq = kv.Value;
                            break;
                        }
                    }
                }
                _currentLocationState = new AvailableGoToState(Manager, _container, mapPointDescription, availReq);
                _currentLocationState.Activate();
                _currentLocationState.Closed += CloseDialog;
                return;
            }
            mapPointDescription.Requirements.Check(Manager.Player, null, out string requirementId);
            LocationRequirementDescription requirement = _globalMapLocationRequirements.LocationRequirements[requirementId];
            _currentLocationState = FactoryManager.Factory.Build<IGoToLocationViewState>(
                requirement.Type,
                Manager,
                _container,
                mapPointDescription,
                requirement);
            _currentLocationState.Activate();
            _currentLocationState.Closed += CloseDialog;
        }

        // PORTED_RVA: 0x5005ce4
        protected override void OnHide()
        {
            global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance?.ClearPendingGoToCell();
            base.OnHide();
            Detach();
            _syncPriceButtonController?.Deactivate();
            _syncPriceButtonController = null;
            _bossViewController?.Deactivate();
            _encounterViewController?.Deactivate();
            Manager.ModelView.TooltipModelView.HideTooltip();
            _currentLocationState.Deactivate();
            _container.SetBackgroundRaycast(false);
        }

        // PORTED_RVA: 0x5005de8
        protected override void OnHidden()
        {
            base.OnHidden();
            _bossViewController?.OnHidden();
            _encounterViewController?.OnHidden();
            Manager.ModelView.TooltipModelView.HideTooltip();
            HideLocationEffects();
        }

        // PORTED_RVA: 0x5005e40
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5005e48
        protected override void OnDispose()
        {
            base.OnDispose();
            Detach();
            _syncPriceButtonController?.Deactivate();
            _bossViewController?.Deactivate();
            _encounterViewController?.Deactivate();
            _currentLocationState.Deactivate();
            _locationRewardsController.Deactivate();
            _container.EnergyController.Dispose();
            _container.FuelBarController.Dispose();
            _container.CurrencyController.Dispose();
        }

        // PORTED_RVA: 0x5005f8c
        public GoToLocationDialog()
        {
            _currentLocationState = new EmptyGoToState();
        }
    }
}
