// PORTED_CLASS: Location.GeneratorController.ZoneSpawnPlacer
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location;
using Assets.LocationGenerator;
using RoadGenerator;
using UnityEngine;
using UnityEngine.Pool;

namespace Location.GeneratorController
{
    public sealed class ZoneSpawnPlacer
    {
        private readonly struct AcceptedSpawnPoint
        {
            public readonly Vector3 Position;
            public readonly int SubSeed;

            // PORTED_RVA: 0x558f134
            public AcceptedSpawnPoint(Vector3 position, int subSeed)
            {
                Position = position;
                SubSeed = subSeed;
            }
        }

        private const float SameTypeExclusionFactor = 1f;
        private readonly int _seed;
        private readonly IList<PlacementZoneDescription> _placementZones;
        private readonly Vector2Int _locationSize;
        private readonly Vector2Int _ceilLocationSize;
        private readonly Vector2Int _minBound;
        private readonly Vector2Int _maxBound;
        private readonly List<BoundingCircle> _circles;
        private readonly List<BoundingRect> _rects;
        private readonly Func<int, PlacementZoneDescription, byte, bool> _isValidSpawnPoint;
        private readonly Func<Vector3, int, Vector3> _getSpawnPosition;

        // PORTED_RVA: 0x558e4c4
        public ZoneSpawnPlacer(int seed, IList<PlacementZoneDescription> placementZones, Vector2Int locationSize, Vector2Int ceilLocationSize, Vector2Int minBound, Vector2Int maxBound, List<BoundingCircle> circles, List<BoundingRect> rects, Func<int, PlacementZoneDescription, byte, bool> isValidSpawnPoint, Func<Vector3, int, Vector3> getSpawnPosition)
        {
            _seed = seed;
            _placementZones = placementZones;
            _locationSize = locationSize;
            _ceilLocationSize = ceilLocationSize;
            _minBound = minBound;
            _maxBound = maxBound;
            _circles = circles;
            _rects = rects;
            _isValidSpawnPoint = isValidSpawnPoint;
            _getSpawnPosition = getSpawnPosition;
        }

        // PORTED_RVA: 0x558e580
        public void AppendZonePoints(LsdZoneType zoneType, byte[] orderMap, List<SpawnDataPoint> resultPoints)
        {
            for (int i = 0; i < _placementZones.Count; i++)
            {
                PlacementZoneDescription zone = _placementZones[i];
                if (zone.ZoneType == zoneType)
                {
                    IList<ZoneSpawnDescription> zoneSpawns = zone.ZoneSpawns;
                    if (zoneSpawns != null && zoneSpawns.Count > 0)
                    {
                        PlaceZone(zone, zoneSpawns, orderMap, resultPoints);
                    }
                }
            }
        }

        // PORTED_RVA: 0x558e788
        private void PlaceZone(PlacementZoneDescription zone, IList<ZoneSpawnDescription> zoneSpawns, byte[] orderMap, List<SpawnDataPoint> resultPoints)
        {
            List<Generator.ZoneSpawnData> spawnDataList = CollectionPool<List<Generator.ZoneSpawnData>, Generator.ZoneSpawnData>.Get();
            for (int i = 0; i < zoneSpawns.Count; i++)
            {
                ZoneSpawnDescription desc = zoneSpawns[i];
                spawnDataList.Add(new Generator.ZoneSpawnData(desc.Name, desc.Behaviour, desc.Weight));
            }
            List<Vector3> points = Generator.GeneratePointsInZone(zone.Points, _seed, zone.SubSeed, zone.Density, zone.DestroyFactor, zone.ShiftTolerance, zone.BorderFillingInset, zone.BorderFillingOffset);
            List<AcceptedSpawnPoint> acceptedPoints = CollectionPool<List<AcceptedSpawnPoint>, AcceptedSpawnPoint>.Get();
            int[] remainingByType = new int[spawnDataList.Count];
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 point = points[i];
                Vector2Int gridPos = Vector2Int.RoundToInt(new Vector2(point.x, point.z));
                gridPos.Clamp(_minBound, _maxBound);
                Vector2 pos2D = gridPos;
                int index1D = GetNearestIndex1D(pos2D, _locationSize, _ceilLocationSize);
                if (!BoundingCircle.IsInCircles(_circles, pos2D) && !BoundingRect.IsInRectangles(_rects, pos2D) && _isValidSpawnPoint(index1D, zone, orderMap[index1D]))
                {
                    int subSeed = zone.SubSeed * 12 + i * 33;
                    int typeIndex = Generator.ZoneSpawnData.GetIndex(spawnDataList, _seed, subSeed);
                    remainingByType[typeIndex]++;
                    Vector3 spawnPos = _getSpawnPosition(point, index1D);
                    acceptedPoints.Add(new AcceptedSpawnPoint(spawnPos, subSeed));
                }
            }
            float cellSize = (zone.Density > 0f) ? (SameTypeExclusionFactor / zone.Density) : SameTypeExclusionFactor;
            HashSet<long> occupiedTypeCells = CollectionPool<HashSet<long>, long>.Get();
            for (int i = 0; i < acceptedPoints.Count; i++)
            {
                AcceptedSpawnPoint accepted = acceptedPoints[i];
                int cellX = Mathf.FloorToInt(accepted.Position.x / cellSize);
                int cellZ = Mathf.FloorToInt(accepted.Position.z / cellSize);
                int typeIndex = ChooseSpreadType(remainingByType, occupiedTypeCells, cellX, cellZ, accepted.SubSeed);
                remainingByType[typeIndex]--;
                occupiedTypeCells.Add(PackTypeCell(cellX, cellZ, typeIndex));
                Generator.ZoneSpawnData spawnData = spawnDataList[typeIndex];
                resultPoints.Add(new SpawnDataPoint(zone.ZoneType, spawnData.Name, spawnData.Behaviour, accepted.Position));
            }
            CollectionPool<HashSet<long>, long>.Release(occupiedTypeCells);
            CollectionPool<List<AcceptedSpawnPoint>, AcceptedSpawnPoint>.Release(acceptedPoints);
            CollectionPool<List<Vector3>, Vector3>.Release(points);
            CollectionPool<List<Generator.ZoneSpawnData>, Generator.ZoneSpawnData>.Release(spawnDataList);
        }

