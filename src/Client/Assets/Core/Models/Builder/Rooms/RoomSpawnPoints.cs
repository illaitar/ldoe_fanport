// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomSpawnPoints
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public static class RoomSpawnPoints
    {
        public const float ScatterFraction = 0.25f;
        public const int ScatterRadiusSalt = 101;
        public const int ScatterAngleSalt = 100003;

        // PORTED_RVA: 0x5ebbc6c
        public static bool TryGetRoom(IReadOnlyList<IRoom> rooms, int cellX, int cellZ, out IRoom room)
        {
            room = null;
            if (rooms == null)
            {
                return false;
            }

            for (int i = 0; i < rooms.Count; i++)
            {
                var candidate = rooms[i];
                if (candidate.ContainsPosition(cellX, cellZ))
                {
                    room = candidate;
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5ebbe60
        public static bool TryGetCellCenter(IRoom room, int nodeIndex, LocationDescription locationDescription, float cellSize, out Vector3 center)
        {
            var node = room.RoomNodes[nodeIndex];
            bool hasFoundation = node.FoundationCellModel.Item != null;
            center = hasFoundation ? node.GetWorldPosition(locationDescription, cellSize) : Vector3.zero;
            return hasFoundation;
        }

        // PORTED_RVA: 0x5ebc028
        public static float GetCellSize(LocationDescription locationDescription)
        {
            return (int)Math.Round(locationDescription.ChunkScale / locationDescription.ChunkGridSize);
        }

        // PORTED_RVA: 0x5ebc11c
        public static Vector3 Scatter(Vector3 center, float cellSize, float unitRadius, float unitAngle)
        {
            float clampedRadius = Mathf.Clamp01(unitRadius);
            float radius = cellSize * ScatterFraction * Mathf.Sqrt(clampedRadius);
            float angle = unitAngle * 6.2831855f;
            float dx = Mathf.Cos(angle) * radius;
            float dz = Mathf.Sin(angle) * radius;
            return new Vector3(center.x + dx, center.y, center.z + dz);
        }
    }
}
