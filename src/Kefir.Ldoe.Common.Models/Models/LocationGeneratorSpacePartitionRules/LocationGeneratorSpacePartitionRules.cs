// PORTED_CLASS: Models.LocationGeneratorSpacePartitionRules.LocationGeneratorSpacePartitionRules
using System;
using Models.Maths;

namespace Models.LocationGeneratorSpacePartitionRules
{
    public class LocationGeneratorSpacePartitionRules : ILocationGeneratorSpacePartitionRules
    {
        private readonly int _layersCount;
        private readonly Vector2D _start;
        private readonly Vector2D _size;

        // PORTED_RVA: 0x8c0d824
        public LocationGeneratorSpacePartitionRules(int layersCount, Vector2D start, Vector2D size)
        {
            _layersCount = layersCount;
            _start = start;
            _size = size;
        }

        // PORTED_RVA: 0x8c0d874
        public int GetLayerIndex(Vector2D objectSize)
        {
            if (objectSize.x < 0f || objectSize.y < 0f)
            {
                throw new ArgumentException("objectSize argument is wrong");
            }

            Vector2D cellSize = GetCellSize(_size, _layersCount - 1);
            for (int i = _layersCount - 1; i >= 0; i--)
            {
                if (objectSize.x <= cellSize.x && objectSize.y <= cellSize.y)
                {
                    return i;
                }
                cellSize *= 2f;
            }
            return -1;
        }

        // PORTED_RVA: 0x8c0da14
        public AARect2D GetCellArea(int layerIndex, int cellId)
        {
            if (layerIndex < 0 || layerIndex >= _layersCount)
            {
                throw new ArgumentException("wrong layerIndex argument");
            }
            int cellsCount = GetCellsCountInLayer(layerIndex);
            if (cellId < 0 || cellId >= cellsCount)
            {
                throw new ArgumentException("wrong cellId argument");
            }

            Vector2D start = _start;
            Vector2D size = _size;
            int offset = 0;
            for (int i = layerIndex; i > 0; i--)
            {
                cellsCount >>= 2;
                int quadrant = (cellId - offset) / cellsCount;
                offset += quadrant * cellsCount;
                size *= 0.5f;
                start += size * new Vector2D(quadrant % 2, quadrant / 2);
            }
            return new AARect2D(start, start + size);
        }

        // PORTED_RVA: 0x8c0dc28
        public void SpacePartitionTreeIterating(Func<int, int, Vector2D, Vector2D, bool> nodeCheck, Action<int, int, Vector2D, Vector2D> nodeAction)
        {
            if (nodeCheck == null)
            {
                throw new ArgumentException("nodeCheck argument is null");
            }
            if (nodeAction == null)
            {
                throw new ArgumentException("nodeAction argument is null");
            }
            SpacePartitionTreeNodeIteration(0, 0, _start, _size, nodeCheck, nodeAction, _layersCount);
        }

        // PORTED_RVA: 0x8c0dcc0
        private void SpacePartitionTreeNodeIteration(int treeNode, int layerIndex, Vector2D nodeStart, Vector2D nodeSize, Func<int, int, Vector2D, Vector2D, bool> nodeCheck, Action<int, int, Vector2D, Vector2D> nodeAction, int layersCount)
        {
            if (!nodeCheck(treeNode, layerIndex, nodeStart, nodeSize))
            {
                return;
            }
            nodeAction(treeNode, layerIndex, nodeStart, nodeSize);
            int nextLayer = layerIndex + 1;
            if (nextLayer >= layersCount)
            {
                return;
            }

            Vector2D childSize = nodeSize * 0.5f;
            Vector2D start1 = nodeStart + childSize * Vector2D.Right;
            Vector2D start2 = nodeStart + childSize * Vector2D.Up;
            Vector2D start3 = nodeStart + childSize;

            SpacePartitionTreeNodeIteration(treeNode << 2, nextLayer, nodeStart, childSize, nodeCheck, nodeAction, layersCount);
            SpacePartitionTreeNodeIteration((treeNode << 2) | 1, nextLayer, start1, childSize, nodeCheck, nodeAction, layersCount);
            SpacePartitionTreeNodeIteration((treeNode << 2) | 2, nextLayer, start2, childSize, nodeCheck, nodeAction, layersCount);
            SpacePartitionTreeNodeIteration((treeNode << 2) | 3, nextLayer, start3, childSize, nodeCheck, nodeAction, layersCount);
        }

        // PORTED_RVA: 0x8c0d99c
        private Vector2D GetCellSize(Vector2D spacePartitionSize, int layerIndex)
        {
            return spacePartitionSize / (1 << layerIndex);
        }

        // PORTED_RVA: 0x8c0dc18
        private int GetCellsCountInLayer(int layerIndex)
        {
            return 1 << (layerIndex * 2);
        }
    }
}
