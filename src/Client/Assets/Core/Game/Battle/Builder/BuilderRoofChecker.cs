// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderRoofChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Core;

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderRoofChecker : ThreadedJob
    {
        private readonly BuilderGridWall _gridWall;
        private readonly BuilderGridFurniture _gridFurniture;
        private readonly BuilderGridFoundation _gridFoundation;
        private readonly List<int> _gridBorder;
        private readonly bool _roofRequiresFoundation;
        private readonly HashSet<(int, int)> _extremelyHighTiles;
        private readonly HashSet<(int, int)> _outsideTiles;
        private readonly HashSet<(int, int)> _visitedTiles;
        private readonly HashSet<(int, int)> _regionTiles;
        private readonly Stack<(int, int)> _pendingTiles;
        private readonly List<(int, int)> _neighbours;
        private Dictionary<(int, int), BuilderCellCoords> _result;
        private Dictionary<(int, int), BuilderCellCoords> _takenResult;
        private int _sizeX;
        private int _sizeZ;
        private int _minX;
        private int _minZ;
        private int _maxX;
        private int _maxZ;

        // PORTED_RVA: 0x4c0f564
        public BuilderRoofChecker(BuilderGridWall gridWall, BuilderGridFurniture gridFurniture, BuilderGridFoundation gridFoundation, List<int> gridBorder, bool roofRequiresFoundation)
        {
            _extremelyHighTiles = new HashSet<(int, int)>();
            _outsideTiles = new HashSet<(int, int)>();
            _visitedTiles = new HashSet<(int, int)>();
            _regionTiles = new HashSet<(int, int)>();
            _pendingTiles = new Stack<(int, int)>();
            _neighbours = new List<(int, int)>(4);
            _result = new Dictionary<(int, int), BuilderCellCoords>();
            _takenResult = new Dictionary<(int, int), BuilderCellCoords>();
            _gridWall = gridWall;
            _gridFurniture = gridFurniture;
            _gridFoundation = gridFoundation;
            _gridBorder = gridBorder;
            _roofRequiresFoundation = roofRequiresFoundation;
        }

        // PORTED_RVA: 0x4c0f7dc
        public Dictionary<(int, int), BuilderCellCoords> TakeResult()
        {
            var result = _result;
            _result = _takenResult;
            _takenResult = result;
            return _takenResult;
        }

        // PORTED_RVA: 0x4c1730c
        protected override void ThreadFunction()
        {
            FindRoof();
        }

        // PORTED_RVA: 0x4c17310
        private void FindRoof()
        {
            _sizeX = _gridWall.GridSizeX;
            _sizeZ = _gridWall.GridSizeZ;
            _minX = -_gridBorder[0];
            _minZ = -_gridBorder[3];
            _maxX = _sizeX + _gridBorder[2] - 1;
            _maxZ = _sizeZ + _gridBorder[1] - 1;
            _extremelyHighTiles.Clear();
            _outsideTiles.Clear();
            _pendingTiles.Clear();
            AddExtremelyHighFootprints();
            SeedBorderRing();
            FillOutside();
            CollectRoof();
            if (_roofRequiresFoundation)
            {
                RemoveRoofOverRegionsWithoutFoundation();
            }
        }

        // PORTED_RVA: 0x4c1749c
        private void AddExtremelyHighFootprints()
        {
            foreach (var controller in _gridFurniture.Grid.Values)
            {
                if (controller.StructureView.ExtremelyHigh)
                {
                    AddExtremelyHighFootprint(controller.Building);
                }
            }
        }

        // PORTED_RVA: 0x4c17c90
        private void AddExtremelyHighFootprint(IBuilding building)
        {
            if (building is IFurnitureBuilding furniture)
            {
                var rect = furniture.FurnitureDescription.CalcNecessaryPlace(furniture.X, furniture.Y, furniture.RotationIndex);
                for (int x = rect.xMin; x < rect.xMax; x++)
                {
                    for (int y = rect.yMin; y < rect.yMax; y++)
                    {
                        _extremelyHighTiles.Add(BuilderGrid.GetRoofGridKeyByFurnitureCoords(new BuilderCellCoords(x, y), _gridWall));
                    }
                }

                return;
            }

            _extremelyHighTiles.Add(BuilderGrid.GetRoofGridKeyByFurnitureCoords(new BuilderCellCoords(building.X, building.Y), _gridWall));
        }

        // PORTED_RVA: 0x4c17618
        private void SeedBorderRing()
        {
            int leftX = OddOutside(_minX, -1);
            int bottomZ = OddOutside(_minZ, -1);
            int rightX = OddOutside(_sizeX, 1);
            int topZ = OddOutside(_sizeZ, 1);

            for (int z = bottomZ; z <= _maxZ; z += 2)
            {
                SeedOutside((leftX, z));
                SeedOutside((rightX, z));
            }

            for (int x = leftX; x <= _maxX; x += 2)
            {
                SeedOutside((x, bottomZ));
                SeedOutside((x, topZ));
            }
        }

        // PORTED_RVA: 0x4c18124
        private void SeedOutside((int, int) tile)
        {
            if (_outsideTiles.Add(tile))
            {
                _pendingTiles.Push(tile);
            }
        }

        // PORTED_RVA: 0x4c1775c
        private void FillOutside()
        {
            while (_pendingTiles.Count > 0)
            {
                var tile = _pendingTiles.Pop();
                FillNeighbours(tile);
                for (int i = 0; i < _neighbours.Count; i++)
                {
                    var neighbour = _neighbours[i];
                    if (!BlocksFill(neighbour) && _outsideTiles.Add(neighbour))
                    {
                        _pendingTiles.Push(neighbour);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c1848c
        private bool BlocksFill((int, int) tile)
        {
            return !_roofRequiresFoundation && _extremelyHighTiles.Contains(tile);
        }

        // PORTED_RVA: 0x4c178a8
        private void CollectRoof()
        {
            _result.Clear();
            for (int z = 1; z < _sizeZ; z += 2)
            {
                for (int x = 1; x < _sizeX; x += 2)
                {
                    var tile = (x, z);
                    if (!_outsideTiles.Contains(tile) && !_extremelyHighTiles.Contains(tile))
                    {
                        _result[tile] = new BuilderCellCoords(x, z);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c17a18
        private void RemoveRoofOverRegionsWithoutFoundation()
        {
            _visitedTiles.Clear();
            for (int z = 1; z < _sizeZ; z += 2)
            {
                for (int x = 1; x < _sizeX; x += 2)
                {
                    var tile = (x, z);
                    if (!_outsideTiles.Contains(tile) && _visitedTiles.Add(tile))
                    {
                        CollectRegion(tile);
                        if (!IsRegionPerimeterOnFoundation())
                        {
                            foreach (var regionTile in _regionTiles)
                            {
                                _result.Remove(regionTile);
                            }
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c184fc
        private void CollectRegion((int, int) start)
        {
            _regionTiles.Clear();
            _pendingTiles.Clear();
            _pendingTiles.Push(start);
            while (_pendingTiles.Count > 0)
            {
                var tile = _pendingTiles.Pop();
                _regionTiles.Add(tile);
                FillNeighbours(tile);
                for (int i = 0; i < _neighbours.Count; i++)
                {
                    var neighbour = _neighbours[i];
                    if (!_outsideTiles.Contains(neighbour) && _visitedTiles.Add(neighbour))
                    {
                        _pendingTiles.Push(neighbour);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c186ec
        private bool IsRegionPerimeterOnFoundation()
        {
            foreach (var tile in _regionTiles)
            {
                if (_extremelyHighTiles.Contains(tile) || !IsPerimeterTile(tile))
                {
                    continue;
                }

                if (!_gridFoundation.GridContainsElement((tile.Item1 - 1) / 2, (tile.Item2 - 1) / 2))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4c188b0
        private bool IsPerimeterTile((int, int) tile)
        {
            return !_regionTiles.Contains((tile.Item1 + 2, tile.Item2))
                || !_regionTiles.Contains((tile.Item1 - 2, tile.Item2))
                || !_regionTiles.Contains((tile.Item1, tile.Item2 + 2))
                || !_regionTiles.Contains((tile.Item1, tile.Item2 - 2));
        }

        // PORTED_RVA: 0x4c181b4
        private void FillNeighbours((int, int) tile)
        {
            _neighbours.Clear();
            if (IsPassable(tile.Item1 + 1, tile.Item2))
            {
                _neighbours.Add((tile.Item1 + 2, tile.Item2));
            }

            if (IsPassable(tile.Item1 - 1, tile.Item2))
            {
                _neighbours.Add((tile.Item1 - 2, tile.Item2));
            }

            if (IsPassable(tile.Item1, tile.Item2 + 1))
            {
                _neighbours.Add((tile.Item1, tile.Item2 + 2));
            }

            if (IsPassable(tile.Item1, tile.Item2 - 1))
            {
                _neighbours.Add((tile.Item1, tile.Item2 - 2));
            }
        }

        // PORTED_RVA: 0x4c189fc
        private bool IsPassable(int wallX, int wallZ)
        {
            if (_gridWall.Grid.TryGetValue((wallX, wallZ), out var wall))
            {
                return wall.Building.IsBroken;
            }

            return !IsOutsideOfGrid(wallX, wallZ);
        }

        // PORTED_RVA: 0x4c18b70
        private bool IsOutsideOfGrid(int x, int z)
        {
            return x < _minX || z < _minZ || x > _maxX || z > _maxZ;
        }

        // PORTED_RVA: 0x4c18114
        private static int OddOutside(int value, int direction)
        {
            return (value & 1) != 0 ? value : value + direction;
        }
    }
}
