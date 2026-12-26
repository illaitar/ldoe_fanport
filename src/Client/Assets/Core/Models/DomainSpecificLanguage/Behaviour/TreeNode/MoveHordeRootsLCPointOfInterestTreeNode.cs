// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.MoveHordeRootsLCPointOfInterestTreeNode
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class MoveHordeRootsLCPointOfInterestTreeNode : MoveToPointOfInterestTreeNodeBase<MoveHordeRootsLCPointOfInterestTreeNodeDescription>
    {
        // PORTED_RVA: 0x46977e0
        protected override Vector3[] FindPath(LocationModel location, CharacterModel behaviourOwner, Vector3 sourcePosition, Vector3 targetPosition)
        {
            HordeRootsLocationComponent component = location.GetLocationComponent<HordeRootsLocationComponent>(_description.HordeRootsComponentId);
            Tuple<RootPointDescription, List<HordeRoot>> nearestRoots = component.GetNearestRoots(new Vector2(sourcePosition.x, sourcePosition.z));
            HordeRoot selectedRoot = nearestRoots.Item2[UnityEngine.Random.Range(0, nearestRoots.Item2.Count)];
            List<RootPointDescription> nextPoints = selectedRoot.GetNextPoints(nearestRoots.Item1);
            List<Vector3> path = new List<Vector3>();
            Vector3 randomDir = (Quaternion.Euler(Vector3.up * UnityEngine.Random.Range(0, 360)) * Vector3.forward).normalized;
            foreach (RootPointDescription point in nextPoints)
            {
                path.Add(GetRandomPathPointInRadius(point, randomDir));
            }

            return path.ToArray();
        }

        // PORTED_RVA: 0x4697c60
        private Vector3 GetRandomPathPointInRadius(RootPointDescription rootPoint, Vector3 randomDirection)
        {
            int divider = UnityEngine.Random.Range(1, 4);
            Vector3 center = new Vector3(rootPoint.Point.x, 0f, rootPoint.Point.y);
            return center + randomDirection * (rootPoint.Radius / divider);
        }

        // PORTED_RVA: 0x4697cd4
        public MoveHordeRootsLCPointOfInterestTreeNode()
        {
        }
    }
}
