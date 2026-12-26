// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PathToLocationPointOfInterestLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PathToLocationPointOfInterestLocationAction : PathToPointOfInterestLocationAction
    {
        protected readonly int _obstacleMask;

        // PORTED_RVA: 0x4583f30
        public PathToLocationPointOfInterestLocationAction(PathToPointOfInterestLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _obstacleMask = LayerMask.GetMask(Description.RaycastLayers);
        }

        // PORTED_RVA: 0x4584034
        protected override Vector3[] GetPath()
        {
            CharacterModel character = (CharacterModel)_owner;
            ValueTuple<bool, Vector3> point = _context.LocationModel.GetPointOfInterest(Description.Point);
            if (!point.Item1)
            {
                return Array.Empty<Vector3>();
            }

            if (Description.RaycastMove)
            {
                return CalculatePathByRaycast(character.Position, point.Item2);
            }

            return CalculatePathByNavmesh(_context.LocationModel, character.Position, point.Item2);
        }

        // PORTED_RVA: 0x45841e0
        protected Vector3[] CalculatePathByRaycast(Vector3 sourcePosition, Vector3 targetPosition)
        {
            if (IsObstacleDirectlyToTargetExist(sourcePosition, targetPosition, 1f, _obstacleMask))
            {
                return Array.Empty<Vector3>();
            }

            return new[] { sourcePosition, targetPosition };
        }

        // PORTED_RVA: 0x4584340
        private bool IsObstacleDirectlyToTargetExist(Vector3 startPosition, Vector3 targetPosition, float height, int obstacleMask)
        {
            Vector3 origin = new Vector3(startPosition.x, height, startPosition.z);
            Vector3 end = new Vector3(targetPosition.x, height, targetPosition.z);
            Vector3 diff = end - origin;
            float distance = diff.magnitude;
            return Physics.Raycast(origin, diff.normalized, out _, distance, obstacleMask);
        }

        // PORTED_RVA: 0x4584320
        protected Vector3[] CalculatePathByNavmesh(LocationModel location, Vector3 sourcePosition, Vector3 targetPosition)
        {
            return location.FindPath(sourcePosition, targetPosition);
        }
    }
}
