// PORTED_CLASS: Models.NavigationGrid.NavGridColorsData.NavGridColorsData
using System;

namespace Models.NavigationGrid.NavGridColorsData
{
    public class NavGridColorsData : INavGridColorsData
    {
        private readonly int _nodesPerCell;
        private readonly int _length;
        private readonly int _nodeCount;
        private readonly byte[][] _layers;

        // PORTED_RVA: 0x8b11a94
        public NavGridColorsData(int width, int height, byte nodesPerCell)
        {
            if (width <= 0)
            {
                throw new ArgumentException("wrong width argument");
            }
            if (height <= 0)
            {
                throw new ArgumentException("wrong height argument");
            }
            if (nodesPerCell == 0)
            {
                throw new ArgumentException("wrong nodesPerCell argument");
            }
            _nodesPerCell = nodesPerCell;
            _length = width * height;
            _nodeCount = width * height * nodesPerCell;
            _layers = new byte[8][];
        }

        // PORTED_RVA: 0x8b11bc0
        public bool IsCellColored(int cellIndex, ObstacleLayer layerMask = ObstacleLayer.All)
        {
            for (byte b = 0; b < _nodesPerCell; b++)
            {
                if (!IsNodeColored(cellIndex, b, layerMask))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8b11c2c
        public bool IsNodeColored(int cellIndex, byte nodeIndex, ObstacleLayer layerMask = ObstacleLayer.All)
        {
            int nodeDataIndex = GetNodeDataIndex(cellIndex, nodeIndex);
            for (int i = 0; i < 8; i++)
            {
                if ((layerMask & ObstacleLayerUtils.FromIndex(i)) != ObstacleLayer.None)
                {
                    byte[] array = _layers[i];
                    if (array != null && array[nodeDataIndex] != 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8b11d6c
        public void AddColor(int cellIndex, byte nodeIndex, ObstacleLayer layer)
        {
            int num = ObstacleLayerUtils.ToIndex(layer);
            if (num < 0 || num >= 8)
            {
                throw new ArgumentException("Invalid layer: must be a single layer, not a mask");
            }
            if (_layers[num] == null)
            {
                _layers[num] = new byte[_nodeCount];
            }
            int nodeDataIndex = GetNodeDataIndex(cellIndex, nodeIndex);
            byte[] array = _layers[num];
            if (array[nodeDataIndex] == byte.MaxValue)
            {
                throw new OverflowException("colorCounter > MaxValue");
            }
            array[nodeDataIndex]++;
        }

        // PORTED_RVA: 0x8b11f4c
        public void RemoveColor(int cellIndex, byte nodeIndex, ObstacleLayer layer)
        {
            int nodeDataIndex = GetNodeDataIndex(cellIndex, nodeIndex);
            int num = ObstacleLayerUtils.ToIndex(layer);
            if (num < 0 || num >= 8)
            {
                throw new ArgumentException("Invalid layer: must be a single layer, not a mask");
            }
            byte[] array = _layers[num];
            if (array == null)
            {
                throw new OverflowException("colorCounter < 0 (layer not initialized)");
            }
            if (array[nodeDataIndex] == 0)
            {
                throw new OverflowException("colorCounter < 0");
            }
            array[nodeDataIndex]--;
        }

        // PORTED_RVA: 0x8b11cc0
        private int GetNodeDataIndex(int cellIndex, byte nodeIndex)
        {
            if (cellIndex < 0 || cellIndex >= _length)
            {
                throw new IndexOutOfRangeException("wrong cellIndex");
            }
            if (nodeIndex >= _nodesPerCell)
            {
                throw new IndexOutOfRangeException("wrong nodeIndex");
            }
            return cellIndex * _nodesPerCell + nodeIndex;
        }
    }
}
