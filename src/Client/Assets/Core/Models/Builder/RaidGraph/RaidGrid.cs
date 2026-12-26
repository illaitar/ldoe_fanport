// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.RaidGrid
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class RaidGrid
    {
        private readonly global::Client.Models.References.References _references;
        private readonly global::Assets.Core.Models.Builder.IBuilderModel _builderModel;
        private readonly global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>> _transitions;
        private readonly global::System.Collections.Generic.IDictionary<int, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>> _sortedGrid;
        private readonly global::Assets.Core.Models.Location.LocationDescription _locationDescription;
        private global::Assets.Core.Models.Builder.RaidGraph.GridNode[,] _grid;
        private global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode> _unpainted;
        private global::Assets.Core.Models.Builder.Grid.IBuilderGridModel _foundamentGrid;
        private global::Assets.Core.Models.Builder.Grid.IBuilderGridModel _furnitureGrid;
        private global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel _emptyCell;
        private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Color> _debugColors;
        private int _sizeX;
        private int _sizeY;
        private int _color;
        private bool _drawDebug;

        public bool DrawDebug
        {
            // PORTED_RVA: 0x5ed4338
            get => _drawDebug;
        }

        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>> Transitions
        {
            // PORTED_RVA: 0x5ed4340
            get => _transitions;
        }

        public global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel EmptyCell
        {
            // PORTED_RVA: 0x5ed4348
            get => _emptyCell;
        }

        // PORTED_RVA: 0x5ebaf54
        public RaidGrid(global::Client.Models.References.References references, global::Assets.Core.Models.Builder.IBuilderModel builderModel, global::Assets.Core.Models.Location.LocationDescription locationDescription)
        {
            _locationDescription = locationDescription;
            _references = references;
            _builderModel = builderModel;
            _transitions = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>>();
            _foundamentGrid = _builderModel.FoundationGrid;
            _furnitureGrid = _builderModel.FurnitureGrid;
            _sortedGrid = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>>();
            _emptyCell = new global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel(new global::System.Collections.Generic.Dictionary<string, object>());
            _debugColors = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Color>
            {
                { 0, new global::UnityEngine.Color(0f, 1f, 0f, 1f) }
            };
        }

        // PORTED_RVA: 0x5ebb280
        public void Build(bool drawDebug)
        {
            var furnitures = _builderModel.Furnitures;
            _drawDebug = drawDebug;
            _sizeX = _foundamentGrid.SizeX + 2;
            _sizeY = _foundamentGrid.SizeY + 2;
            _grid = new global::Assets.Core.Models.Builder.RaidGraph.GridNode[_sizeY, _sizeX];
            _unpainted = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>();
            for (int y = 0; y < _sizeY; y++)
            {
                int cellY = y - 1;
                for (int x = 0; x < _sizeX; x++)
                {
                    int cellX = x - 1;
                    global::Assets.Core.Models.Builder.RaidGraph.GridNode node;
                    if (x == 0 || y == 0 || x == _sizeX - 1 || y == _sizeY - 1)
                    {
                        node = new global::Assets.Core.Models.Builder.RaidGraph.GridNode(_emptyCell, cellY, cellX);
                    }
                    else
                    {
                        var furnitureCell = _furnitureGrid[cellX, cellY];
                        var furniture = furnitureCell.Item != null ? furnitures[furnitureCell.Item.Index] : null;
                        node = new global::Assets.Core.Models.Builder.RaidGraph.GridNode(_foundamentGrid[cellX, cellY], cellY, cellX, furniture);
                        _unpainted.Add(node);
                    }
                    node.ColorChanged += ColorChanged;
                    _grid[y, x] = node;
                }
            }
            AddNeighbours();
        }

        // PORTED_RVA: 0x5ed401c
        public void Paint()
        {
            var startNode = _grid[0, 0];
            _color = 0;
            while (true)
            {
                startNode.PaintNeighbours(_color, PaintCheck);
                _color++;
                if (_unpainted.Count <= 0)
                {
                    break;
                }
                startNode = _unpainted[0];
                if (_color > 10000)
                {
                    break;
                }
            }
        }

        // PORTED_RVA: 0x5ebb854
        public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>> GetRooms()
        {
            var startNode = _grid[0, 0];
            _color = 0;
            while (true)
            {
                startNode.PaintNeighbours(_color, RoomCheck);
                _color++;
                if (_unpainted.Count <= 0)
                {
                    break;
                }
                startNode = _unpainted[0];
                if (_color > 10000)
                {
                    break;
                }
            }
            var result = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>>();
            for (int x = 0; x < _sizeX; x++)
            {
                for (int y = 0; y < _sizeY; y++)
                {
                    var node = _grid[y, x];
                    if (node.Color != 0)
                    {
                        if (!result.TryGetValue(node.Color, out var list))
                        {
                            list = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode> { node };
                            result.Add(node.Color, list);
                        }
                        else
                        {
                            list.Add(node);
                        }
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5ecc378
        public global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode> GetGridNodesByColors(global::System.Collections.Generic.HashSet<int> colors)
        {
            var result = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>();
            foreach (int color in colors)
            {
                result.AddRange(GetGridNodesByColor(color));
            }
            return result;
        }

        // PORTED_RVA: 0x5ecfbe8
        public global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode> GetGridNodesByColor(int color)
        {
            var result = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>();
            if (_sortedGrid.TryGetValue(color, out var list))
            {
                foreach (var node in list)
                {
                    result.Add(node);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5ec6774
        public static bool CheckPassableFurniture(global::Assets.Core.Models.Builder.RaidGraph.GridNode fromNode, global::Assets.Core.Models.Builder.RaidGraph.Direction direction)
        {
            var furniture = fromNode.FurnitureBuilding;
            if (furniture == null)
            {
                return true;
            }
            int rotationIndex = furniture.RotationIndex;
            if (!furniture.IsSolid)
            {
                return true;
            }
            return rotationIndex != (int)direction && furniture.FurnitureDescription.GetRound;
        }

        // PORTED_RVA: 0x5ec6724
        public static global::Assets.Core.Models.Builder.RaidGraph.Direction GetMagicDirection(global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to)
        {
            if (to.Z < from.Z)
            {
                return global::Assets.Core.Models.Builder.RaidGraph.Direction.Left;
            }
            if (from.Z < to.Z)
            {
                return global::Assets.Core.Models.Builder.RaidGraph.Direction.Right;
            }
            return to.X < from.X
                ? global::Assets.Core.Models.Builder.RaidGraph.Direction.Down
                : global::Assets.Core.Models.Builder.RaidGraph.Direction.Up;
        }

        // PORTED_RVA: 0x5ed4350
        private void AddNeighbours()
        {
            for (int y = 0; y < _sizeY; y++)
            {
                for (int x = 0; x < _sizeX; x++)
                {
                    var node = _grid[y, x];
                    if (y + 1 < _sizeY)
                    {
                        node.AddNeighbour(_grid[y + 1, x]);
                    }
                    if (x + 1 < _sizeX)
                    {
                        node.AddNeighbour(_grid[y, x + 1]);
                    }
                    if (y > 0)
                    {
                        node.AddNeighbour(_grid[y - 1, x]);
                    }
                    if (x > 0)
                    {
                        node.AddNeighbour(_grid[y, x - 1]);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5ed450c
        private bool RoomCheck(global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to)
        {
            if (!to.IsPainted)
            {
                return !HasSolidWall(from, to);
            }
            if (from.Color != to.Color)
            {
                AddTransition(to, from);
            }
            return false;
        }

        // PORTED_RVA: 0x5ed4924
        private bool PaintCheck(global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to)
        {
            if (!to.IsPainted)
            {
                if (!HasSolidWall(from, to))
                {
                    if (IsCanPassThroughFurniture(from, to))
                    {
                        return true;
                    }
                    return IsTheSameFurniture(from, to);
                }
            }
            else if (from.Color != to.Color)
            {
                AddTransition(to, from);
            }
            return false;
        }

        // PORTED_RVA: 0x5ed49b4
        private static bool IsCanPassThroughFurniture(global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to)
        {
            if (!CheckPassableFurniture(from, GetMagicDirection(from, to)))
            {
                return false;
            }
            return CheckPassableFurniture(to, GetMagicDirection(to, from));
        }

        // PORTED_RVA: 0x5ed4a08
        private static bool IsTheSameFurniture(global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to)
        {
            if (from.FurnitureBuilding == null || to.FurnitureBuilding == null)
            {
                return false;
            }
            return from.FurnitureBuilding.Description.Id == to.FurnitureBuilding.Description.Id;
        }

        // PORTED_RVA: 0x5ed4740
        private bool HasSolidWall(global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to)
        {
            var wallCell = global::Assets.Core.Models.Builder.RaidGraph.GridTransition.GetWallCell(from, to, _builderModel, _emptyCell).Item1;
            if (wallCell.Item != null)
            {
                return !_builderModel.Walls[wallCell.Item.Index].IsBroken;
            }
            return false;
        }

        // PORTED_RVA: 0x5ed4564
        private void AddTransition(global::Assets.Core.Models.Builder.RaidGraph.GridNode from, global::Assets.Core.Models.Builder.RaidGraph.GridNode to)
        {
            var wall = global::Assets.Core.Models.Builder.RaidGraph.GridTransition.GetWallCell(from, to, _builderModel, _emptyCell);
            var transition = new global::Assets.Core.Models.Builder.RaidGraph.GridTransition(_references.RaidBreakPrices, _builderModel, from, to, wall);
            if (!_transitions.ContainsKey(transition.InverseId))
            {
                if (!_transitions.TryGetValue(transition.Id, out var set) || set == null)
                {
                    set = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>();
                    _transitions[transition.Id] = set;
                }
                set.Add(transition);
            }
        }

        // PORTED_RVA: 0x5ed4c28
        private void ColorChanged(global::Assets.Core.Models.Builder.RaidGraph.GridNode gridNode)
        {
            gridNode.ColorChanged -= ColorChanged;
            if (!gridNode.IsPainted)
            {
                return;
            }
            if (_drawDebug)
            {
                gridNode.DrawDebugBound(_locationDescription, GetColor(gridNode.Color));
            }
            AddToSorted(gridNode);
            if (_unpainted.Contains(gridNode))
            {
                _unpainted.Remove(gridNode);
            }
        }

        // PORTED_RVA: 0x5ed4d58
        private global::UnityEngine.Color GetColor(int colorId)
        {
            if (!_debugColors.TryGetValue(colorId, out var color))
            {
                color = new global::UnityEngine.Color(global::UnityEngine.Random.value, global::UnityEngine.Random.value, global::UnityEngine.Random.value, 1f);
                _debugColors[colorId] = color;
            }
            return color;
        }

        // PORTED_RVA: 0x5ed4e40
        private void AddToSorted(global::Assets.Core.Models.Builder.RaidGraph.GridNode node)
        {
            if (!_sortedGrid.TryGetValue(node.Color, out var list))
            {
                list = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>();
                _sortedGrid[node.Color] = list;
            }
            list.Add(node);
        }

        // PORTED_RVA: 0x5ebad8c
        public void Destroy()
        {
            for (int y = 0; y < _sizeY; y++)
            {
                for (int x = 0; x < _sizeX; x++)
                {
                    _grid[y, x].ColorChanged -= ColorChanged;
                }
            }
            _unpainted?.Clear();
            _sortedGrid?.Clear();
        }
    }
}
