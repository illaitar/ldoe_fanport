// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationGrounding
using System;
using Assets.Core.Models.Location;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public static class LocationGrounding
    {
        private const float PlacementMaxRise = 0.3f;
        private const float FloorSupportRadius = 0.1f;
        private static readonly int GroundLayerMask;
        private static readonly global::UnityEngine.RaycastHit[] CachedHits;
        private static readonly global::UnityEngine.Vector3[] FloorSupportDirections;

        // PORTED_RVA: 0x4b62c00
        static LocationGrounding()
        {
            GroundLayerMask = 1 << LayerMask.NameToLayer("Ground");
            CachedHits = new RaycastHit[16];
            FloorSupportDirections = new Vector3[]
            {
                Vector3.forward,
                Vector3.back,
                Vector3.left,
                Vector3.right,
                new Vector3(1f, 0f, 1f).normalized,
                new Vector3(1f, 0f, -1f).normalized,
                new Vector3(-1f, 0f, 1f).normalized,
                new Vector3(-1f, 0f, -1f).normalized,
            };
        }

        // PORTED_RVA: 0x4b6213c
        public static global::UnityEngine.Vector3 TryPutOnTheGround(global::Assets.Core.Models.Location.LocationViewDescription viewDescription, global::UnityEngine.Vector3 position)
        {
            switch (viewDescription.Verticality)
            {
                case LocationViewDescription.VerticalityType.Flat:
                    return position;
                case LocationViewDescription.VerticalityType.SingleFloor:
                    return PutOnTheHighestGround(position);
                case LocationViewDescription.VerticalityType.MultiFloor:
                    return PutOnTheReachableGround(position);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        // PORTED_RVA: 0x4b62470
        public static global::UnityEngine.Vector3 TryPutOnTheGroundAfterStep(global::Assets.Core.Models.Location.LocationViewDescription viewDescription, global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 currentPosition, float maxRise)
        {
            if (viewDescription.Verticality == LocationViewDescription.VerticalityType.Flat)
            {
                return position;
            }
            if (viewDescription.Verticality != LocationViewDescription.VerticalityType.SingleFloor)
            {
                maxRise = Mathf.Min(maxRise, viewDescription.FloorGap);
            }
            return HoldFloor(position, currentPosition.y, maxRise);
        }

        // PORTED_RVA: 0x4b62250
        public static global::UnityEngine.Vector3 PutOnTheHighestGround(global::UnityEngine.Vector3 position)
        {
            ArraySegment<RaycastHit> hits = RaycastGroundSurfacesAt(position);
            Vector3 highest = Vector3.negativeInfinity;
            for (int i = 0; i < hits.Count; i++)
            {
                Vector3 point = hits[i].point;
                if (point.y > highest.y)
                {
                    highest = point;
                }
            }
            return hits.Count > 0 ? highest : position;
        }

        // PORTED_RVA: 0x4b623f0
        public static global::UnityEngine.Vector3 PutOnTheReachableGround(global::UnityEngine.Vector3 position)
        {
            return PutOnTheHighestGroundBelow(position, position.y + PlacementMaxRise);
        }

        // PORTED_RVA: 0x4b62794
        public static global::UnityEngine.Vector3 PutOnTheHighestGroundBelow(global::UnityEngine.Vector3 position, float ceiling)
        {
            ArraySegment<RaycastHit> hits = RaycastGroundSurfacesAt(position);
            if (hits.Count == 0)
            {
                return position;
            }
            Vector3? highestBelow = null;
            Vector3? lowestAbove = null;
            for (int i = 0; i < hits.Count; i++)
            {
                Vector3 point = hits[i].point;
                if (point.y <= ceiling)
                {
                    if (!highestBelow.HasValue || point.y > highestBelow.Value.y)
                    {
                        highestBelow = point;
                    }
                }
                else if (!lowestAbove.HasValue || point.y < lowestAbove.Value.y)
                {
                    lowestAbove = point;
                }
            }
            return highestBelow ?? lowestAbove.Value;
        }

        // PORTED_RVA: 0x4b62540
        private static global::UnityEngine.Vector3 HoldFloor(global::UnityEngine.Vector3 position, float currentHeight, float maxDrop)
        {
            float ceiling = currentHeight + maxDrop;
            float floorBottom = currentHeight - maxDrop;
            Vector3 grounded = PutOnTheHighestGroundBelow(position, ceiling);
            if (grounded.y <= floorBottom && HasFloorNearby(position, floorBottom, ceiling))
            {
                return new Vector3(position.x, currentHeight, position.z);
            }
            return grounded;
        }

        // PORTED_RVA: 0x4b62a14
        private static bool HasFloorNearby(global::UnityEngine.Vector3 position, float floorBottom, float ceiling)
        {
            for (int i = 0; i < FloorSupportDirections.Length; i++)
            {
                ArraySegment<RaycastHit> hits = RaycastGroundSurfacesAt(position + FloorSupportDirections[i] * FloorSupportRadius);
                for (int j = 0; j < hits.Count; j++)
                {
                    float y = hits[j].point.y;
                    if (y > floorBottom && y <= ceiling)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4b62640
        private static global::System.ArraySegment<global::UnityEngine.RaycastHit> RaycastGroundSurfacesAt(global::UnityEngine.Vector3 position)
        {
            int count = Physics.RaycastNonAlloc(new Vector3(position.x, 10f, position.z), Vector3.down, CachedHits, 20f, GroundLayerMask);
            return new ArraySegment<RaycastHit>(CachedHits, 0, count);
        }
    }
}
