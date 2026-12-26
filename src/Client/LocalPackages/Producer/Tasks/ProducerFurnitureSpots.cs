// PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerFurnitureSpots
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Property;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using UnityEngine.AI;

namespace LocalPackages.Producer.Tasks
{
    internal static class ProducerFurnitureSpots
    {
        private const float SampleRadius = 1.5f;
        private const float MaxSpotDistance = 2.5f;
        private const float MaxUsePointOffset = 1.5f;

        // PORTED_RVA: 0x4626914
        public static void Collect(LocationModel location, IReadOnlyList<string> furniture, IReadOnlyList<string> objects, Vector3 around, float radius, List<FurnitureSpotCandidate> candidates)
        {
            candidates.Clear();
            if (location == null)
            {
                return;
            }

            if (location.BuilderModel != null)
            {
                CollectFurniture(location, furniture, around, radius, candidates);
            }

            CollectObjects(location, objects, around, radius, candidates);
            candidates.Sort((a, b) => a.Distance.CompareTo(b.Distance));
        }

        // PORTED_RVA: 0x4626ad4
        public static bool TryPickSpot(FurnitureSpotCandidate candidate, Vector3 around, float offset, out Vector3 spot)
        {
            spot = candidate.Center;
            Vector3 dir = Flat(around - candidate.Center);
            Vector3 target = candidate.UsePoint;
            if (dir.sqrMagnitude > ProducerAvatarMovement.DirectionEpsilon)
            {
                target += dir.normalized * offset;
            }

            if (NavMesh.SamplePosition(target, out NavMeshHit hit, SampleRadius, NavMesh.AllAreas))
            {
                float dx = hit.position.x - candidate.Center.x;
                float dz = hit.position.z - candidate.Center.z;
                if (Mathf.Sqrt(dx * dx + dz * dz) <= offset + MaxSpotDistance)
                {
                    spot = hit.position;
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4627d58
        public static bool IsPlaced(LocationModel location, IFurnitureBuilding furniture, Vector2Int cell)
        {
            if (location?.BuilderModel == null)
            {
                return false;
            }

            return location.BuilderModel.TryGetFurnitureModel(cell.x, cell.y, out IFurnitureBuilding model) && model == furniture;
        }

        // PORTED_RVA: 0x4627e3c
        private static FurnitureSpotCandidate FurnitureCandidate(LocationModel location, IFurnitureBuilding furniture, Vector3 around)
        {
            RectInt rect = furniture.FurnitureDescription.CalcNecessaryPlace(furniture.X, furniture.Y, furniture.RotationIndex);
            Vector3 zero = location.Description.GridPointToReal(0, 0);
            Vector3 one = location.Description.GridPointToReal(1, 1);

            int minX = Mathf.Min(rect.xMin, rect.xMax);
            int minY = Mathf.Min(rect.yMin, rect.yMax);
            int maxX = Mathf.Max(rect.xMin, rect.xMax);
            int maxY = Mathf.Max(rect.yMin, rect.yMax);

            Vector3 minReal = location.Description.GridPointToReal(minX, minY);
            Vector3 maxReal = location.Description.GridPointToReal(maxX - 1, maxY - 1);
            Vector3 center = (minReal + maxReal) * 0.5f;
            Vector3 usePoint = UsePoint(furniture, center);
            Vector3 halfExtents = new Vector3((Mathf.Abs(one.x - zero.x) + Mathf.Abs(maxReal.x - minReal.x)) * 0.5f, 0f, (Mathf.Abs(one.z - zero.z) + Mathf.Abs(maxReal.z - minReal.z)) * 0.5f);
            float dx = center.x - around.x;
            float dz = center.z - around.z;
            float distance = Mathf.Sqrt(dx * dx + dz * dz);
            return new FurnitureSpotCandidate(furniture, center, usePoint, halfExtents, new Vector2Int(minX, minY), distance);
        }

        // PORTED_RVA: 0x4626d8c
        private static void CollectFurniture(LocationModel location, IReadOnlyList<string> furnitureIds, Vector3 around, float radius, List<FurnitureSpotCandidate> candidates)
        {
            if (furnitureIds == null)
            {
                return;
            }

            foreach (string id in furnitureIds)
            {
                if (string.IsNullOrEmpty(id))
                {
                    continue;
                }

                foreach (IFurnitureBuilding furniture in location.BuilderModel.Furnitures.GetById(id))
                {
                    FurnitureSpotCandidate candidate = FurnitureCandidate(location, furniture, around);
                    if (candidate.Distance <= radius)
                    {
                        candidates.Add(candidate);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4627618
        private static void CollectObjects(LocationModel location, IReadOnlyList<string> objectIds, Vector3 around, float radius, List<FurnitureSpotCandidate> candidates)
        {
            if (objectIds == null)
            {
                return;
            }

            foreach (string id in objectIds)
            {
                foreach (LocationObjectModel obj in ProducerLocationQueries.ObjectsWithId(location, id))
                {
                    AddObject(obj, obj.Position, around, radius, candidates);
                }

                foreach (ResourceObjectModel resObj in location.ResourceObjects[id])
                {
                    AddObject(resObj, resObj.Position, around, radius, candidates);
                }
            }
        }

        // PORTED_RVA: 0x46284c0
        private static void AddObject(object target, Vector3 center, Vector3 around, float radius, List<FurnitureSpotCandidate> candidates)
        {
            float dx = center.x - around.x;
            float dz = center.z - around.z;
            float distance = Mathf.Sqrt(dx * dx + dz * dz);
            if (distance <= radius)
            {
                candidates.Add(new FurnitureSpotCandidate(target, center, center, Vector3.zero, Vector2Int.zero, distance));
            }
        }

        // PORTED_RVA: 0x46282e4
        private static Vector3 UsePoint(IFurnitureBuilding furniture, Vector3 center)
        {
            Vector3 pos = furniture.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            float dx = pos.x - center.x;
            float dz = pos.z - center.z;
            return Mathf.Sqrt(dx * dx + dz * dz) <= MaxUsePointOffset ? pos : center;
        }

        // PORTED_RVA: 0x4627d50
        public static Vector3 Flat(Vector3 vector)
        {
            return new Vector3(vector.x, 0f, vector.z);
        }
    }
}
