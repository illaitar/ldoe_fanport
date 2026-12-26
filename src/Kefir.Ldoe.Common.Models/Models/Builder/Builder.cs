// PORTED_CLASS: Models.Builder.Builder
using System;
using System.Linq;
using Framework.Legacy.Ecs.Entity;
using Models.BuilderFurnitures;
using Models.BuilderGrid;
using Models.BuilderWalls;
using Models.Maths;
using Models.Model.BuilderFurnitureState;
using Models.Model.BuilderLayerDescription;
using Models.Model.BuilderSettings;
using Models.Model.Furniture;
using Models.Model.FurnitureDescription;

namespace Models.Builder
{
    public class Builder : IBuilder
    {
        private readonly IBuilderGrid _grid;
        private readonly IBuilderWalls _walls;
        private readonly IBuilderFurnitures _furnitures;
        private readonly IBuilderSettingsDescription _builderSettings;

        // PORTED_RVA: 0x8b03cd0
        public int Width => _grid.Width;

        // PORTED_RVA: 0x8b03d70
        public int Height => _grid.Height;

        // PORTED_RVA: 0x8b03e14
        public float StartX => _grid.StartX;

        // PORTED_RVA: 0x8b03eb8
        public float StartY => _grid.StartY;

        // PORTED_RVA: 0x8b03f5c
        public float CellSize => _grid.CellSize;

        // PORTED_RVA: 0x8b03ba4
        public Builder(IBuilderGrid grid, IBuilderWalls walls, IBuilderFurnitures furnitures, IBuilderSettingsDescription builderSettings)
        {
            if (grid == null)
            {
                throw new ArgumentException("wrong grid argument");
            }
            if (walls == null)
            {
                throw new ArgumentException("wrong walls argument");
            }
            if (furnitures == null)
            {
                throw new ArgumentException("wrong furnitures argument");
            }
            if (builderSettings == null)
            {
                throw new ArgumentException("wrong builderSettings argument");
            }

            _grid = grid;
            _walls = walls;
            _furnitures = furnitures;
            _builderSettings = builderSettings;
        }

        // PORTED_RVA: 0x8b04000
        public bool IsBuilderEntity(IEntityDescription entityDescription)
        {
            return _builderSettings.IsBuilderEntity(entityDescription);
        }

        // PORTED_RVA: 0x8b040ac
        public void GetCellIndexesByPosition(Vector2D position, out int x, out int y)
        {
            _grid.GetCellIndexesByPosition(position, out x, out y);
        }

        // PORTED_RVA: 0x8b04180
        public Vector2D GetCellCenterPosition(int x, int y)
        {
            return _grid.GetCellCenterPosition(x, y);
        }

        // PORTED_RVA: 0x8b0423c
        public bool IsFreeBuilderGridCell(IBuilderLayerDescription layer, int x, int y)
        {
            if (!IsCellInsideGrid(x, y))
            {
                return false;
            }
            return _grid.IsFree(layer, new Int2(x, y), Int2.One);
        }

        // PORTED_RVA: 0x8b044b8
        public bool IsFreeBuilderGridCell(IBuilderLayerDescription layer, Int2 position, Int2 size, int ignoreFurnitureEntityIndex)
        {
            if (!IsAreaInsideGrid(position.x, position.y, size.x, size.y))
            {
                return false;
            }
            return _grid.IsFree(layer, position, size, ignoreFurnitureEntityIndex);
        }

        // PORTED_RVA: 0x8b04634
        public bool IsLockedBuilderGridCell(int x, int y)
        {
            return _grid.IsLocked(x, y);
        }

        // PORTED_RVA: 0x8b046f0
        public bool TryGetFurnitureEntityIndexByGridPosition(IBuilderLayerDescription layer, int x, int y, out int furnitureEntityIndex)
        {
            return _grid.TryGetId(layer, x, y, out furnitureEntityIndex);
        }

        // PORTED_RVA: 0x8b047c4
        public void SetFurniture(IFurniture furniture)
        {
            _furnitures.SetFurniture(furniture);
        }

        // PORTED_RVA: 0x8b04870
        public void UnsetFurniture()
        {
            _furnitures.UnsetFurniture();
        }

        // PORTED_RVA: 0x8b04914
        public void OccupyFurniture(IFurnitureDescription furniture, int furnitureEntityIndex, Int2 position, Int2 size, int state)
        {
            if (furniture.OccupyGrid)
            {
                _grid.Occupy(furniture.Layer, furnitureEntityIndex, position, size);
            }
            IBuilderFurnitureStateDescription stateDesc = furniture.States[state];
            if (stateDesc.IsNeedWall() && furniture.OccupyWall)
            {
                _walls.Occupy(furnitureEntityIndex, _walls.CalculateWallsIndexes(position.x, position.y, size.x, size.y, stateDesc.WallSide));
            }
        }

        // PORTED_RVA: 0x8b04df4
        public void FreeFurniture(IFurnitureDescription furniture, int furnitureEntityIndex, int state)
        {
            if (furniture.OccupyGrid)
            {
                _grid.Free(furniture.Layer, furnitureEntityIndex);
            }
            if (furniture.States[state].IsNeedWall() && furniture.OccupyWall)
            {
                _walls.Free(furnitureEntityIndex);
            }
        }

