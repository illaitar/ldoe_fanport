// PORTED_CLASS: Assets.Core.Game.GlobalMap.CommingToHomeEventPointController
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.MapUI.Pointers;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Manager;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public abstract class CommingToHomeEventPointController : GlobalMapEventPointController
    {
        private MapFollowPointer _pointer;

        private readonly GlobalMapHordePointContainer _pointContainer;

        private FollowTransformTarget _followTarget;

        // PORTED_RVA: 0x482b4e0
        protected CommingToHomeEventPointController(GameManager manager, GlobalMapUiController globalMapUiController, Player player, GlobalMapPlayerModelView playerModelView, GlobalMapLocationDescription locationDescription, GlobalMapHordePointContainer pointContainer)
            : base(manager, globalMapUiController, player, playerModelView, locationDescription, pointContainer)
        {
            _pointContainer = pointContainer;
        }

        protected abstract MapFollowPointer GetPointer();

        // PORTED_RVA: 0x482b510
        public override void Attach()
        {
            base.Attach();
            _pointer = GetPointer();
            _followTarget = new FollowTransformTarget(_pointContainer.Point3d);
            _pointer.Follow(_followTarget);
            GlobalMapMovement globalMapMovement = _player.GlobalMapMovement;
            GlobalMapLocationDescription locationDescription = globalMapMovement.GlobalMapDescription.Locations[globalMapMovement.HomeLocationId];
            GlobalMapPointsModel mapPoints = globalMapMovement.MapPoints;
            Vector3 v3Position = mapPoints.GetV3Position(_manager.References, _locationDescription);
            Vector3 v3Position2 = mapPoints.GetV3Position(_manager.References, locationDescription);
            double num = _eventModel.Description.CalculateEventTime(_player, mapPoints.GetAssociatedPointId(_locationDescription));
            _pointContainer.StartMove(_manager.TsNow, v3Position, v3Position2, (float)num);
        }

        // PORTED_RVA: 0x482b7fc
        protected override void Create3DModel()
        {
        }

        // PORTED_RVA: 0x482b800
        public override void Detach()
        {
            base.Detach();
            _pointer.StopFollow();
            _followTarget.Dispose();
        }
    }
}
