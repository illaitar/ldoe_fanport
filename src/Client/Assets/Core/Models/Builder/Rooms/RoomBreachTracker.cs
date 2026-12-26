// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomBreachTracker
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public sealed class RoomBreachTracker
    {
        private readonly EntityContext _context;
        private readonly IBuilderModel _builderModel;
        private readonly LocationDescription _locationDescription;
        private readonly BuildingBrokenStateHandler _onWallBrokenStateChanged;
        private readonly List<IRoom> _rooms = new List<IRoom>();
        private readonly Dictionary<ValueTuple<int, int>, int> _roomIndexByCell = new Dictionary<ValueTuple<int, int>, int>();
        private readonly HashSet<int> _breachedRooms = new HashSet<int>();
        private readonly HashSet<IGradableBuilding> _observedWalls = new HashSet<IGradableBuilding>();
        private bool _isBuilt;
        private bool _isDetached;

        // PORTED_RVA: 0x5eb7b9c
        public IReadOnlyList<IRoom> Rooms
        {
            get
            {
                Build();
                return _rooms;
            }
        }

        // PORTED_RVA: 0x5eb7ebc
        public RoomBreachTracker(EntityContext context, IBuilderModel builderModel, LocationDescription locationDescription)
        {
            _context = context;
            _builderModel = builderModel;
            _locationDescription = locationDescription;
            _onWallBrokenStateChanged = OnWallBrokenStateChanged;
        }

        // PORTED_RVA: 0x5eb80d0
        public bool TryGetRoom(Vector3 worldPosition, out int roomIndex)
        {
            var coords = _locationDescription.RealPointToGrid(worldPosition);
            return TryGetRoomByCell(coords.X, coords.Z, out roomIndex);
        }

        // PORTED_RVA: 0x5eb8110
        public bool TryGetRoomByCell(int foundationX, int foundationY, out int roomIndex)
        {
            Build();
            return _roomIndexByCell.TryGetValue((foundationX, foundationY), out roomIndex);
        }

        // PORTED_RVA: 0x5eb81c4
        public bool IsBreached(int roomIndex)
        {
            return _breachedRooms.Contains(roomIndex);
        }

        // PORTED_RVA: 0x5eb821c
        public void Attach()
        {
            _isDetached = false;
        }

        // PORTED_RVA: 0x5eb8224
        public void Invalidate()
        {
            Unsubscribe();
            _rooms.Clear();
            _roomIndexByCell.Clear();
            _breachedRooms.Clear();
            _isBuilt = false;
        }

        // PORTED_RVA: 0x5eb84b4
        public void Detach()
        {
            Invalidate();
            _isDetached = true;
        }

        // PORTED_RVA: 0x5eb82e0
        private void Unsubscribe()
        {
            foreach (var wall in _observedWalls)
            {
                wall.BrokenStateChanged -= _onWallBrokenStateChanged;
            }

            _observedWalls.Clear();
        }

        // PORTED_RVA: 0x5eb7bb4
        private void Build()
        {
            if (_isBuilt || _isDetached || _builderModel == null)
            {
                return;
            }

            var foundationGrid = _builderModel.FoundationGrid;
            if (foundationGrid == null || foundationGrid.SizeX <= 0 || foundationGrid.SizeY <= 0)
            {
                return;
            }

            _isBuilt = true;
            var graph = new RoomGraph(_context, _builderModel, _locationDescription);
            _rooms.AddRange(graph.BuildRooms(false));
            for (int i = 0; i < _rooms.Count; i++)
            {
                IndexRoom(i, _rooms[i]);
            }
        }

        // PORTED_RVA: 0x5eb84d0
        private void IndexRoom(int roomIndex, IRoom room)
        {
            var nodes = room.RoomNodes;
            for (int i = 0; i < nodes.Count; i++)
            {
                var node = nodes[i];
                _roomIndexByCell[(node.Z, node.X)] = roomIndex;
            }

            foreach (var externalWall in room.ExternalWalls)
            {
                var builderWall = externalWall.BuilderWall;
                if (_observedWalls.Add(builderWall))
                {
                    builderWall.BrokenStateChanged += _onWallBrokenStateChanged;
                }
            }
        }

        // PORTED_RVA: 0x5eb8a7c
        private void OnWallBrokenStateChanged(IBuilding building, bool isBroken)
        {
            if (!isBroken)
            {
                return;
            }

            for (int i = 0; i < 2; i++)
            {
                var coords = _builderModel.WallToFoundationCoords(building.X, building.Y, i);
                if (_roomIndexByCell.TryGetValue(coords, out var roomIndex))
                {
                    _breachedRooms.Add(roomIndex);
                }
            }
        }
    }
}
