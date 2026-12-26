// PORTED_CLASS: Models.NavigationGrid.NavGrid.NavGrid
using System.Collections.Generic;
using Models.Maths;
using Models.NavigationGrid.NavGridColorsData;
using Models.NavigationGrid.NavGridRules;
using Models.NavigationGrid.NavGridSettings;
using Models.NavigationGrid.Utils;

namespace Models.NavigationGrid.NavGrid
{
    public class NavGrid : INavGrid
    {
        private readonly INavGridSettings _settings;
        private readonly INavGridRules _rules;
        private readonly INavGridColorsData _colorsData;

        // PORTED_RVA: 0x8b120d8
        public int Width => _settings.Width;

        // PORTED_RVA: 0x8b12178
        public int Height => _settings.Height;

        // PORTED_RVA: 0x8b1221c
        public float CellSize => _settings.CellSize;

        // PORTED_RVA: 0x8b122c0
        public float StartX => _settings.StartX;

        // PORTED_RVA: 0x8b12364
        public float StartY => _settings.StartY;

        // PORTED_RVA: 0x8b12408
        public byte NodesPerCell => _rules.NodesPerCell;

        // PORTED_RVA: 0x8b12078
        public NavGrid(INavGridSettings settings, INavGridRules rules, INavGridColorsData colorsData)
        {
            _settings = settings;
            _rules = rules;
            _colorsData = colorsData;
        }

        // PORTED_RVA: 0x8b124a8
        public int GetCellIndex(int xIndex, int yIndex)
        {
            return _rules.GetCellIndex(xIndex, yIndex);
        }

        // PORTED_RVA: 0x8b12564
        public int GetCellIndexByPosition(float x, float y, string debugInfo = "")
        {
            return _rules.GetCellIndexByPosition(x, y, debugInfo);
        }

        // PORTED_RVA: 0x8b12628
        public void GetCellIndexes(int cellIndex, out int xIndex, out int yIndex)
        {
            _rules.GetCellIndexes(cellIndex, out xIndex, out yIndex);
        }

        // PORTED_RVA: 0x8b126ec
        public void GetCellIndexesByPosition(float x, float y, out int xIndex, out int yIndex)
        {
            _rules.GetCellIndexesByPosition(x, y, out xIndex, out yIndex, "");
        }

        // PORTED_RVA: 0x8b127dc
        public byte GetNodeIndexByPosition(float x, float y, int cellIndex)
        {
            return _rules.GetNodeIndexByPosition(x, y, cellIndex);
        }

        // PORTED_RVA: 0x8b128a0
        public void GetNodeConnections(NavGridNodePosition nodePosition, IList<NavGridNodePosition> nodeConnections)
        {
            _rules.GetNodeConnections(nodePosition, nodeConnections);
        }

        // PORTED_RVA: 0x8b12964
        public Vector2D GetConnectionNormal(NavGridNodePosition nodePosition, NavGridNodePosition connectionNodePosition)
        {
            return _rules.GetConnectionNormal(nodePosition, connectionNodePosition);
        }

        // PORTED_RVA: 0x8b12a38
        public Vector2D GetConnectionAlign(NavGridNodePosition nodePosition, NavGridNodePosition connectionNodePosition)
        {
            return _rules.GetConnectionAlign(nodePosition, connectionNodePosition);
        }

        // PORTED_RVA: 0x8b12b0c
        public void GetConnectionSector(NavGridNodePosition nodePosition, NavGridNodePosition connectionNodePosition, out Vector2D a, out Vector2D b)
        {
            _rules.GetConnectionSector(nodePosition, connectionNodePosition, out a, out b);
        }

        // PORTED_RVA: 0x8b12bf8
        public bool IsCellColored(int cellIndex, ObstacleLayer layerMask = ObstacleLayer.All)
        {
            return _colorsData.IsCellColored(cellIndex, layerMask);
        }

        // PORTED_RVA: 0x8b12cb0
        public bool IsNodeColored(int cellIndex, byte nodeIndex, ObstacleLayer layerMask = ObstacleLayer.All)
        {
            return _colorsData.IsNodeColored(cellIndex, nodeIndex, layerMask);
        }

        // PORTED_RVA: 0x8b12d74
        public void AddColor(int cellIndex, byte nodeIndex, ObstacleLayer layer)
        {
            _colorsData.AddColor(cellIndex, nodeIndex, layer);
        }

        // PORTED_RVA: 0x8b12e38
        public void RemoveColor(int cellIndex, byte nodeIndex, ObstacleLayer layer)
        {
            _colorsData.RemoveColor(cellIndex, nodeIndex, layer);
        }
    }
}
