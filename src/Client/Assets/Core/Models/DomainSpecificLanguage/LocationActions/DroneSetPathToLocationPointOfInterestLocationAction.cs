// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DroneSetPathToLocationPointOfInterestLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DroneSetPathToLocationPointOfInterestLocationAction : PathToLocationPointOfInterestLocationAction
    {
        // PORTED_RVA: 0x4554ad8
        public DroneSetPathToLocationPointOfInterestLocationAction(PathToPointOfInterestLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4554ae0
        protected override Vector3[] GetPath()
        {
            Vector3 position = ((CharacterModel)_owner).Position;
            var (found, targetPosition) = _context.LocationModel.GetPointOfInterest(Description.Point);
            if (!found)
            {
                return Array.Empty<Vector3>();
            }
            var (success, path) = TryToGetPath(position, targetPosition);
            return success ? path : GetPathThroughPlayerPosition(position, targetPosition);
        }

        // PORTED_RVA: 0x4554c88
        private ValueTuple<bool, Vector3[]> TryToGetPath(Vector3 sourcePosition, Vector3 targetPosition)
        {
            Vector3[] raycastPath = CalculatePathByRaycast(sourcePosition, targetPosition);
            if (raycastPath.Length != 0)
            {
                return new ValueTuple<bool, Vector3[]>(true, raycastPath);
            }
            Vector3[] navmeshPath = CalculatePathByNavmesh(_context.LocationModel, sourcePosition, targetPosition);
            if (navmeshPath != null)
            {
                float pathDistance = CalculatePathDistance(navmeshPath);
                if (Mathf.Abs(pathDistance - Vector3.Distance(sourcePosition, targetPosition)) <= Description.NavmeshPathDistanceThreshold)
                {
                    return new ValueTuple<bool, Vector3[]>(true, navmeshPath);
                }
            }
            return new ValueTuple<bool, Vector3[]>(false, Array.Empty<Vector3>());
        }

        // PORTED_RVA: 0x45550a4
        private static float CalculatePathDistance(IReadOnlyList<Vector3> path)
        {
            float distance = 0f;
            for (int i = 0; i < path.Count - 1; i++)
            {
                distance += Vector3.Distance(path[i], path[i + 1]);
            }
            return distance;
        }

        // PORTED_RVA: 0x4554eb8
        private Vector3[] GetPathThroughPlayerPosition(Vector3 sourcePosition, Vector3 targetPosition)
        {
            List<Vector3> result = new List<Vector3>();
            Vector3 playerPosition = _context.Player.Character.Position;
            var (ok1, path1) = TryToGetPath(sourcePosition, playerPosition);
            if (ok1)
            {
                result.AddRange(path1);
                var (ok2, path2) = TryToGetPath(playerPosition, targetPosition);
                if (ok2)
                {
                    result.AddRange(path2);
                    return result.ToArray();
                }
            }
            return GetTeleportPath(sourcePosition, targetPosition);
        }

        // PORTED_RVA: 0x45552d4
        private Vector3[] GetTeleportPath(Vector3 sourcePosition, Vector3 targetPosition)
        {
            if (IsDifferentHeight(sourcePosition, targetPosition))
            {
                return GetStairsTeleportPath(sourcePosition, targetPosition);
            }
            float teleportHeight = Description.TeleportHeight;
            return new Vector3[]
            {
                sourcePosition,
                new Vector3(sourcePosition.x, teleportHeight, sourcePosition.z),
                new Vector3(targetPosition.x, teleportHeight, targetPosition.z),
                targetPosition
            };
        }

        // PORTED_RVA: 0x455547c
        private Vector3[] GetStairsTeleportPath(Vector3 sourcePosition, Vector3 targetPosition)
        {
            Vector3 startTop = new Vector3(sourcePosition.x, targetPosition.y, sourcePosition.z);
            Vector3 direction = (startTop - sourcePosition).normalized;
            float maxDistance = Vector3.Distance(sourcePosition, startTop);
            if (Physics.SphereCast(sourcePosition, Description.SphereCastRadius, direction, out RaycastHit _, maxDistance, _obstacleMask))
            {
                return new Vector3[]
                {
                    sourcePosition,
                    new Vector3(targetPosition.x, sourcePosition.y, targetPosition.z),
                    targetPosition
                };
            }
            return new Vector3[]
            {
                sourcePosition,
                startTop,
                targetPosition
            };
        }

        // PORTED_RVA: 0x4555418
        private bool IsDifferentHeight(Vector3 sourcePosition, Vector3 targetPosition)
        {
            return Mathf.Abs(sourcePosition.y - targetPosition.y) > Description.StairsTeleportHeightThreshold;
        }
    }
}
