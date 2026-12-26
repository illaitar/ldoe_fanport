// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.GridTransition
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class GridTransition
    {
        private readonly global::Assets.Core.Models.Builder.IBuilderModel _builderModel;
        private readonly global::Assets.Core.Models.Builder.RaidGraph.GridNode _node1;
        private readonly global::Assets.Core.Models.Builder.RaidGraph.GridNode _node2;
        private readonly global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel _obstacleCell;
        private readonly global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.RaidGraph.RaidBreakPriceDescription> _breakPrices;
        private global::System.Collections.Generic.IList<string> _moveTools;
        private float _fullPower = -1f;
        private float _visiblePower = -1f;
        private global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> _path;

        public global::Assets.Core.Models.Builder.RaidGraph.GridNode Node1
        {
            // PORTED_RVA: 0x5ec5ed0
            get => _node1;
        }

        public global::Assets.Core.Models.Builder.RaidGraph.GridNode Node2
        {
            // PORTED_RVA: 0x5ec5ed8
            get => _node2;
        }

        public bool HasWall
        {
            // PORTED_RVA: 0x5ec4ba8
            get => _obstacleCell.Item != null;
        }

        public string Id
        {
            // PORTED_RVA: 0x5ec5ee0
            get => string.Concat(_node1.Color.ToString(), "_", _node2.Color.ToString());
        }

        public string InverseId
        {
            // PORTED_RVA: 0x5ec5f78
            get => string.Concat(_node2.Color.ToString(), "_", _node1.Color.ToString());
        }

        public bool HasWallDecor
        {
            // PORTED_RVA: 0x5ec6010
            get;
        }

        public float FullPower
        {
            // PORTED_RVA: 0x5ec48dc
            get
            {
                if (_fullPower < 0f)
                {
                    _fullPower = GetFullPower();
                }
                return _fullPower;
            }
        }

        public float VisiblePower
        {
            // PORTED_RVA: 0x5ec4900
            get
            {
                if (_visiblePower < 0f)
                {
                    _visiblePower = GetVisiblePower();
                }
                return _visiblePower;
            }
        }

        // PORTED_RVA: 0x5ec6018
        public GridTransition(global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.RaidGraph.RaidBreakPriceDescription> raidBreakPrices, global::Assets.Core.Models.Builder.IBuilderModel builderModel, global::Assets.Core.Models.Builder.RaidGraph.GridNode node1, global::Assets.Core.Models.Builder.RaidGraph.GridNode node2, global::System.ValueTuple<global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel, bool> wall)
        {
            _builderModel = builderModel;
            _node1 = node1;
            _node2 = node2;
            _obstacleCell = wall.Item1;
            _breakPrices = raidBreakPrices;
            HasWallDecor = wall.Item2;
            _path = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> { this };
        }

        // PORTED_RVA: 0x5ec615c
        private float GetFullPower()
        {
            float power = VisiblePower;
            if (_node2.FurnitureBuilding != null)
            {
                power += GetPriceToMoveThoughFurniture(_node2.FurnitureBuilding, _node2, _node1);
            }
            return power;
        }

        // PORTED_RVA: 0x5ec63c0
        private float GetVisiblePower()
        {
            float power = GetWallPower() + 0f;
            if (_node1.FurnitureBuilding != null)
            {
                power += GetPriceToMoveThoughFurniture(_node1.FurnitureBuilding, _node1, _node2);
            }
            return power;
        }

        // PORTED_RVA: 0x5ec640c
        private float GetWallPower()
        {
            if (_obstacleCell.Item == null)
            {
                return 0f;
            }
            return GetBreakPrice(GetWall(_builderModel).CurrentGradeDescription.Id) + 0f;
        }

        // PORTED_RVA: 0x5ec61b8
        public float GetPriceToMoveThoughFurniture(global::Assets.Core.Models.Builder.Building.IFurnitureBuilding building, global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to)
        {
            if (!building.IsBroken && !global::Assets.Core.Models.Builder.RaidGraph.RaidGrid.CheckPassableFurniture(from, global::Assets.Core.Models.Builder.RaidGraph.RaidGrid.GetMagicDirection(from, to)))
            {
                if (_breakPrices.TryGetValue(building.Description.Id, out var price))
                {
                    return price.Amount;
                }
                return float.PositiveInfinity;
            }
            return 0f;
        }

        // PORTED_RVA: 0x5ec6690
        private float GetBreakPrice(string id)
        {
            if (HasWallDecor)
            {
                return float.MaxValue;
            }
            _breakPrices.TryGetValue(id, out var price);
            return price != null ? price.Amount : 0f;
        }

        // PORTED_RVA: 0x5ec3860
        public void Execute(global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::Assets.Core.Models.Users.LocationModel location, float extraMovePower = 0f)
        {
            float wallPower = GetWallPower();
            var tools = GetMoveTools(location);
            raid.UseOverallPower(_fullPower - wallPower + extraMovePower, tools);
            raid.UseAttackPower(wallPower, tools);
            _fullPower = 0f;
            _visiblePower = 0f;
        }

        // PORTED_RVA: 0x5ec3a78
        public void FakeExecute(global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::Assets.Core.Models.Users.LocationModel location, float extraMovePower = 0f)
        {
            float wallPower = GetWallPower();
            var tools = GetMoveTools(location);
            raid.UseOverallPower(_visiblePower - wallPower + extraMovePower, tools);
            raid.UseAttackPower(wallPower, tools);
            _visiblePower = 0f;
            _fullPower = GetFullPower();
        }

        // PORTED_RVA: 0x5ec655c
        public global::Assets.Core.Models.Builder.Building.IGradableBuilding GetWall(global::Assets.Core.Models.Builder.IBuilderModel builderModel)
        {
            return builderModel.Walls[_obstacleCell.Item.Index];
        }

        // PORTED_RVA: 0x5ec6aa0
        public global::System.Collections.Generic.HashSet<int> GetColors()
        {
            return new global::System.Collections.Generic.HashSet<int>
            {
                _node1.Color,
                _node2.Color
            };
        }

        // PORTED_RVA: 0x5ec6b60
        public global::UnityEngine.Vector3 GetWorldPosition(global::Assets.Core.Models.Users.LocationModel location)
        {
            var start = _node1.GetWorldPosition(location.Description);
            var end = _node2.GetWorldPosition(location.Description);
            var delta = end - start;
            return start + delta.normalized * (delta.magnitude * 0.5f);
        }

        // PORTED_RVA: 0x5ec5a30
        public static global::System.ValueTuple<global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel, bool> GetWallCell(global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to, global::Assets.Core.Models.Builder.IBuilderModel buidlerModel, global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel emptyCell)
        {
            if (from.FoundationCellModel.Item != null || to.FoundationCellModel.Item != null)
            {
                var wallGrid = buidlerModel.WallGrid;
                var wallDecorGrid = buidlerModel.WallDecorGrid;
                var coords = GetPossibleWallCoords(from, to, wallGrid);
                var wallCell = wallGrid[coords.X, coords.Z];
                if (wallCell.Item != null)
                {
                    if (!buidlerModel.Walls[wallCell.Item.Index].IsBroken)
                    {
                        return new global::System.ValueTuple<global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel, bool>(wallCell, !wallDecorGrid.IsPointFree(coords.X, coords.Z));
                    }
                }
            }
            return new global::System.ValueTuple<global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel, bool>(emptyCell, false);
        }

        // PORTED_RVA: 0x5ec6ce4
        public static global::Assets.Core.Game.Battle.Builder.BuilderCellCoords GetPossibleWallCoords(global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to, global::Assets.Core.Models.Builder.Grid.IBuilderGridModel wallGrid)
        {
            var direction = GetDirection(from, to);
            switch (direction)
            {
                case global::Assets.Core.Models.Builder.RaidGraph.Direction.Up:
                    return from.Z < 0
                        ? global::Assets.Core.Game.Battle.Builder.BuilderGridWall.GetWallCoords(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(to.X, to.Z), 2)
                        : global::Assets.Core.Game.Battle.Builder.BuilderGridWall.GetWallCoords(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(from.X, from.Z), 0);
                case global::Assets.Core.Models.Builder.RaidGraph.Direction.Right:
                    return from.X < 0
                        ? global::Assets.Core.Game.Battle.Builder.BuilderGridWall.GetWallCoords(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(to.X, to.Z), 3)
                        : global::Assets.Core.Game.Battle.Builder.BuilderGridWall.GetWallCoords(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(from.X, from.Z), 1);
                case global::Assets.Core.Models.Builder.RaidGraph.Direction.Down:
                    return from.Z < wallGrid.SizeY
                        ? global::Assets.Core.Game.Battle.Builder.BuilderGridWall.GetWallCoords(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(from.X, from.Z), 2)
                        : global::Assets.Core.Game.Battle.Builder.BuilderGridWall.GetWallCoords(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(to.X, to.Z), 0);
                default:
                    return from.X < wallGrid.SizeX
                        ? global::Assets.Core.Game.Battle.Builder.BuilderGridWall.GetWallCoords(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(from.X, from.Z), 3)
                        : global::Assets.Core.Game.Battle.Builder.BuilderGridWall.GetWallCoords(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(to.X, to.Z), 1);
            }
        }

        // PORTED_RVA: 0x5ec6f44
        private static global::Assets.Core.Models.Builder.RaidGraph.Direction GetDirection(global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to)
        {
            if (to.X < from.X)
            {
                return global::Assets.Core.Models.Builder.RaidGraph.Direction.Left;
            }
            if (from.X < to.X)
            {
                return global::Assets.Core.Models.Builder.RaidGraph.Direction.Right;
            }
            return to.Z < from.Z
                ? global::Assets.Core.Models.Builder.RaidGraph.Direction.Down
                : global::Assets.Core.Models.Builder.RaidGraph.Direction.Up;
        }

        // PORTED_RVA: 0x5ec6f94
        public void AddMovementPath(global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> path)
        {
            var newPath = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>(path);
            newPath.Add(this);
            _path = newPath;
        }

        // PORTED_RVA: 0x5ec7044
        public global::Assets.Core.Models.Builder.RaidGraph.GridTransition GetInverseTransition()
        {
            return new global::Assets.Core.Models.Builder.RaidGraph.GridTransition(
                _breakPrices,
                _builderModel,
                _node2,
                _node1,
                new global::System.ValueTuple<global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel, bool>(_obstacleCell, HasWallDecor));
        }

        // PORTED_RVA: 0x5ec70f8
        public void Play(global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Users.LocationModel location)
        {
            foreach (var transition in _path)
            {
                PlayPathTransition(transition, raid, player, location);
            }
        }

        // PORTED_RVA: 0x5ec7244
        private void PlayPathTransition(global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition, global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Users.LocationModel location)
        {
            if (transition._obstacleCell.Item != null)
            {
                var wall = transition.GetWall(location.BuilderModel);
                wall.DamageBuilding(player, location, wall.GetHealth(location), false, "raid", string.Empty);
                raid.Stat.AddDamagedWall(wall);
            }
            var raidBreakPrices = player.References.RaidBreakPrices;
            var checks = new global::System.Collections.Generic.HashSet<global::System.Tuple<global::Assets.Core.Models.Builder.RaidGraph.GridNode, global::Assets.Core.Models.Builder.RaidGraph.Direction>>
            {
                new global::System.Tuple<global::Assets.Core.Models.Builder.RaidGraph.GridNode, global::Assets.Core.Models.Builder.RaidGraph.Direction>(
                    transition._node1,
                    global::Assets.Core.Models.Builder.RaidGraph.RaidGrid.GetMagicDirection(transition._node1, transition._node2)),
                new global::System.Tuple<global::Assets.Core.Models.Builder.RaidGraph.GridNode, global::Assets.Core.Models.Builder.RaidGraph.Direction>(
                    transition._node2,
                    global::Assets.Core.Models.Builder.RaidGraph.RaidGrid.GetMagicDirection(transition._node2, transition._node1))
            };
            var toDestroy = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.IFurnitureBuilding>();
            foreach (var tuple in checks)
            {
                var node = tuple.Item1;
                if (!global::Assets.Core.Models.Builder.RaidGraph.RaidGrid.CheckPassableFurniture(node, tuple.Item2)
                    && CheckDestroyableFurniture(node, raidBreakPrices)
                    && !node.FurnitureBuilding.IsBroken)
                {
                    toDestroy.Add(node.FurnitureBuilding);
                }
            }
            foreach (var furniture in toDestroy)
            {
                furniture.DamageBuilding(player, location, furniture.GetHealth(location), false, "raid", string.Empty);
            }
        }

        // PORTED_RVA: 0x5ec36e0
        public void AddPathFromMove(global::Assets.Core.Models.Builder.RaidGraph.RaidPathMoveToTransition move, global::Assets.Core.Models.Builder.RaidGraph.RaidGraph graph, global::Assets.Core.Models.Users.LocationModel location, global::UnityEngine.Color pathColor)
        {
            if (graph.Grid.DrawDebug)
            {
                graph.CurrentGridNode.DrawDebugBound(location.Description, global::UnityEngine.Color.red, 10f, 0.5f);
            }
            var path = move.PathNode.PathToThisNode;
            var transition = move.Transition;
            path.Add(transition);
            if (graph.Grid.DrawDebug)
            {
                DrawDebugPath(path, location, pathColor);
            }
            transition.AddMovementPath(path);
            if (graph.Grid.DrawDebug)
            {
                transition.Node2.DrawDebugBound(location.Description, pathColor, 10f, 1f);
            }
        }

        // PORTED_RVA: 0x5ec7dec
        private void DrawDebugPath(global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> path, global::Assets.Core.Models.Users.LocationModel location, global::UnityEngine.Color pathColor)
        {
            foreach (var transition in path)
            {
                var start = transition.Node1.GetWorldPosition(location.Description) + global::UnityEngine.Vector3.up;
                var end = transition.Node2.GetWorldPosition(location.Description) + global::UnityEngine.Vector3.up;
                global::UnityEngine.Debug.DrawLine(start, end, pathColor, 10f);
            }
        }

        // PORTED_RVA: 0x5ec7c18
        private bool CheckDestroyableFurniture(global::Assets.Core.Models.Builder.RaidGraph.GridNode node, global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.RaidGraph.RaidBreakPriceDescription> raidBreakPrices)
        {
            if (node.FurnitureBuilding != null && node.FurnitureBuilding.IsSolid)
            {
                return raidBreakPrices.ContainsKey(node.FurnitureBuilding.Description.Id);
            }
            return false;
        }

        // PORTED_RVA: 0x5ec4924
        public global::System.Collections.Generic.HashSet<string> GetWallTools(global::Assets.Core.Models.Users.LocationModel location)
        {
            var result = new global::System.Collections.Generic.HashSet<string>();
            if (_obstacleCell.Item != null)
            {
                result = new global::System.Collections.Generic.HashSet<string>(GetWall(_builderModel).CurrentGradeDescription.DestructTools.Get(location).Keys);
            }
            return result;
        }

        // PORTED_RVA: 0x5ec80a0
        private global::System.Collections.Generic.IList<string> CollectMoveTools(global::Assets.Core.Models.Users.LocationModel location)
        {
            var tools = new global::System.Collections.Generic.HashSet<string>();
            if (_obstacleCell.Item != null)
            {
                AddDestructTool(GetWall(_builderModel).CurrentGradeDescription, location, ref tools);
            }
            if (_node1.FurnitureBuilding != null)
            {
                AddDestructTool(_node1.FurnitureBuilding.FurnitureDescription, location, ref tools);
            }
            if (_node2.FurnitureBuilding != null)
            {
                AddDestructTool(_node2.FurnitureBuilding.FurnitureDescription, location, ref tools);
            }
            foreach (var transition in _path)
            {
                if (transition != this)
                {
                    foreach (string tool in transition.GetMoveTools(location))
                    {
                        tools.Add(tool);
                    }
                }
            }
            return new global::System.Collections.Generic.List<string>(tools);
        }

        // PORTED_RVA: 0x5ec8708
        private void AddDestructTool(global::Assets.Core.Models.Builder.Building.IBuildingDescription bulding, global::Assets.Core.Models.Users.LocationModel location, ref global::System.Collections.Generic.HashSet<string> tools)
        {
            var dict = bulding.DestructTools.Get(location);
            if (dict.Count > 0)
            {
                tools.Add(dict.First().Key);
            }
        }

        // PORTED_RVA: 0x5ec6988
        public global::System.Collections.Generic.IList<string> GetMoveTools(global::Assets.Core.Models.Users.LocationModel location)
        {
            if (_moveTools == null)
            {
                _moveTools = CollectMoveTools(location);
            }
            return _moveTools;
        }
    }
}
