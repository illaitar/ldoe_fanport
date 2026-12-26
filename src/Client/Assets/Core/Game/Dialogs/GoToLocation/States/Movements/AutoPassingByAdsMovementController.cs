// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.AutoPassingByAdsMovementController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.RegionalEncounters;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public sealed class AutoPassingByAdsMovementController : MovementControllerBase
    {
        [SerializeField]
        private AdsButtonContainer _adsButtonContainer;

        private IAutoPassingViewModel _modelView;
        private AdsButtonController _adsButtonController;
        private bool _canAuto;
        private const string AutoPassingAdUnit = "auto";

        // PORTED_RVA: 0x500f95c
        protected override void OnInit()
        {
            GlobalMapViewDescription mapView = Manager.References.GlobalMapsView[Manager.Player.GlobalMapMovement.GlobalMapDescription.Id];
            GlobalMapLocationViewDescription locationView = mapView.Locations[LocationDescription.Id];
            if (!locationView.CanAuto.Check(Manager.Player, Manager.EntityContext.Arguments))
            {
                SetMovementActive(false);
                _canAuto = false;
                return;
            }
            _adsButtonController = new AdsButtonController(Manager, _adsButtonContainer, AutoPassingAdUnit);
            _adsButtonController.Activate();
            _modelView = new RegionalEncountersAutoPassingViewModel(Manager.Player, LocationDescription.Id);
            _canAuto = _modelView.CheckAdsRequirement();
            SetMovementActive(_canAuto);
            if (!_canAuto)
            {
                return;
            }
            _modelView.UpdateAuto();
            UpdateView(true);
            Attach();
        }

        // PORTED_RVA: 0x50100d4
        private void Attach()
        {
            Movement.EventEnded += OnEventEnded;
        }

        // PORTED_RVA: 0x5010164
        private void OnEventEnded(IGlobalMapEvent @event, GlobalMapLocationDescription mapLocation)
        {
            if (mapLocation == LocationDescription)
            {
                UpdateView(true);
            }
        }

        // PORTED_RVA: 0x50101a8
        private void Detach()
        {
            Movement.EventEnded -= OnEventEnded;
        }

        // PORTED_RVA: 0x5010238
        private void StartAutopassing()
        {
            Manager.Player.GlobalMapMovement.SetLock(true);
        }

        // PORTED_RVA: 0x501026c
        private void CompleteAutopassing(bool success)
        {
            Manager.Player.GlobalMapMovement.SetLock(false);
            if (success)
            {
                Manager.Player.GlobalMapMovement.CallAutoPassingComplete();
            }
        }

        // PORTED_RVA: 0x50102e4
        protected override void OnSecondsRateTick()
        {
            UpdateView(true);
        }

        // PORTED_RVA: 0x50102f8
        protected override async void OnMoveClick()
        {
            if (!Movement.CheckMoveToPoint(LocationDescription))
            {
                return;
            }
            if (!IsMovementAvailable())
            {
                return;
            }
            Manager.SoundManager.PlaySound("sounds/interface/main_click");
            await AwardByAds();
            if (InitedController)
            {
                UpdateView(false);
                CallMovementStarted();
            }
        }

        // PORTED_RVA: 0x50103a0
        protected override bool IsMovementAvailable()
        {
            if (!_canAuto ||
                !_modelView.CheckAutoPassByAdsPossibleOnLocation() ||
                !_modelView.CheckAutoPassByAdsHasAttempts() ||
                !_modelView.CheckAdsAvailable())
            {
                return false;
            }
            return IsLocationEventVisible();
        }

        // PORTED_RVA: 0x5010688
        private async IAwaiter<Unit> AwardByAds()
        {
            string questResourceId = Manager.Player.SingleChallenges.Challenge.Quest?.ResourceId ?? string.Empty;
            StartAutopassing();
            bool success = await _modelView.MakeAutoPassByAdsAction("experience", questResourceId);
            CompleteAutopassing(success);
            return Unit.unit;
        }

        // PORTED_RVA: 0x500fd90
        private void UpdateView(bool allowTimer = true)
        {
            if (!_canAuto)
            {
                return;
            }
            if (_modelView.CheckAutoPassByAdsPossibleOnLocation())
            {
                bool hasAttempts = _modelView.CheckAutoPassByAdsHasAttempts();
                int remainingImpressions = Manager.ModelView.AdsModelView.GetRemainingImpressions(Manager.EntityContext, AutoPassingAdUnit).Item1;
                if (!hasAttempts && remainingImpressions > 0)
                {
                    _adsButtonController.SetInteractable(false);
                    _adsButtonController.SetTimer(allowTimer, (int)_modelView.GetAutoPassByAdsCooldownRemainingTime().TotalSeconds);
                    return;
                }
                if (_modelView.CheckAdsAvailable())
                {
                    if (!IsLocationEventVisible())
                    {
                        _adsButtonController.SetInteractable(false);
                        _adsButtonController.SetTimer(false, 0);
                    }
                    _adsButtonController.SetInteractable(true);
                    _adsButtonController.SetTimer(false, 0);
                    return;
                }
            }
            _adsButtonController.SetInteractable(false);
            _adsButtonController.SetTimer(false, 0);
        }

        // PORTED_RVA: 0x5010750
        public override void Dispose()
        {
            Detach();
            SetMovementActive(false);
            if (Movement.IsLocked)
            {
                Movement.SetLock(false);
            }
            base.Dispose();
            _adsButtonController?.Deactivate();
        }

        // PORTED_RVA: 0x50108f8
        public AutoPassingByAdsMovementController()
        {
        }
    }
}
