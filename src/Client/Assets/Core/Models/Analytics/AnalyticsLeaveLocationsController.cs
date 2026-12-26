// PORTED_CLASS: Assets.Core.Models.Analytics.AnalyticsLeaveLocationsController
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.Analytics
{
    public class AnalyticsLeaveLocationsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private const string BikeTransportId = "motorcycle";

        // PORTED_RVA: 0x5f4695c
        public AnalyticsLeaveLocationsController(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5f4698c
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x5f46a9c
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x5f46990
        private void Attach()
        {
            _manager.Player.GlobalMapMovement.MoveStarted += OnMoveStarted;
            _manager.Player.GlobalMapMovement.ReturnedHome += OnReturnedToHome;
        }

        // PORTED_RVA: 0x5f46aa0
        private void Detach()
        {
            _manager.Player.GlobalMapMovement.MoveStarted -= OnMoveStarted;
            _manager.Player.GlobalMapMovement.ReturnedHome -= OnReturnedToHome;
        }

        // PORTED_RVA: 0x5f46bac
        private void OnMoveStarted(GlobalMapMovement globalMapMovement, double timeToEnd)
        {
            TryToSendBikeDragBoxId();
        }

        // PORTED_RVA: 0x5f47180
        private void OnReturnedToHome(GlobalMapMovement globalMapMovement, GlobalMapLocationDescription lastLocation)
        {
            TryToSendBikeDragBoxId();
        }

        // PORTED_RVA: 0x5f46bb0
        private void TryToSendBikeDragBoxId()
        {
            if (!_manager.References.Analytics.AggregatedAnalyticsLocations.Contains(_manager.Player.GlobalMapMovement.LastGlobalMapLocationDescription.Id))
            {
                return;
            }
            TransportModel transport = _manager.Player.Transport.GetGlobalMapTransport();
            if (transport == null || transport.TransportDescription.Id != BikeTransportId)
            {
                return;
            }
            foreach (IInventoryCell cell in transport.DragBoxInventories.Cells)
            {
                if (cell.Stack != null)
                {
                    _manager.AnalyticsManager.CustomTrack(true, true, "exploration_2", "event_drag_box_get", cell.Stack.Id, 1, GetPointOfInterestId());
                }
            }
        }

        // PORTED_RVA: 0x5f47184
        private string GetPointOfInterestId()
        {
            if (_manager.GameSceneManager.CurrentScene?.SceneController is BattleController battleController)
            {
                string poi = battleController.LocationController?.PointsOfInterestsController?.AlreadyIntersectedPointsOfInterests.FirstOrDefault();
                if (poi != null)
                {
                    return poi;
                }
            }
            return string.Empty;
        }
    }
}
