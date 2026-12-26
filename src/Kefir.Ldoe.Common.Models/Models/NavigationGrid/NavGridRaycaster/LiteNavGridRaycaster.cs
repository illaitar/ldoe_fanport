// PORTED_CLASS: Models.NavigationGrid.NavGridRaycaster.LiteNavGridRaycaster
using System;
using Models.Maths;
using Models.NavigationGrid.NavGrid;
using Models.NavigationGrid.NavGridColorsData;
using Models.NavigationGrid.Utils;

namespace Models.NavigationGrid.NavGridRaycaster
{
    public class LiteNavGridRaycaster : INavGridRaycaster
    {
        private readonly INavGrid _navGrid;
        private readonly int _maxIterations;
        private readonly int _gridWidth;
        private readonly int _gridHeight;
        private readonly float _gridStartX;
        private readonly float _gridStartY;
        private readonly float _gridCellSize;
        private readonly int _cellIndexesCount;

        // PORTED_RVA: 0x8b0f490
        public LiteNavGridRaycaster(INavGrid navGrid, int maxIterations)
        {
            if (navGrid == null)
            {
                throw new ArgumentException("wrong navGrid argument");
            }
            if (maxIterations <= 0)
            {
                throw new ArgumentException("wrong maxIterations argument");
            }
            _navGrid = navGrid;
            _maxIterations = maxIterations;
            _gridWidth = navGrid.Width;
            _gridHeight = navGrid.Height;
            _gridStartX = navGrid.StartX;
            _gridStartY = navGrid.StartY;
            _gridCellSize = navGrid.CellSize;
            _cellIndexesCount = _gridWidth * _gridHeight;
        }

        // PORTED_RVA: 0x8b0f760
        public NavGridRaycastResult Raycast(Vector2D position, int cellIndex, byte nodeIndex, Vector2D target, bool ignoreTriangles, byte ignoreNodeIndex, ObstacleLayer layerMask = ObstacleLayer.All)
        {
            if (IsCellOutsideGrid(cellIndex) || IsCellObstacle(cellIndex, layerMask))
            {
                return BuildRaycastResult(position, cellIndex, nodeIndex, true, true, Vector2D.Zero, nodeIndex);
            }
            _navGrid.GetCellIndexes(cellIndex, out int xIndex, out int yIndex);
            Vector2D dir = target - position;
            int stepX = dir.x > 0f ? 1 : -1;
            int offsetX = dir.x > 0f ? 1 : 0;
            float invDirX = dir.x == 0f ? float.PositiveInfinity : 1f / dir.x;
            int stepY = dir.y > 0f ? 1 : -1;
            int offsetY = dir.y > 0f ? 1 : 0;
            float invDirY = dir.y == 0f ? float.PositiveInfinity : 1f / dir.y;
            float maxDistX = Math.Abs(dir.x);
            float maxDistY = Math.Abs(dir.y);
            float traveledX = 0f;
            float traveledY = 0f;
            int iter = 0;
            Vector2D currentPos = position;
            bool isContact = false;
            Vector2D contactAlign = Vector2D.Zero;
            while (traveledX < maxDistX || traveledY < maxDistY)
            {
                float boundaryX = _gridStartX + _gridCellSize * (float)(xIndex + offsetX);
                float boundaryY = _gridStartY + _gridCellSize * (float)(yIndex + offsetY);
                float tX = Math.Abs((boundaryX - currentPos.x) * invDirX);
                float tY = Math.Abs((boundaryY - currentPos.y) * invDirY);
                if (float.IsNaN(tX))
                {
                    tX = float.PositiveInfinity;
                }
                if (float.IsNaN(tY))
                {
                    tY = float.PositiveInfinity;
                }
                float hitX = currentPos.x + dir.x * tY;
                float hitY = currentPos.y + dir.y * tX;
                float nextX = tX < tY ? boundaryX : hitX;
                float nextY = tX < tY ? hitY : boundaryY;
                traveledX += Math.Abs(nextX - currentPos.x);
                traveledY += Math.Abs(nextY - currentPos.y);
                if (traveledX >= maxDistX && traveledY >= maxDistY)
                {
                    currentPos = target;
                    break;
                }
                int nextCellX = xIndex + (tX < tY ? stepX : 0);
                int nextCellY = yIndex + (tX < tY ? 0 : stepY);
                if (IsCellOutsideGrid(nextCellX, nextCellY) || IsCellObstacle(nextCellX, nextCellY, layerMask))
                {
                    if (tX < tY)
                    {
                        currentPos = new Vector2D(boundaryX, hitY);
                        contactAlign = dir.x > 0f ? Vector2D.Up : Vector2D.Down;
                    }
                    else
                    {
                        currentPos = new Vector2D(hitX, boundaryY);
                        contactAlign = dir.y > 0f ? Vector2D.Left : Vector2D.Right;
                    }
                    isContact = true;
                    break;
                }
                currentPos = new Vector2D(nextX, nextY);
                xIndex = nextCellX;
                yIndex = nextCellY;
                iter++;
                if (iter >= _maxIterations)
                {
                    break;
                }
            }
            int resultCellIndex = _navGrid.GetCellIndex(xIndex, yIndex);
            byte resultNodeIndex = _navGrid.GetNodeIndexByPosition(currentPos.x, currentPos.y, resultCellIndex);
            return BuildRaycastResult(currentPos, resultCellIndex, resultNodeIndex, isContact, false, contactAlign, resultNodeIndex);
        }

        // PORTED_RVA: 0x8b0fd68
        private bool IsCellOutsideGrid(int cellIndex)
        {
            if (cellIndex < 0)
            {
                return true;
            }
            return cellIndex >= _cellIndexesCount;
        }

        // PORTED_RVA: 0x8b0fe68
        private bool IsCellOutsideGrid(int cellIndexX, int cellIndexY)
        {
            if (cellIndexX < 0 || cellIndexY < 0 || cellIndexX >= _gridWidth)
            {
                return true;
            }
            return cellIndexY >= _gridHeight;
        }

        // PORTED_RVA: 0x8b0fd84
        private bool IsCellObstacle(int cellIndex, ObstacleLayer layerMask)
        {
            return _navGrid.IsCellColored(cellIndex, layerMask);
        }

        // PORTED_RVA: 0x8b0fe9c
        private bool IsCellObstacle(int cellIndexX, int cellIndexY, ObstacleLayer layerMask)
        {
            int cellIndex = _navGrid.GetCellIndex(cellIndexX, cellIndexY);
            return _navGrid.IsCellColored(cellIndex, layerMask);
        }

        // PORTED_RVA: 0x8b0fe40
        private NavGridRaycastResult BuildRaycastResult(Vector2D position, int cellIndex, byte nodeIndex, bool isContact, bool isContactStop, Vector2D contactAlign, byte contactNode)
        {
            return new NavGridRaycastResult(position, cellIndex, nodeIndex, isContact, isContactStop, contactAlign, contactNode);
        }
    }
}
