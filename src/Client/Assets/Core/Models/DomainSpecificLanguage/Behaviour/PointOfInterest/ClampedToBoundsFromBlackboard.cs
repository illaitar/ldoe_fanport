// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ClampedToBoundsFromBlackboard
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ClampedToBoundsFromBlackboard : WrappedPointOfInterest
    {
        private readonly string _key;
        private readonly float _offsetFromEdge;
        private readonly bool _clampYPosition;

        // PORTED_RVA: 0x46a72e8
        public ClampedToBoundsFromBlackboard(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", string.Empty);
            _offsetFromEdge = descrNode.GetFloat("offset_from_edge", 0f);
            _clampYPosition = descrNode.GetBool("clamp_y_position", false);
        }

        // PORTED_RVA: 0x46a73dc
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            if (!owner.Blackboard.TryGetValue<IReadOnlyList<Bounds>>(_key, out var boundsList) || boundsList.Count == 0)
            {
                return Vector3.positiveInfinity;
            }

            Vector3 point = _point.Generate(player, location, owner, arguments);
            if (float.IsInfinity(point.x) || float.IsInfinity(point.y) || float.IsInfinity(point.z))
            {
                return Vector3.positiveInfinity;
            }

            Bounds closestBounds = PointOfInterestHelper.GetClosestBounds(boundsList, point);
            Vector3 offset = Vector3.one * _offsetFromEdge;
            Vector3 min = closestBounds.min - offset;
            Vector3 max = closestBounds.max + offset;
            min = Vector3.Min(min, max);
            max = Vector3.Max(min, max);

            return new Vector3(
                Mathf.Clamp(point.x, min.x, max.x),
                _clampYPosition ? Mathf.Clamp(point.y, min.y, max.y) : point.y,
                Mathf.Clamp(point.z, min.z, max.z));
        }
    }
}
