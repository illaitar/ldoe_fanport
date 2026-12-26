// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.PointsOfInterestsController
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class PointsOfInterestsController : global::Assets.Core.Any.BaseCoreController, global::Client.Models.Common.IUpdated
    {
        // PORTED_RVA: 0x4b685ac
        private static readonly global::UnityEngine.Color MajorSizeColor = Color.yellow;
        private static readonly global::UnityEngine.Color MinorSizeColor = Color.cyan;
        private readonly global::Assets.Core.Models.Users.Player _player;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController _locationController;
        private readonly global::System.Collections.Generic.HashSet<string> _alreadyIntersectedPointsOfInterests = new HashSet<string>();
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.MajorMinorPointOfInterestController> _majorMinorPointOfInterestControllers = new List<MajorMinorPointOfInterestController>();
        private bool _isHandlingAllowed;
        private string _lastExploredPointOfInterestId;

        // PORTED_RVA: 0x4b66f30
        // PORTED_RVA: 0x4b66fe0
        public event global::System.Action<global::Assets.Core.Models.Users.MajorMinorPointOfInterestModel> OnEnterPointOfInterest;

        // PORTED_RVA: 0x4b67090
        // PORTED_RVA: 0x4b67140
        public event global::System.Action<global::Assets.Core.Models.Users.MajorMinorPointOfInterestModel> OnExitPointOfInterest;

        public global::System.Collections.Generic.ICollection<string> AlreadyIntersectedPointsOfInterests
        {
            // PORTED_RVA: 0x4b671f0
            get => _alreadyIntersectedPointsOfInterests;
        }

        // PORTED_RVA: 0x4b671f8
        public PointsOfInterestsController(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            _player = locationController.LocationModel.Context.Player;
            _locationController = locationController;
        }

        // PORTED_RVA: 0x4b67318
        // PORTED_RVA: 0x4b6731c
        // PORTED_RVA: 0x4b68610
        // PORTED_RVA: 0x4b686f4
        protected override void OnActivate()
        {
            InitMajorMinorPointsOfInterests();

            void InitMajorMinorPointsOfInterests()
            {
                foreach (string pointOfInterestId in _locationController.LocationModel.ActiveMajorMinorPointsOfInterests.Keys)
                {
                    MajorMinorPointOfInterestDescription description = _player.PointOfInterestProvider.GetMajorMinorPointOfInterest(_locationController.LocationModel, pointOfInterestId);
                    if (description == null)
                    {
                        continue;
                    }

                    if (description.LocationScenarioSpawnRules
                        .SelectMany(rule => rule.Scenario.ScenarioIds())
                        .All(ruleId => !_locationController.LocationModel.ActiveScenarios.ContainsKey(ruleId)))
                    {
                        continue;
                    }

                    MajorMinorPointOfInterestModel model = _locationController.LocationModel.ActiveMajorMinorPointsOfInterests[description.Id];
                    _majorMinorPointOfInterestControllers.Add(new MajorMinorPointOfInterestController(_locationController.Manager, model, _locationController.LocationModel));
                }
            }
        }

        // PORTED_RVA: 0x4b67760
        public void AllowHandling()
        {
            _isHandlingAllowed = true;
        }

        // PORTED_RVA: 0x4b6776c
        public void Update(double deltaTime)
        {
            if (!_isHandlingAllowed)
            {
                return;
            }

            HandleMajorMinorPointsOfInterests();
        }

        // PORTED_RVA: 0x4b67a2c
        public global::Assets.Core.Models.Location.MajorMinorPointOfInterestDescription GetPointOfInterestId(global::UnityEngine.Vector3 position)
        {
            foreach (MajorMinorPointOfInterestController controller in _majorMinorPointOfInterestControllers)
            {
                MajorMinorPointOfInterestModel model = _locationController.LocationModel.ActiveMajorMinorPointsOfInterests[controller.Id];
                Vector3 adjustedPosition = model.AdjustPosition(controller.Description.BoundingCircle.Origin);
                float radius = controller.Description.BoundingCircle.Radius;
                if ((position - adjustedPosition).sqrMagnitude < radius * radius)
                {
                    return controller.Description;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4b67c80
        // PORTED_RVA: 0x4b68798
        public global::System.Collections.Generic.List<global::Assets.Core.Models.Location.LocationSpawnScenarioRule> GetPointOfInterestsSpawnRules()
        {
            return _majorMinorPointOfInterestControllers
                .SelectMany(controller => controller.Description.LocationScenarioSpawnRules)
                .ToList();
        }

        // PORTED_RVA: 0x4b6777c
        private void HandleMajorMinorPointsOfInterests()
        {
            foreach (MajorMinorPointOfInterestController controller in _majorMinorPointOfInterestControllers)
            {
                MajorMinorPointOfInterestModel model = _locationController.LocationModel.ActiveMajorMinorPointsOfInterests[controller.Id];
                Vector3 adjustedPosition = model.AdjustPosition(controller.Description.BoundingCircle.Origin);
                float radius = controller.Description.BoundingCircle.Radius;
                Color _ = controller.Description.SizeType switch
                {
                    MajorMinorPointOfInterestDescription.Size.Major => MajorSizeColor,
                    MajorMinorPointOfInterestDescription.Size.Minor => MinorSizeColor,
                    _ => throw new ArgumentOutOfRangeException()
                };
                HandlePointOfInterestExploration(adjustedPosition, radius, model);
            }
        }

        // PORTED_RVA: 0x4b67da0
        private void HandlePointOfInterestExploration(global::UnityEngine.Vector3 pointOfInterestPosition, float pointOfInterestRadius, global::Assets.Core.Models.Users.MajorMinorPointOfInterestModel model)
        {
            if (HandleIntersectionWithPlayerCharacter(pointOfInterestPosition, pointOfInterestRadius, model) &&
                _lastExploredPointOfInterestId != model.Description.Id)
            {
                model.MarkAsExplored();
                _lastExploredPointOfInterestId = model.Description.Id;
            }
        }

        // PORTED_RVA: 0x4b67e14
        private bool HandleIntersectionWithPlayerCharacter(global::UnityEngine.Vector3 pointOfInterestPosition, float pointOfInterestRadius, global::Assets.Core.Models.Users.MajorMinorPointOfInterestModel pointOfInterestModel)
        {
            string id = pointOfInterestModel.Description.Id;
            bool alreadyIntersected = _alreadyIntersectedPointsOfInterests.Contains(id);
            bool inside = (_player.Character.Position - pointOfInterestPosition).sqrMagnitude < pointOfInterestRadius * pointOfInterestRadius;
            if (!alreadyIntersected && inside)
            {
                pointOfInterestModel.Description.EnterReward.Award(_player, _player.Context.Arguments);
                _alreadyIntersectedPointsOfInterests.Add(id);
                if (pointOfInterestModel.Description.Checkpoint)
                {
                    _locationController.LocationModel.SetCheckpointPointOfInterest(pointOfInterestModel);
                }
                OnEnterPointOfInterest?.Invoke(pointOfInterestModel);
            }
            else if (alreadyIntersected && !inside)
            {
                pointOfInterestModel.Description.ExitReward.Award(_player, _player.Context.Arguments);
                _alreadyIntersectedPointsOfInterests.Remove(id);
                OnExitPointOfInterest?.Invoke(pointOfInterestModel);
            }

            return !alreadyIntersected && inside;
        }

        // PORTED_RVA: 0x4b680fc
        private void HandleUltraMinorPointsOfInterests()
        {
            foreach (UltraMinorPointOfInterestModel model in _locationController.LocationModel.ActiveUltraMinorPointsOfInterests.Values)
            {
                UltraMinorPointOfInterestDescription description = _player.PointOfInterestProvider.GetUltraMinorPointOfInterest(_locationController.LocationModel, model.Description.Id);
                Color _ = model.BoundsColor;
                float rotationY = description.BoundingRect.Origin.y;
                Vector3 halfRight = Quaternion.Euler(0f, rotationY, 0f) * (Vector3.right * (description.BoundingRect.Width * 0.5f));
                Vector3 halfForward = Quaternion.Euler(0f, rotationY, 0f) * (Vector3.forward * (description.BoundingRect.Height * 0.5f));
            }
        }

        // PORTED_RVA: 0x4b6843c
        protected override void OnDeactivate()
        {
            foreach (MajorMinorPointOfInterestController controller in _majorMinorPointOfInterestControllers)
            {
                controller.Deactivate();
            }
            _majorMinorPointOfInterestControllers.Clear();
        }
    }
}
