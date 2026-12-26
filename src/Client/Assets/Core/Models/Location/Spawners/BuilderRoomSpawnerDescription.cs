// PORTED_CLASS: Assets.Core.Models.Location.Spawners.BuilderRoomSpawnerDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Rooms;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location.Spawners
{
    public sealed class BuilderRoomSpawnerDescription : SpawnerDescription
    {
        private const string _roomCellKey = "room_cell";
        private const int _roomCellLength = 2;
        private const float _floorHeight = 0.2f;

        // PORTED_RVA: 0x5d1440c
        public bool IsRoomCellValid { get; }
        // PORTED_RVA: 0x5d14414
        public int RoomCellX { get; }
        // PORTED_RVA: 0x5d1441c
        public int RoomCellZ { get; }

        // PORTED_RVA: 0x5d148c4
        protected override bool JoinsSpawnerParty => true;

        // PORTED_RVA: 0x5d148cc
        protected override bool FiltersByNavMesh => false;

        // PORTED_RVA: 0x5d14424
        public BuilderRoomSpawnerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode, BuildAvatarsPools(id, descrNode))
        {
            List<int> roomCell = descrNode.GetIntList(_roomCellKey);
            if (roomCell.Count >= _roomCellLength)
            {
                IsRoomCellValid = true;
                RoomCellX = roomCell[0];
                RoomCellZ = roomCell[1];
            }
        }

        // PORTED_RVA: 0x5d148d4
        protected override void CollectPlaces(SpawnerContext context, System.Random random, List<Vector3> places)
        {
            if (IsRoomCellValid && RoomSpawnPoints.TryGetRoom(context.Rooms, RoomCellX, RoomCellZ, out IRoom room))
            {
                CollectScatteredCells(context, room, places);
            }
        }

        // PORTED_RVA: 0x5d14964
        private void CollectScatteredCells(SpawnerContext context, IRoom room, List<Vector3> places)
        {
            LocationDescription locationDescription = context.Location.Description;
            float cellSize = RoomSpawnPoints.GetCellSize(locationDescription);
            for (int i = 0; i < room.RoomNodes.Count; i++)
            {
                if (RoomSpawnPoints.TryGetCellCenter(room, i, locationDescription, cellSize, out Vector3 center))
                {
                    float unitRadius = SeedHash.Unit(Id, i + RoomSpawnPoints.ScatterRadiusSalt);
                    float unitAngle = SeedHash.Unit(Id, i + RoomSpawnPoints.ScatterAngleSalt);
                    Vector3 scattered = RoomSpawnPoints.Scatter(center, cellSize, unitRadius, unitAngle);
                    if (context.Location.CheckPointOnNavMesh(scattered))
                    {
                        places.Add(scattered + Vector3.up * _floorHeight);
                    }
                    else if (context.Location.CheckPointOnNavMesh(center))
                    {
                        places.Add(center + Vector3.up * _floorHeight);
                    }
                }
            }
        }
    }
}
