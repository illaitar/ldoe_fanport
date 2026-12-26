// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapStartRaidEventPointController
using System;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMapStartRaidEventPointController : GlobalMapEventPointController
    {
        private bool _isAttached;

        // PORTED_RVA: 0x483c2b0
        public GlobalMapStartRaidEventPointController(GameManager manager, GlobalMapUiController globalMapUiController, Player player, GlobalMapPlayerModelView playerModelView, GlobalMapLocationDescription locationDescription, GlobalMapEventPointContainer container)
            : base(manager, globalMapUiController, player, playerModelView, locationDescription, container)
        {
        }

        // PORTED_RVA: 0x483c2b4
        public override void Attach()
        {
            base.Attach();
            _isAttached = true;
        }

        // PORTED_RVA: 0x483c2d0
        protected override void Create3DModel()
        {
            base.Create3DModel();
            UpdateModel3DController();
        }

        // PORTED_RVA: 0x483ca18
        protected override void UpdateView()
        {
            base.UpdateView();
            if (_isAttached)
            {
                UpdateModel3DController();
            }
        }

        // PORTED_RVA: 0x483c2e8
        private void UpdateModel3DController()
        {
            if (_model3D == null)
            {
                return;
            }
            PresetGlobalMapEventDescription presetDescription = (PresetGlobalMapEventDescription)_eventModel.Description;
            StartRaidEventPoint3DController controller = (StartRaidEventPoint3DController)_model3D;
            bool hasDanger = _eventModel.MapLocation != null
                && _manager.LocationsManager.GlobalMap.LocationAlive(_eventModel.MapLocation.Id, _eventModel.Level)
                && _manager.LocationsManager.GlobalMap.GetOrCreateLocation(_manager.Player, _eventModel.MapLocation.Id, _eventModel.Level)
                    .Resources.Get<IResource>("danger_level").GetAmount() > 0.001f;
            bool timerStarted = !_eventModel.IsPaused
                || (_eventModel.IsPaused && Math.Abs(presetDescription.Time - _eventModel.PauseDeltaTime) > 1.0);
            controller.SetStarted(hasDanger && timerStarted);
        }
    }
}
