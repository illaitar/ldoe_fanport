// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.Room
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.RaidGraph;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Builder.Rooms
{
    public class Room : IRoom
    {
        private int _grade;
        private string _specialization;
        private readonly HashSet<IFurnitureBuilding> _furnitures = new HashSet<IFurnitureBuilding>();
        private readonly HashSet<IGradableBuilding> _foundations = new HashSet<IGradableBuilding>();
        private readonly HashSet<IGradableBuilding> _walls = new HashSet<IGradableBuilding>();
        private readonly HashSet<RoomWall> _externalWalls = new HashSet<RoomWall>();
        private readonly List<GridNode> _roomNodes;
        private readonly IBuilderModel _builderModel;
        private readonly EntityContext _context;
        private readonly Dictionary<ValueTuple<int, int>, RoomWall> _externalWallsByCoords;

        // PORTED_RVA: 0x5eb0b90
        // PORTED_RVA: 0x5eb0c40
        public event Action<IRoom> Changed;

        // PORTED_RVA: 0x5eb0cf0
        // PORTED_RVA: 0x5eb0cf8
        public bool WasBroken { get; private set; }

        // PORTED_RVA: 0x5eb0d00
        public IReadOnlyCollection<IFurnitureBuilding> Furnitures => _furnitures;

        // PORTED_RVA: 0x5eb0d08
        public IReadOnlyCollection<IGradableBuilding> Foundations => _foundations;

        // PORTED_RVA: 0x5eb0d10
        public IReadOnlyCollection<IGradableBuilding> Walls => _walls;

        // PORTED_RVA: 0x5eb0d18
        public IReadOnlyCollection<RoomWall> ExternalWalls => _externalWalls;

        // PORTED_RVA: 0x5eb0d20
        public IReadOnlyList<GridNode> RoomNodes => _roomNodes;

        // PORTED_RVA: 0x5eb0d28
        public Room(EntityContext context, IBuilderModel builderModel, RaidGrid grid, List<GridNode> roomNodes)
        {
            _context = context;
            _builderModel = builderModel;
            _roomNodes = roomNodes;

            foreach (var node in _roomNodes)
            {
                if (node.FoundationCellModel.Item != null)
                {
                    _foundations.Add(builderModel.Foundations[node.FoundationCellModel.Item.Index]);
                }

                var nodeWalls = node.GetWalls(grid, builderModel);
                _walls.UnionWith(nodeWalls);

                foreach (var neighbour in node.Neighbours)
                {
                    if (neighbour.Color != node.Color)
                    {
                        var neighbourWalls = neighbour.GetWalls(grid, builderModel);
                        for (int i = 0; i < neighbourWalls.Count; i++)
                        {
                            var wall = neighbourWalls[i];
                            if (nodeWalls.Contains(wall))
                            {
                                _externalWalls.Add(new RoomWall(this, wall));
                            }
                        }
                    }
                }

                if (node.HasFuniture)
                {
                    _furnitures.Add(node.FurnitureBuilding);
                }
            }

            foreach (var wall in _externalWalls)
            {
                wall.CalculateInsideRoomVector(builderModel);
            }

            _externalWallsByCoords = new Dictionary<ValueTuple<int, int>, RoomWall>(_externalWalls.Count);
            foreach (var wall in _externalWalls)
            {
                _externalWallsByCoords[(wall.BuilderWall.X, wall.BuilderWall.Y)] = wall;
            }

            UpdateRoomInfo();
        }

        // PORTED_RVA: 0x5eb18b0
        public void Init()
        {
            Attach();
        }

        // PORTED_RVA: 0x5eb20bc
        public ValueTuple<string, int> GetRoomInfo()
        {
            UpdateRoomInfo();
            return (_specialization, _grade);
        }

        // PORTED_RVA: 0x5eb2128
        public bool ContainsWall(RoomWall wall)
        {
            return _externalWallsByCoords.ContainsKey((wall.BuilderWall.X, wall.BuilderWall.Y));
        }

        // PORTED_RVA: 0x5eb22ac
        public bool TryGetWall(ValueTuple<int, int> coord, out RoomWall wall)
        {
            return _externalWallsByCoords.TryGetValue(coord, out wall);
        }

        // PORTED_RVA: 0x5eb2314
        private void OnWallChanged(IBuilding wall)
        {
            if (wall.IsBroken)
            {
                if (_externalWallsByCoords.ContainsKey((wall.X, wall.Y)))
                {
                    WasBroken = true;
                    CallChanged();
                }

                return;
            }

            UpdateRoomInfo();
        }

        // PORTED_RVA: 0x5eb2518
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5eb2538
        private void OnFoundationChange(IBuilding building)
        {
            UpdateRoomInfo();
        }

        // PORTED_RVA: 0x5eb181c
        private void UpdateRoomInfo()
        {
            int oldGrade = _grade;
            string oldSpec = _specialization;
            _specialization = UpdateSpecialization();
            _grade = CalcGrade();
            if (oldSpec != _specialization || oldGrade != _grade)
            {
                CallChanged();
            }
        }

        // PORTED_RVA: 0x5eb32cc
        private void OnFurnitureAdded(IFurnitureBuilding building)
        {
            if (ContainsPosition(building.X, building.Y))
            {
                TryAddFurniture(building);
            }
        }

        // PORTED_RVA: 0x5eb3528
        private void OnFurnitureRemoved(IFurnitureBuilding building)
        {
            TryRemoveFurniture(building);
        }

        // PORTED_RVA: 0x5eb359c
        private void OnFurnitureTranslated(IFurnitureBuilding building, int oldX, int oldY, int newX, int newY)
        {
            bool wasInRoom = ContainsPosition(oldX, oldY);
            bool isInRoom = ContainsPosition(newX, newY);
            if (wasInRoom == isInRoom)
            {
                return;
            }

            if (isInRoom)
            {
                TryAddFurniture(building);
            }
            else
            {
                TryRemoveFurniture(building);
            }
        }

        // PORTED_RVA: 0x5eb2a38
        private int CalcGrade()
        {
            if (!_context.References.FurnitureSpecializationViews.TryGetValue(_specialization, out var spec))
            {
                return -1;
            }

            var args = new global::Assets.Core.Models.Arguments.Arguments(_context.Arguments);
            args.AddObject("room", this);

            int lastCompletedGrade = 0;
            foreach (var gradeKey in spec.Conditions.Keys)
            {
                foreach (var condition in spec.Conditions[gradeKey])
                {
                    double current = condition.CurrentAmount.Generate(_context.Player, args);
                    double max = condition.MaxAmount.Generate(_context.Player, args);
                    if (current < max)
                    {
                        return gradeKey;
                    }
                }

                lastCompletedGrade = gradeKey;
            }

            return lastCompletedGrade + 1;
        }

        // PORTED_RVA: 0x5eb253c
        private string UpdateSpecialization()
        {
            string specialization = "free";
            foreach (var furniture in _furnitures)
            {
                if (!furniture.FurnitureDescription.ContainsTag("mother_object"))
                {
                    continue;
                }

                if (specialization == "free")
                {
                    specialization = furniture.FurnitureDescription.Specialization;
                }
                else
                {
                    specialization = "conflict";
                }

                if (specialization == "conflict")
                {
                    break;
                }
            }

            return specialization;
        }

        // PORTED_RVA: 0x5eb33fc
        public bool ContainsPosition(int foundationX, int foundationY)
        {
            for (int i = 0; i < _roomNodes.Count; i++)
            {
                var node = _roomNodes[i];
                if (node.X == foundationY && node.Z == foundationX)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5eb34b8
        private void TryAddFurniture(IFurnitureBuilding building)
        {
            if (_furnitures.Add(building))
            {
                UpdateRoomInfo();
            }
        }

        // PORTED_RVA: 0x5eb352c
        private void TryRemoveFurniture(IFurnitureBuilding building)
        {
            if (_furnitures.Remove(building))
            {
                UpdateRoomInfo();
            }
        }

        // PORTED_RVA: 0x5eb18b4
        private void Attach()
        {
            foreach (var wall in _walls)
            {
                wall.Changed += OnWallChanged;
            }

            foreach (var foundation in _foundations)
            {
                foundation.Changed += OnFoundationChange;
            }

            _builderModel.OnAddFurnitureBuilding += OnFurnitureAdded;
            _builderModel.OnRemoveFurnitureBuilding += OnFurnitureRemoved;
            _builderModel.OnTranslateFurnitureBuilding += OnFurnitureTranslated;
        }

        // PORTED_RVA: 0x5eb3628
        private void Detach()
        {
            foreach (var wall in _walls)
            {
                wall.Changed -= OnWallChanged;
            }

            foreach (var foundation in _foundations)
            {
                foundation.Changed -= OnFoundationChange;
            }

            _builderModel.OnAddFurnitureBuilding -= OnFurnitureAdded;
            _builderModel.OnRemoveFurnitureBuilding -= OnFurnitureRemoved;
            _builderModel.OnTranslateFurnitureBuilding -= OnFurnitureTranslated;
        }

        // PORTED_RVA: 0x5eb3e38
        public void Dispose()
        {
            Detach();
        }
    }
}