        // PORTED_RVA: 0x558f144
        private static int ChooseSpreadType(int[] remainingByType, HashSet<long> occupiedTypeCells, int cellX, int cellZ, int salt)
        {
            long spreadTotal = 0;
            for (int i = 0; i < remainingByType.Length; i++)
            {
                if (remainingByType[i] > 0 && !HasSameTypeNeighbor(occupiedTypeCells, cellX, cellZ, i))
                {
                    spreadTotal += remainingByType[i];
                }
            }
            if (spreadTotal > 0)
            {
                long target = (long)(((ulong)spreadTotal * Mix(salt)) >> 32);
                long cumulative = 0;
                for (int i = 0; i < remainingByType.Length; i++)
                {
                    if (remainingByType[i] > 0 && !HasSameTypeNeighbor(occupiedTypeCells, cellX, cellZ, i))
                    {
                        cumulative += remainingByType[i];
                        if (target < cumulative)
                        {
                            return i;
                        }
                    }
                }
            }
            long fallbackTotal = 0;
            for (int i = 0; i < remainingByType.Length; i++)
            {
                fallbackTotal += remainingByType[i];
            }
            long fallbackTarget = (fallbackTotal > 0) ? (long)(((ulong)fallbackTotal * Mix(salt)) >> 32) : 0;
            long fallbackCumulative = 0;
            for (int i = 0; i < remainingByType.Length; i++)
            {
                if (remainingByType[i] > 0)
                {
                    fallbackCumulative += remainingByType[i];
                    if (fallbackTarget < fallbackCumulative)
                    {
                        return i;
                    }
                }
            }
            return 0;
        }

        // PORTED_RVA: 0x558f3b0
        private static bool HasSameTypeNeighbor(HashSet<long> occupiedTypeCells, int cellX, int cellZ, int typeIndex)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dz = -1; dz <= 1; dz++)
                {
                    if (occupiedTypeCells.Contains(PackTypeCell(cellX + dx, cellZ + dz, typeIndex)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x558f398
        private static long PackTypeCell(int cellX, int cellZ, int typeIndex)
        {
            return ((long)(cellX & 0xfffff) << 30) | ((long)(cellZ & 0xfffff) << 10) | (long)(typeIndex & 0x3ff);
        }

        // PORTED_RVA: 0x558f47c
        private static uint Mix(int value)
        {
            ulong x = (uint)value + 0x9e3779b97f4a7c15UL;
            x = (x ^ (x >> 30)) * 0xbf58476d1ce4e5b9UL;
            x = (x ^ (x >> 27)) * 0x94d049bb133111ebUL;
            x ^= x >> 31;
            return (uint)(x >> 32);
        }

        // PORTED_RVA: 0x558f0a8
        private static int GetNearestIndex1D(Vector2 position, Vector2 worldSize, Vector2Int gridSize)
        {
            return GetNearestIndex1D(new Vector2(position.x / worldSize.x, position.y / worldSize.y) + Vector2.one * 0.5f, gridSize);
        }

        // PORTED_RVA: 0x558f4d0
        private static int GetNearestIndex1D(Vector2 position, Vector2Int gridSize)
        {
            return Mathf.FloorToInt(position.x * gridSize.x) + Mathf.FloorToInt(position.y * gridSize.y) * gridSize.x;
        }
    }
}
