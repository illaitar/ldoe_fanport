// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.PointOfInterestHelper
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public static class PointOfInterestHelper
    {
        // PORTED_RVA: 0x46a7708
        public static Bounds GetClosestBounds(IReadOnlyList<Bounds> boundsList, Vector3 originalPoint)
        {
            Bounds best = boundsList[0];
            float minSqrDist = float.MaxValue;
            Vector3 flat = new Vector3(originalPoint.x, 0f, originalPoint.z);
            for (int i = 0; i < boundsList.Count; i++)
            {
                Bounds bounds = boundsList[i];
                Vector3 closest = bounds.ClosestPoint(flat);
                float sqrDist = (closest - flat).sqrMagnitude;
                if (sqrDist < minSqrDist)
                {
                    best = bounds;
                    minSqrDist = sqrDist;
                }
            }
            return best;
        }

        // PORTED_RVA: 0x46b1080
        public static Vector3 GetClosestEdgePoint(Bounds bounds, Vector3 originalPoint)
        {
            Vector3 flat = new Vector3(originalPoint.x, 0f, originalPoint.z);
            if (!bounds.Contains(flat))
            {
                return bounds.ClosestPoint(flat);
            }

            Vector3 result = flat;
            float minDist = Math.Abs(originalPoint.x - bounds.min.x);
            result.x = bounds.min.x;

            float distMaxX = Math.Abs(bounds.max.x - originalPoint.x);
            if (distMaxX < minDist)
            {
                minDist = distMaxX;
                result.x = bounds.max.x;
            }

            float distMinZ = Math.Abs(originalPoint.z - bounds.min.z);
            if (distMinZ < minDist)
            {
                minDist = distMinZ;
                result = new Vector3(originalPoint.x, 0f, bounds.min.z);
            }

            float distMaxZ = Math.Abs(bounds.max.z - originalPoint.z);
            if (distMaxZ < minDist)
            {
                result = new Vector3(originalPoint.x, 0f, bounds.max.z);
            }

            return result;
        }
    }
}
