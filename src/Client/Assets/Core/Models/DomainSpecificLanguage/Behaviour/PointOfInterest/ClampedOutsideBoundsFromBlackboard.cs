// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ClampedOutsideBoundsFromBlackboard
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ClampedOutsideBoundsFromBlackboard : WrappedPointOfInterest
    {
        private readonly string _key;
        private readonly float _offsetFromEdge;
        private readonly bool _clampYPosition;

        // PORTED_RVA: 0x46a6b54
        public ClampedOutsideBoundsFromBlackboard(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", string.Empty);
            _offsetFromEdge = descrNode.GetFloat("offset_from_edge", 0f);
            _clampYPosition = descrNode.GetBool("clamp_y_position", false);
        }

        // PORTED_RVA: 0x46a6cfc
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

            for (int i = 0; i < boundsList.Count; i++)
            {
                Bounds expandedBounds = GetExpandedBounds(boundsList[i]);
                if (Contains(expandedBounds, point))
                {
                    return GetClosestOutsidePoint(expandedBounds, point);
                }
            }

            return point;
        }

        // PORTED_RVA: 0x46a7094
        private Bounds GetExpandedBounds(Bounds bounds)
        {
            Vector3 offset = Vector3.one * _offsetFromEdge;
            Vector3 min = bounds.min - offset;
            Vector3 max = bounds.max + offset;
            Bounds result = default;
            result.SetMinMax(Vector3.Min(min, max), Vector3.Max(min, max));
            return result;
        }

        // PORTED_RVA: 0x46a71b0
        private bool Contains(Bounds bounds, Vector3 point)
        {
            if (!_clampYPosition)
            {
                return point.x >= bounds.min.x && point.x <= bounds.max.x && point.z >= bounds.min.z && point.z <= bounds.max.z;
            }
            return bounds.Contains(point);
        }

        // PORTED_RVA: 0x46a7234
        private Vector3 GetClosestOutsidePoint(Bounds bounds, Vector3 point)
        {
            Vector3 result = point;
            float minDist = Math.Abs(point.x - bounds.min.x);
            result.x = bounds.min.x;

            float distMaxX = Math.Abs(bounds.max.x - point.x);
            if (distMaxX < minDist)
            {
                minDist = distMaxX;
                result.x = bounds.max.x;
            }

            if (_clampYPosition)
            {
                float distMinY = Math.Abs(point.y - bounds.min.y);
                if (distMinY < minDist)
                {
                    minDist = distMinY;
                    result = new Vector3(point.x, bounds.min.y, point.z);
                }

                float distMaxY = Math.Abs(bounds.max.y - point.y);
                if (distMaxY < minDist)
                {
                    minDist = distMaxY;
                    result = new Vector3(point.x, bounds.max.y, point.z);
                }
            }

            float distMinZ = Math.Abs(point.z - bounds.min.z);
            if (distMinZ < minDist)
            {
                minDist = distMinZ;
                result = new Vector3(point.x, point.y, bounds.min.z);
            }

            float distMaxZ = Math.Abs(bounds.max.z - point.z);
            if (distMaxZ < minDist)
            {
                result = new Vector3(point.x, point.y, bounds.max.z);
            }

            return result;
        }
    }
}
