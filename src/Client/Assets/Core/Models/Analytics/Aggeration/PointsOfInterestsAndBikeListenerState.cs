// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.PointsOfInterestsAndBikeListenerState
using System.Linq;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Manager;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public class PointsOfInterestsAndBikeListenerState : ILocationAnalyticsAggregatorState
    {
        private readonly GameManager _manager;

        // PORTED_RVA: 0x5f51f18
        public PointsOfInterestsAndBikeListenerState(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5f51f48
        public void ArrivedToLocation()
        {
            Attach();
        }

        // PORTED_RVA: 0x5f52040
        public void LeftLocation()
        {
            Detach();
        }

        // PORTED_RVA: 0x5f51f4c
        private void Attach()
        {
            _manager.Player.GlobalMapMovement.LeftLocation += OnLocationLeft;
            _manager.GameSceneManager.OnSceneLoaded += OnSceneLoaded;
        }

        // PORTED_RVA: 0x5f52044
        private void Detach()
        {
            _manager.Player.GlobalMapMovement.LeftLocation -= OnLocationLeft;
            _manager.GameSceneManager.OnSceneLoaded -= OnSceneLoaded;
        }

        // PORTED_RVA: 0x5f52138
        private void OnSceneLoaded()
        {
            if (!(_manager.GameSceneManager.CurrentScene.SceneController is BattleController battleController))
            {
                return;
            }
            PointsOfInterestsController poiController = battleController.LocationController.PointsOfInterestsController;
            poiController.OnEnterPointOfInterest += EnterInPointOfInterest;
            poiController.OnExitPointOfInterest += ExitFromPointOfInterest;
            foreach (string poi in poiController.AlreadyIntersectedPointsOfInterests)
            {
                _manager.AnalyticsManager.LocationsAnalyticsAggregatorController.EnterInPointOfInterest(poi);
            }
            SetLocationBikeEquipmentId();
        }

        // PORTED_RVA: 0x5f52614
        private void SetLocationBikeEquipmentId()
        {
            _manager.AnalyticsManager.LocationsAnalyticsAggregatorController.SetBikeEquipId(string.Empty, GetTransportEquipId());
        }

        // PORTED_RVA: 0x5f529f8
        private void OnLocationLeft()
        {
            if (!(_manager.GameSceneManager.CurrentScene.SceneController is BattleController battleController))
            {
                return;
            }
            PointsOfInterestsController poiController = battleController.LocationController.PointsOfInterestsController;
            foreach (string poi in poiController.AlreadyIntersectedPointsOfInterests.ToArray())
            {
                _manager.AnalyticsManager.LocationsAnalyticsAggregatorController.ExitFromPointOfInterest(poi);
            }
            poiController.OnEnterPointOfInterest -= EnterInPointOfInterest;
            poiController.OnExitPointOfInterest -= ExitFromPointOfInterest;
        }

        // PORTED_RVA: 0x5f52cac
        private void EnterInPointOfInterest(MajorMinorPointOfInterestModel pointOfInterestModel)
        {
            _manager.AnalyticsManager.LocationsAnalyticsAggregatorController.EnterInPointOfInterest(pointOfInterestModel.Description.Id);
            _manager.AnalyticsManager.LocationsAnalyticsAggregatorController.SetBikeEquipId(pointOfInterestModel.Description.Id, GetTransportEquipId());
        }

        // PORTED_RVA: 0x5f52d30
        private void ExitFromPointOfInterest(MajorMinorPointOfInterestModel pointOfInterestModel)
        {
            _manager.AnalyticsManager.LocationsAnalyticsAggregatorController.ExitFromPointOfInterest(pointOfInterestModel.Description.Id);
        }

        // PORTED_RVA: 0x5f52d68
        public void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x5f52668
        private string GetTransportEquipId()
        {
            TransportModel transport = _manager.Player.Transport.GetGlobalMapTransport();
            if (transport == null)
            {
                transport = _manager.Player.Character.Transport;
                if (transport == null)
                {
                    return "empty";
                }
            }
            string[] ids = transport.ModuleBox.Cells
                .Where(cell => cell.Stack != null)
                .Select(cell => cell.Stack.Id)
                .Distinct()
                .ToArray();
            if (ids.Length == 0)
            {
                return "empty";
            }
            return string.Join(",", ids);
        }
    }
}