        // PORTED_RVA: 0x8b051d4
        public bool CheckGridBuildFurniture(IFurnitureDescription furniture, int x, int y, int state)
        {
            IBuilderFurnitureStateDescription stateDesc = furniture.States[state];
            Int2 position = new Int2(x, y);
            Int2 size = stateDesc.Size;
            if (!IsAreaInsideGrid(x, y, size.x, size.y) || !IsGridUnlocked(x, y, size.x, size.y))
            {
                return false;
            }
            if (!furniture.OccupyGrid)
            {
                return true;
            }
            return _grid.IsFree(furniture.Layer, position, size);
        }

        // PORTED_RVA: 0x8b0568c
        public bool CheckWallsBuildFurniture(IFurnitureDescription furniture, int x, int y, int state)
        {
            return CheckWallsBuildFurniture(furniture, x, y, state, -1);
        }

        // PORTED_RVA: 0x8b05ed0
        public bool CheckCollisionsBuildFurniture(IFurnitureDescription furniture, int x, int y, int state)
        {
            return CheckCollisionsCommon(furniture, x, y, state);
        }

        // PORTED_RVA: 0x8b05694
        public bool CheckWallsBuildFurniture(IFurnitureDescription furniture, int x, int y, int state, int furnitureEntityIndex)
        {
            IBuilderFurnitureStateDescription stateDesc = furniture.States[state];
            if (!stateDesc.IsNeedWall())
            {
                return true;
            }
            Int2 size = stateDesc.Size;
            foreach (int wallIndex in _walls.CalculateWallsIndexes(x, y, size.x, size.y, stateDesc.WallSide))
            {
                if (!_walls.ContainsWall(wallIndex))
                {
                    return false;
                }
                if (!_walls.IsWallAvailable(wallIndex))
                {
                    return false;
                }
                if (furniture.NeedVisibleWall && !_walls.IsWallVisible(wallIndex))
                {
                    return false;
                }
                if (furniture.OccupyWall && !_walls.IsWallFree(wallIndex, furnitureEntityIndex))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8b05ed4
        private bool CheckCollisionsCommon(IFurnitureDescription furniture, int x, int y, int state)
        {
            Int2 size = furniture.States[state].Size;
            int maxX = x + size.x - 1;
            int maxY = y + size.y - 1;
            for (int cx = x; cx < maxX; cx++)
            {
                for (int cy = y; cy < maxY; cy++)
                {
                    if (ContainsWallCollisionBetweenCells(cx, cy, cx + 1, cy))
                    {
                        return false;
                    }
                    if (ContainsWallCollisionBetweenCells(cx, cy, cx, cy + 1))
                    {
                        return false;
                    }
                }
            }
            for (int cx = x; cx < maxX; cx++)
            {
                if (ContainsWallCollisionBetweenCells(cx, maxY, cx + 1, maxY))
                {
                    return false;
                }
            }
            for (int cy = y; cy < maxY; cy++)
            {
                if (ContainsWallCollisionBetweenCells(maxX, cy, maxX, cy + 1))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8b06198
        public bool ContainsWallCollisionBetweenCells(int x1, int y1, int x2, int y2)
        {
            int dx = x2 - x1;
            int dy = y2 - y1;
            if ((dx == 0) == (dy == 0) || Math.Abs(dx) > 1 || Math.Abs(dy) > 1)
            {
                throw new ArgumentException("wrong use");
            }
            int localWallIndex = GetLocalWallIndexByDirection(dx, dy);
            int wallIndex1 = _walls.CalculateWallsIndexes(x1, y1, 1, 1, localWallIndex).First();
            if (IsCellInsideGrid(x1, y1) && _walls.ContainsWall(wallIndex1))
            {
                return true;
            }
            int oppositeWallIndex = GetOpositeLocalWallIndexSide(localWallIndex);
            int wallIndex2 = _walls.CalculateWallsIndexes(x2, y2, 1, 1, oppositeWallIndex).First();
            if (IsCellInsideGrid(x2, y2) && _walls.ContainsWall(wallIndex2))
            {
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x8b064f4
        private int GetLocalWallIndexByDirection(int dx, int dy)
        {
            if (dx == 0 && dy < 0)
            {
                return 2;
            }
            if (dx == 0 && dy > 0)
            {
                return 3;
            }
            if (dx < 0 && dy == 0)
            {
                return 0;
            }
            if (dx > 0 && dy == 0)
            {
                return 1;
            }
            throw new ArgumentException("wrong use");
        }

        // PORTED_RVA: 0x8b06588
        private int GetOpositeLocalWallIndexSide(int localWallIndex)
        {
            switch (localWallIndex)
            {
                case 0:
                    return 1;
                case 1:
                    return 0;
                case 2:
                    return 3;
                case 3:
                    return 2;
                default:
                    throw new ArgumentException("wrong use");
            }
        }

        // PORTED_RVA: 0x8b045d4
        private bool IsAreaInsideGrid(int x, int y, int sizeX, int sizeY)
        {
            return IsCellInsideGrid(x, y) && IsCellInsideGrid(x + sizeX - 1, y + sizeY - 1);
        }

        // PORTED_RVA: 0x8b04378
        private bool IsCellInsideGrid(int x, int y)
        {
            return x >= 0 && x < _grid.Width && y >= 0 && y < _grid.Height;
        }

        // PORTED_RVA: 0x8b05568
        private bool IsGridUnlocked(int x, int y, int sizeX, int sizeY)
        {
            for (int cy = y; cy < y + sizeY; cy++)
            {
                for (int cx = x; cx < x + sizeX; cx++)
                {
                    if (_grid.IsLocked(cx, cy))
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
