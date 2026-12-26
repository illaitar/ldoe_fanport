// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapLocationPointController
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public sealed class GlobalMapLocationPointController : GlobalMapPointController
    {
        private readonly GlobalMapLocationPointContainer _locationContainer;

        private readonly GlobalMapEffectsController _effectsController;

        private readonly bool _isPlayer;

        private IResource _hordeEndDestroyTs;

        private FollowTransformTarget _followTarget;

        private TimerViewController _mapPointTimerController;

        // PORTED_RVA: 0x48381d8
        public override Transform RootTransform => _locationContainer.RootTransform;

        // PORTED_RVA: 0x48381f0
        public GlobalMapLocationPointController(GameManager manager, GlobalMapUiController globalMapUiController, Player player, GlobalMapPlayerModelView playerModelView, GlobalMapLocationDescription description, GlobalMapLocationPointContainer container)
            : base(manager, globalMapUiController, player, playerModelView, description, container)
        {
            _locationContainer = container;
            _isPlayer = _locationDescription.Id == _globalMapMovement.HomeLocationId;
            _effectsController = new GlobalMapEffectsController(_manager, _locationViewDescription, container.RootTransform);
        }

        // PORTED_RVA: 0x48382f8
        public override void Attach()
        {
            if (!_isPlayer)
            {
                _locationContainer.InitMapPoint(_globalMapUiController.Container.MainCanvas, _globalMapUiController.Container.MapCamera);
            }
            base.Attach();
            if (!_isPlayer)
            {
                string cooldownTimerResource = _manager.References.GlobalMapsView["0"].Locations[_locationDescription.Id].CooldownTimerResource;
                if (!string.IsNullOrEmpty(cooldownTimerResource))
                {
                    ResourceTimer timer = new ResourceTimer(_player, _player.Resources.Get<IResource>(cooldownTimerResource));
                    _mapPointTimerController = new TimerViewController(_manager, timer, _locationContainer.MapPointContainer.Timer, new SimpleTimerViewFormatter());
                    _mapPointTimerController.Activate();
                }
            }
            else
            {
                _followTarget = new FollowTransformTarget(_locationContainer.RootTransform);
                _globalMapUiController.Container.MapPointersController.Container.HomePointer.Follow(_followTarget);
                _hordeEndDestroyTs = _player.Resources.Get<IResource>("horde_end_destroy_ts");
                _hordeEndDestroyTs.AmountChanged += HordeEndDestroyTsOnAmountChanged;
                UpdateHordNotify();
            }
            _effectsController.Activate();
        }

        // PORTED_RVA: 0x48388d0
        protected override void ApplyRequirementsState(bool state)
        {
        }

        // PORTED_RVA: 0x48388d4
        private void HordeEndDestroyTsOnAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateHordNotify();
        }

        // PORTED_RVA: 0x4838818
        private void UpdateHordNotify()
        {
            _locationContainer.SetTimer(_hordeEndDestroyTs.GetAmount());
        }

        // PORTED_RVA: 0x48388d8
        public override void Detach()
        {
            base.Detach();
            if (_isPlayer)
            {
                _globalMapUiController.Container.MapPointersController.Container.HomePointer.StopFollow();
                _hordeEndDestroyTs.AmountChanged -= HordeEndDestroyTsOnAmountChanged;
            }
            _mapPointTimerController?.Deactivate();
            _locationContainer.ReleaseMapPoint();
            _followTarget?.Dispose();
            _effectsController.Deactivate();
        }
    }
}
