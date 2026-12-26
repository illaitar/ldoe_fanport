// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapEventPointController
using Assets.Core.Factory;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.MapUI.Pointers;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Users;
using JetBrains.Annotations;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMapEventPointController : GlobalMapPointController
    {
        protected EventPoint3dController _model3D;

        protected readonly IGlobalMapEvent _eventModel;

        private GlobalMapEffectsController _effectsController;

        private CachedPointerController _eventPointer;

        private readonly GlobalMapEventPointContainer _eventLocationContainer;

        private bool _eventEndTsWasChanged;

        [CanBeNull]
        private IAmountObserver _customTimeAmountObserver;

        // PORTED_RVA: 0x4835728
        public IGlobalMapEvent EventModel => _eventModel;

        // PORTED_RVA: 0x4835730
        public override Transform RootTransform => _model3D.transform;

        // PORTED_RVA: 0x4835748
        public GlobalMapEventPointController(GameManager manager, GlobalMapUiController globalMapUiController, Player player, GlobalMapPlayerModelView playerModelView, GlobalMapLocationDescription locationDescription, GlobalMapEventPointContainer container)
            : base(manager, globalMapUiController, player, playerModelView, locationDescription, container)
        {
            _eventLocationContainer = container;
            _eventModel = player.GlobalMapMovement.Events[_locationViewDescription.Event];
        }

        // PORTED_RVA: 0x4835b38
        public override void Attach()
        {
            base.Attach();
            UpdateView();
            _eventModel.Paused += EventPaused;
            _eventModel.Resumed += EventResumed;
            _eventModel.TsChanged += EventEndTsChanged;
            _globalMapMovement.AutoPassingComplete += OnAutoPassingComplete;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            if (_locationViewDescription.IsCustomTimer)
            {
                IAmount amount = _manager.References.Amounts[_locationViewDescription.CustomTimeAmountId].Amount;
                _customTimeAmountObserver = FactoryManager.Factory.Build<IAmountObserver>(amount.Type, _manager.Player, amount);
                _customTimeAmountObserver.Changed += OnCustomTimeAmountObserverChanged;
                _customTimeAmountObserver.Attach();
            }
            _eventLocationContainer.SetLocationState(GlobalMapEventPointContainer.LocationState.Simple);
            Create3DModel();
            TryToInitEffects();
        }

        // PORTED_RVA: 0x4836be0
        private string ResolveEvent3dModel()
        {
            string encounterViewKey = _player.RegionalEncountersModelProvider.GetEncounterViewKey(_locationDescription.Id);
            GlobalMapLocationViewOverrideDescription viewOverride = _locationViewDescription.TryGetViewOverride(encounterViewKey);
            if (!string.IsNullOrEmpty(viewOverride?.Event3dModel))
            {
                return viewOverride.Event3dModel;
            }
            return _locationViewDescription.Event3dModel;
        }

        // PORTED_RVA: 0x4836d50
        private void OnCustomTimeAmountObserverChanged(IAmountObserver observer)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4836ad8
        public void SetLocationState(GlobalMapEventPointContainer.LocationState state)
        {
            _eventLocationContainer.SetLocationState(state);
        }

        // PORTED_RVA: 0x4836af0
        private void TryToInitEffects()
        {
            if (_model3D == null)
            {
                return;
            }
            _effectsController = new GlobalMapEffectsController(_manager, _locationViewDescription, RootTransform);
            _effectsController.Activate();
        }

        // PORTED_RVA: 0x4836d5c
        protected virtual void Create3DModel()
        {
            _model3D = _manager.CacheManager.Take<EventPoint3dController>(CacheType.Object, ResolveEvent3dModel());
            Vector2 position = _manager.Player.GlobalMapMovement.MapPoints.GetPosition(_manager.References, _locationDescription);
            _model3D.Init(_manager, new Vector3(position.x, 0f, position.y));
            _model3D.ColliderButton.OnClick += OnButtonClick;
            if (_locationDescription.ShowEventName)
            {
                SetNameText(_eventModel.Name);
            }
            else if (_player.OpponentNames.TryGetValue(_locationDescription.Id, out string opponentName))
            {
                SetNameText(opponentName);
            }
            if (!_eventModel.Description.IsPreset)
            {
                _eventPointer = _globalMapUiController.Container.MapPointersController.FollowTarget(RootTransform, "event_pointer");
            }
        }

        // PORTED_RVA: 0x48370e4
        private void SetNameText(string nameText)
        {
            if (_model3D is NamedEventPoint3DController namedEventPoint3DController)
            {
                namedEventPoint3DController.SetNameText(nameText);
            }
        }

        // PORTED_RVA: 0x4837170
        public override void SetMarkerActive(bool active)
        {
            base.SetMarkerActive(active);
            _model3D.SetMarkerActive(active);
        }

        // PORTED_RVA: 0x4837250
        protected virtual void UpdateView()
        {
            if (!_locationViewDescription.IsCustomTimer || _eventEndTsWasChanged)
            {
                double ts = _eventModel.Ts;
                if (!_eventModel.IsPaused && !_locationViewDescription.HideTimer && ts > _manager.TsNow.Now)
                {
                    _eventLocationContainer.SetDefaultViewState(true);
                    _eventLocationContainer.SetTimerActive(true);
                    _eventLocationContainer.SetTimer(ts, _manager.TsNow);
                    _eventLocationContainer.Follow(_followPosition);
                    return;
                }
            }
            else
            {
                double ts = _manager.References.Amounts[_locationViewDescription.CustomTimeAmountId].Amount.Generate(_player);
                if (!_locationViewDescription.HideTimer && ts > _manager.TsNow.Now)
                {
                    _eventLocationContainer.SetDefaultViewState(false);
                    _eventLocationContainer.SetTimerActive(true);
                    _eventLocationContainer.SetTimer(ts, _manager.TsNow);
                    _eventLocationContainer.Follow(_followPosition);
                    return;
                }
            }
            _eventLocationContainer.ClearTimer();
            _eventLocationContainer.SetTimerActive(false);
        }

        // PORTED_RVA: 0x4837690
        private void OnSecondsRateTick()
        {
            _eventLocationContainer.UpdateTsTimer(_manager.TsNow);
        }

        // PORTED_RVA: 0x48376c8
        private void EventEndTsChanged(IGlobalMapEvent eventModel)
        {
            _eventEndTsWasChanged = true;
            UpdateView();
        }

        // PORTED_RVA: 0x48376dc
        private void EventPaused(IGlobalMapEvent eventModel, GlobalMapLocationDescription mapLocation, double ts)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x48376e8
        private void EventResumed(IGlobalMapEvent eventModel, GlobalMapLocationDescription mapLocation)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x48376f4
        private void OnAutoPassingComplete()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4837700
        protected override void OnRequirementObserverCompleted(IRequirementObserver observer)
        {
            base.OnRequirementObserverCompleted(observer);
            UpdateView();
        }

        // PORTED_RVA: 0x48377fc
        protected override void OnRequirementObserverIncompleted(IRequirementObserver observer)
        {
            base.OnRequirementObserverIncompleted(observer);
            UpdateView();
        }

        // PORTED_RVA: 0x4837838
        public override void Detach()
        {
            base.Detach();
            if (_model3D != null)
            {
                _globalMapUiController.Container.MapPointersController.UnfollowTarget(_eventPointer);
                _model3D.ColliderButton.OnClick -= OnButtonClick;
                _model3D.Dispose();
            }
            _eventModel.Paused -= EventPaused;
            _eventModel.Resumed -= EventResumed;
            _eventModel.TsChanged -= EventEndTsChanged;
            _globalMapMovement.AutoPassingComplete -= OnAutoPassingComplete;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            if (_customTimeAmountObserver != null)
            {
                _customTimeAmountObserver.Changed -= OnCustomTimeAmountObserverChanged;
                _customTimeAmountObserver.Detach();
            }
            _effectsController?.Deactivate();
        }
    }
}
