// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.MovementsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public sealed class MovementsContainer : MonoBehaviour
    {
        [SerializeField]
        private RideMovementController _rideMovementController;

        [SerializeField]
        private RunMovementController _runMovementController;

        [SerializeField]
        private WalkMovementController _walkMovementController;

        [SerializeField]
        private AutoPassingMovementController _autoPassingMovementController;

        [SerializeField]
        private AutoPassingByAdsMovementController _autoPassingByAdsMovementController;

        // PORTED_RVA: 0x5017214
        public IEnumerable<MovementControllerBase> MovementControllers => GetMovementControllers();

        // PORTED_RVA: 0x5017298
        public IEnumerable<MovementControllerBase> AutoPassControllers => GetAutoPassControllers();

        // PORTED_RVA: 0x501731c
        public RideMovementController RideMovementController => _rideMovementController;

        // PORTED_RVA: 0x5017324
        public RunMovementController RunMovementController => _runMovementController;

        // PORTED_RVA: 0x501732c
        public WalkMovementController WalkMovementController => _walkMovementController;

        // PORTED_RVA: 0x5017218
        private IEnumerable<MovementControllerBase> GetMovementControllers()
        {
            yield return _rideMovementController;
            yield return _runMovementController;
            yield return _walkMovementController;
            yield return _autoPassingMovementController;
            yield return _autoPassingByAdsMovementController;
        }

        // PORTED_RVA: 0x501729c
        private IEnumerable<MovementControllerBase> GetAutoPassControllers()
        {
            yield return _autoPassingMovementController;
            yield return _autoPassingByAdsMovementController;
        }

        // PORTED_RVA: 0x5017334
        public MovementsContainer()
        {
        }
    }
}
