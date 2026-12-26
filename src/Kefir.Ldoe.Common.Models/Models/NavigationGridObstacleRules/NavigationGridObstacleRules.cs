// PORTED_CLASS: Models.NavigationGridObstacleRules.NavigationGridObstacleRules
using System.Collections.Generic;
using Models.Model.GridObstacleCellDescription;
using Models.Model.GridObstacleDescription;
using Models.NavigationGrid.NavGrid;
using Models.NavigationGrid.NavGridColorsData;

namespace Models.NavigationGridObstacleRules
{
    public class NavigationGridObstacleRules : INavigationGridObstacleRules
    {
        // PORTED_RVA: 0x8b0bcf8
        public void AddObstacleByCellIndex(INavGrid navGrid, IGridObstacleDescription obstacle, int cellIndex, ObstacleLayer layer)
        {
            navGrid.GetCellIndexes(cellIndex, out int xIndex, out int yIndex);
            AddColor(navGrid, GetNodesForColor(navGrid, obstacle, xIndex, yIndex), layer);
        }

        // PORTED_RVA: 0x8b0be28
        public void RemoveObstacleByCellIndex(INavGrid navGrid, IGridObstacleDescription obstacle, int cellIndex, ObstacleLayer layer)
        {
            navGrid.GetCellIndexes(cellIndex, out int xIndex, out int yIndex);
            RemoveColor(navGrid, GetNodesForColor(navGrid, obstacle, xIndex, yIndex), layer);
        }

        // PORTED_RVA: 0x8b0bdf4
        public void AddObstacleByCellPosition(INavGrid navGrid, IGridObstacleDescription obstacle, int cellPositionX, int cellPositionY, ObstacleLayer layer)
        {
            AddColor(navGrid, GetNodesForColor(navGrid, obstacle, cellPositionX, cellPositionY), layer);
        }

        // PORTED_RVA: 0x8b0bf24
        public void RemoveObstacleByCellPosition(INavGrid navGrid, IGridObstacleDescription obstacle, int cellPositionX, int cellPositionY, ObstacleLayer layer)
        {
            RemoveColor(navGrid, GetNodesForColor(navGrid, obstacle, cellPositionX, cellPositionY), layer);
        }

        // PORTED_RVA: 0x8b0c588
        public void AddObstacleByNode(INavGrid navGrid, int cellIndex, byte nodeIndex, ObstacleLayer layer)
        {
            navGrid.AddColor(cellIndex, nodeIndex, layer);
        }

        // PORTED_RVA: 0x8b0c648
        public void RemoveObstacleByNode(INavGrid navGrid, int cellIndex, byte nodeIndex, ObstacleLayer layer)
        {
            navGrid.RemoveColor(cellIndex, nodeIndex, layer);
        }

        // PORTED_RVA: 0x8b0c020
        private void AddColor(INavGrid navGrid, IEnumerable<(int, byte)> nodesForColor, ObstacleLayer layer)
        {
            foreach (var (cellIndex, nodeIndex) in nodesForColor)
            {
                AddObstacleByNode(navGrid, cellIndex, nodeIndex, layer);
            }
        }

        // PORTED_RVA: 0x8b0c2d4
        private void RemoveColor(INavGrid navGrid, IEnumerable<(int, byte)> nodesForColor, ObstacleLayer layer)
        {
            foreach (var (cellIndex, nodeIndex) in nodesForColor)
            {
                RemoveObstacleByNode(navGrid, cellIndex, nodeIndex, layer);
            }
        }

        // PORTED_RVA: 0x8b0bf58
        private IEnumerable<(int, byte)> GetNodesForColor(INavGrid navGrid, IGridObstacleDescription obstacle, int obstaclePositionX, int obstaclePositionY)
        {
            foreach (IGridObstacleCellDescription cell in obstacle.Cells)
            {
                int xIndex = cell.OffsetX + obstaclePositionX;
                int yIndex = cell.OffsetY + obstaclePositionY;
                if (xIndex >= 0 && yIndex >= 0 && xIndex < navGrid.Width && yIndex < navGrid.Height)
                {
                    int cellIndex = navGrid.GetCellIndex(xIndex, yIndex);
                    foreach (byte nodeIndex in GetNodeIndexes(cell.Mask))
                    {
                        yield return (cellIndex, nodeIndex);
                    }
                }
            }
        }

        // PORTED_RVA: 0x8b0c73c
        private IEnumerable<byte> GetNodeIndexes(int mask)
        {
            for (byte b = 0; b < 4; b++)
            {
                if (((mask >> (int)b) & 1) != 0)
                {
                    yield return b;
                }
            }
        }

        // PORTED_RVA: 0x8b0c7e4
        public NavigationGridObstacleRules()
        {
        }
    }
}
