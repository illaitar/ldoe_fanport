// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.PointOnBlackboardBoundsPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class PointOnBlackboardBoundsPointOfInterest : WrappedPointOfInterest
    {
        private readonly string _key;
        private readonly float _offsetFromEdge;

        // PORTED_RVA: 0x46b1308
        public PointOnBlackboardBoundsPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", string.Empty);
            _offsetFromEdge = descrNode.GetFloat("offset_from_edge", 0f);
        }

        // PORTED_RVA: 0x46b13cc
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            if (!owner.Blackboard.TryGetValue<IReadOnlyList<Bounds>>(_key, out var boundsList) || boundsList.Count == 0)
            {
                return Vector3.positiveInfinity;
            }

            Vector3 point = _point.Generate(player, location, owner, arguments);
            if (float.IsInfinity(point.x) || float.IsInfinity(point.y) || float.IsInfinity(point.z))
            {
                return point;
            }

            Bounds closestBounds = PointOfInterestHelper.GetClosestBounds(boundsList, point);
            Vector3 edgePoint = PointOfInterestHelper.GetClosestEdgePoint(closestBounds, point);
            Vector3 direction = new Vector3(closestBounds.center.x - edgePoint.x, 0f, closestBounds.center.z - edgePoint.z);
            if (direction.sqrMagnitude < Mathf.Epsilon)
            {
                direction = Vector3.forward;
            }

            direction = direction.normalized;
            return new Vector3(edgePoint.x + direction.x * _offsetFromEdge, edgePoint.y, edgePoint.z + direction.z * _offsetFromEdge);
        }
    }
}
