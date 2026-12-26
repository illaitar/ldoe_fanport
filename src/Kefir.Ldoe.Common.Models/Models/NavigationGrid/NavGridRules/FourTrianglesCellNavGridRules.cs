// PORTED_CLASS: Models.NavigationGrid.NavGridRules.FourTrianglesCellNavGridRules
using System;
using System.Collections.Generic;
using Models.Maths;
using Models.NavigationGrid.Utils;

namespace Models.NavigationGrid.NavGridRules
{
    public class FourTrianglesCellNavGridRules : INavGridRules
    {
        internal struct NodeConnectionRule
        {
            private readonly int _connectionCellIndexOffsetX;
            private readonly int _connectionCellIndexOffsetY;
            private readonly byte _connectionNodeIndex;

            // PORTED_RVA: 0x8b0e424
            public NodeConnectionRule(int connectionCellIndexOffsetX, int connectionCellIndexOffsetY, byte connectionNodeIndex)
            {
                _connectionCellIndexOffsetX = connectionCellIndexOffsetX;
                _connectionCellIndexOffsetY = connectionCellIndexOffsetY;
                _connectionNodeIndex = connectionNodeIndex;
            }

            // PORTED_RVA: 0x8b0ed6c
            public NavGridNodePosition GetConnectionNodePosition(NavGridNodePosition nodePosition)
            {
                return new NavGridNodePosition(nodePosition.CellIndexX + _connectionCellIndexOffsetX, nodePosition.CellIndexY + _connectionCellIndexOffsetY, _connectionNodeIndex);
            }
        }

        private readonly int _width;
        private readonly int _height;
        private readonly float _cellSize;
        private readonly int _length;
        private readonly float _startX;
        private readonly float _startY;
        private readonly float _endX;
        private readonly float _endY;
        private readonly float _cellSizeModifier;
        private readonly IDictionary<byte, List<NodeConnectionRule>> _nodeConnectionsRules = new Dictionary<byte, List<NodeConnectionRule>>
        {
            {
                0,
                new List<NodeConnectionRule>
                {
                    new NodeConnectionRule(-1, 0, 1),
                    new NodeConnectionRule(0, 0, 2),
                    new NodeConnectionRule(0, 0, 3)
                }
            },
            {
                1,
                new List<NodeConnectionRule>
                {
                    new NodeConnectionRule(1, 0, 0),
                    new NodeConnectionRule(0, 0, 2),
                    new NodeConnectionRule(0, 0, 3)
                }
            },
            {
                2,
                new List<NodeConnectionRule>
                {
                    new NodeConnectionRule(0, 0, 0),
                    new NodeConnectionRule(0, 0, 1),
                    new NodeConnectionRule(0, -1, 3)
                }
            },
            {
                3,
                new List<NodeConnectionRule>
                {
                    new NodeConnectionRule(0, 0, 0),
                    new NodeConnectionRule(0, 0, 1),
                    new NodeConnectionRule(0, 1, 2)
                }
            }
        };
        private readonly IDictionary<byte, IDictionary<byte, Vector2D>> _connectionNormals = new Dictionary<byte, IDictionary<byte, Vector2D>>
        {
            {
                0,
                new Dictionary<byte, Vector2D>
                {
                    { 2, new Vector2D(-0.7071068f, 0.7071068f) },
                    { 3, new Vector2D(-0.7071068f, -0.7071068f) },
                    { 1, new Vector2D(1f, 0f) }
                }
            },
            {
                1,
                new Dictionary<byte, Vector2D>
                {
                    { 2, new Vector2D(0.7071068f, 0.7071068f) },
                    { 3, new Vector2D(0.7071068f, -0.7071068f) },
                    { 0, new Vector2D(-1f, 0f) }
                }
            },
            {
                2,
                new Dictionary<byte, Vector2D>
                {
                    { 0, new Vector2D(0.7071068f, -0.7071068f) },
                    { 1, new Vector2D(-0.7071068f, -0.7071068f) },
                    { 3, new Vector2D(0f, 1f) }
                }
            },
            {
                3,
                new Dictionary<byte, Vector2D>
                {
                    { 0, new Vector2D(0.7071068f, 0.7071068f) },
                    { 1, new Vector2D(-0.7071068f, 0.7071068f) },
                    { 2, new Vector2D(0f, -1f) }
                }
            }
        };
        private readonly IDictionary<byte, IDictionary<byte, Vector2D>> _connectionAligns = new Dictionary<byte, IDictionary<byte, Vector2D>>
        {
            {
                0,
                new Dictionary<byte, Vector2D>
                {
                    { 2, new Vector2D(0.7071068f, 0.7071068f) },
                    { 3, new Vector2D(-0.7071068f, 0.7071068f) },
                    { 1, new Vector2D(0f, -1f) }
                }
            },
            {
                1,
                new Dictionary<byte, Vector2D>
                {
                    { 2, new Vector2D(0.7071068f, -0.7071068f) },
                    { 3, new Vector2D(-0.7071068f, -0.7071068f) },
                    { 0, new Vector2D(0f, 1f) }
                }
            },
            {
                2,
                new Dictionary<byte, Vector2D>
                {
                    { 0, new Vector2D(-0.7071068f, -0.7071068f) },
                    { 1, new Vector2D(-0.7071068f, 0.7071068f) },
                    { 3, new Vector2D(1f, 0f) }
                }
            },
            {
                3,
                new Dictionary<byte, Vector2D>
                {
                    { 0, new Vector2D(0.7071068f, -0.7071068f) },
                    { 1, new Vector2D(0.7071068f, 0.7071068f) },
                    { 2, new Vector2D(-1f, 0f) }
                }
            }
        };

        // PORTED_RVA: 0x8b0e430
        public byte NodesPerCell => 4;

        // PORTED_RVA: 0x8b0d65c
        public FourTrianglesCellNavGridRules(int width, int height, float cellSize, float startX, float startY)
        {
            if (width <= 0)
            {
                throw new ArgumentException("wrong width argument");
            }
            if (height <= 0)
            {
                throw new ArgumentException("wrong height argument");
            }
            if (cellSize <= 0f)
            {
                throw new ArgumentException("wrong cellSize argument");
            }
            _cellSize = cellSize;
            _width = width;
            _height = height;
            _length = width * height;
            _startX = startX;
            _startY = startY;
            _endX = startX + (float)width * cellSize;
            _endY = startY + (float)height * cellSize;
            _cellSizeModifier = 1f / cellSize;
        }

        // PORTED_RVA: 0x8b0e438
        public int GetCellIndex(int xIndex, int yIndex)
        {
            if (xIndex < 0 || xIndex >= _width)
            {
                throw new IndexOutOfRangeException("wrong xIndex argument");
            }
            if (yIndex < 0 || yIndex >= _height)
            {
                throw new IndexOutOfRangeException("wrong yIndex argument");
            }
            return xIndex + _width * yIndex;
        }

        // PORTED_RVA: 0x8b0e4d0
        public int GetCellIndexByPosition(float x, float y, string debugInfo = "")
        {
            GetCellIndexesByPosition(x, y, out int xIndex, out int yIndex, debugInfo);
            return GetCellIndex(xIndex, yIndex);
        }

        // PORTED_RVA: 0x8b0e7c4
        public void GetCellIndexes(int cellIndex, out int xIndex, out int yIndex)
        {
            if (cellIndex < 0 || cellIndex >= _length)
            {
                throw new IndexOutOfRangeException("wrong cellIndex argument");
            }
            xIndex = cellIndex % _width;
            yIndex = cellIndex / _width;
        }

        // PORTED_RVA: 0x8b0e504
        public void GetCellIndexesByPosition(float x, float y, out int xIndex, out int yIndex, string debugInfo = "")
        {
            if (x < _startX || x > _endX)
            {
                throw new IndexOutOfRangeException(string.Format("wrong x argument {0}, _startX {1}, _endX {2}, debug info {3}", x, _startX, _endX, debugInfo));
            }
            if (y < _startY || y > _endY)
            {
                throw new IndexOutOfRangeException(string.Format("wrong y argument {0}, _startY {1}, _endY {2}, debug info {3}", y, _startY, _endY, debugInfo));
            }
            xIndex = GetOneOfCellIndexesByPosition(x, _startX, _endX, _width);
            yIndex = GetOneOfCellIndexesByPosition(y, _startY, _endY, _height);
        }

        // PORTED_RVA: 0x8b0e840
        private int GetOneOfCellIndexesByPosition(float position, float start, float end, int size)
        {
            if (Math.Abs(position - end) == 0f)
            {
                return size - 1;
            }
            return (int)((position - start) * _cellSizeModifier);
        }

        // PORTED_RVA: 0x8b0e8f0
        public byte GetNodeIndexByPosition(float x, float y, int cellIndex)
        {
            if (cellIndex < 0 || cellIndex >= _length)
            {
                throw new IndexOutOfRangeException("wrong cellIndex argument");
            }
            GetCellIndexes(cellIndex, out int xIndex, out int yIndex);
            float dx = x - (_startX + _cellSize * (float)xIndex);
            float dy = y - (_startY + _cellSize * (float)yIndex);
            float d1 = _cellSize * dy - _cellSize * dx;
            float d2 = _cellSize * _cellSize + (0f - _cellSize * dy - _cellSize * dx);
            if (d1 > 0f)
            {
                return d2 > 0f ? (byte)0 : (byte)3;
            }
            return d2 > 0f ? (byte)2 : (byte)1;
        }

        // PORTED_RVA: 0x8b0e9e8
        public void GetNodeConnections(NavGridNodePosition nodePosition, IList<NavGridNodePosition> nodeConnections)
        {
            if (nodePosition.CellIndexX < 0 || nodePosition.CellIndexX >= _width)
            {
                throw new IndexOutOfRangeException("wrong cellIndexX argument");
            }
            if (nodePosition.CellIndexY < 0 || nodePosition.CellIndexY >= _height)
            {
                throw new IndexOutOfRangeException("wrong cellIndexY argument");
            }
            if (nodePosition.NodeIndex >= 4)
            {
                throw new IndexOutOfRangeException("wrong nodeIndex argument");
            }
            if (nodeConnections == null)
            {
                throw new ArgumentException("wrong nodeConnections argument");
            }
            nodeConnections.Clear();
            foreach (NodeConnectionRule item in _nodeConnectionsRules[nodePosition.NodeIndex])
            {
                nodeConnections.Add(item.GetConnectionNodePosition(nodePosition));
            }
        }

        // PORTED_RVA: 0x8b0ed88
        public Vector2D GetConnectionNormal(NavGridNodePosition nodePosition, NavGridNodePosition connectionNodePosition)
        {
            if (nodePosition.NodeIndex >= 4)
            {
                throw new IndexOutOfRangeException("wrong nodeIndex argument");
            }
            if (connectionNodePosition.NodeIndex >= 4)
            {
                throw new IndexOutOfRangeException("wrong connectionNodeIndex argument");
            }
            if (nodePosition.NodeIndex == connectionNodePosition.NodeIndex)
            {
                throw new ArgumentException("nodeIndex equals connectionNodeIndex");
            }
            return _connectionNormals[nodePosition.NodeIndex][connectionNodePosition.NodeIndex];
        }

        // PORTED_RVA: 0x8b0ef74
        public Vector2D GetConnectionAlign(NavGridNodePosition nodePosition, NavGridNodePosition connectionNodePosition)
        {
            if (nodePosition.NodeIndex >= 4)
            {
                throw new IndexOutOfRangeException("wrong nodeIndex argument");
            }
            if (connectionNodePosition.NodeIndex >= 4)
            {
                throw new IndexOutOfRangeException("wrong connectionNodeIndex argument");
            }
            if (nodePosition.NodeIndex == connectionNodePosition.NodeIndex)
            {
                throw new ArgumentException("nodeIndex equals connectionNodeIndex");
            }
            return _connectionAligns[nodePosition.NodeIndex][connectionNodePosition.NodeIndex];
        }

        // PORTED_RVA: 0x8b0f160
        public void GetConnectionSector(NavGridNodePosition nodePosition, NavGridNodePosition connectionNodePosition, out Vector2D a, out Vector2D b)
        {
            if (nodePosition.NodeIndex >= 4)
            {
                throw new IndexOutOfRangeException("wrong nodeIndex argument");
            }
            if (connectionNodePosition.NodeIndex >= 4)
            {
                throw new IndexOutOfRangeException("wrong connectionNodeIndex argument");
            }
            if (nodePosition.NodeIndex == connectionNodePosition.NodeIndex)
            {
                throw new ArgumentException("nodeIndex equals connectionNodeIndex");
            }
            float x = _startX + _cellSize * (float)nodePosition.CellIndexX;
            float y = _startY + _cellSize * (float)nodePosition.CellIndexY;
            switch (nodePosition.NodeIndex)
            {
                case 0:
                    switch (connectionNodePosition.NodeIndex)
                    {
                        case 1:
                            a = new Vector2D(x + _cellSize * 0f, y + _cellSize * 0f);
                            b = new Vector2D(x + _cellSize * 0f, y + _cellSize);
                            return;
                        case 2:
                            a = new Vector2D(x + _cellSize * 0f, y + _cellSize * 0f);
                            b = new Vector2D(x + _cellSize * 0.5f, y + _cellSize * 0.5f);
                            return;
                        case 3:
                            a = new Vector2D(x + _cellSize * 0f, y + _cellSize);
                            b = new Vector2D(x + _cellSize * 0.5f, y + _cellSize * 0.5f);
                            return;
                    }
                    break;
                case 1:
                    switch (connectionNodePosition.NodeIndex)
                    {
                        case 0:
                            a = new Vector2D(x + _cellSize, y + _cellSize * 0f);
                            b = new Vector2D(x + _cellSize, y + _cellSize);
                            return;
                        case 2:
                            a = new Vector2D(x + _cellSize, y + _cellSize * 0f);
                            b = new Vector2D(x + _cellSize * 0.5f, y + _cellSize * 0.5f);
                            return;
                        case 3:
                            a = new Vector2D(x + _cellSize, y + _cellSize);
                            b = new Vector2D(x + _cellSize * 0.5f, y + _cellSize * 0.5f);
                            return;
                    }
                    break;
                case 2:
                    switch (connectionNodePosition.NodeIndex)
                    {
                        case 0:
                            a = new Vector2D(x + _cellSize * 0f, y + _cellSize * 0f);
                            b = new Vector2D(x + _cellSize * 0.5f, y + _cellSize * 0.5f);
                            return;
                        case 1:
                            a = new Vector2D(x + _cellSize, y + _cellSize * 0f);
                            b = new Vector2D(x + _cellSize * 0.5f, y + _cellSize * 0.5f);
                            return;
                        case 3:
                            a = new Vector2D(x + _cellSize * 0f, y + _cellSize * 0f);
                            b = new Vector2D(x + _cellSize, y + _cellSize * 0f);
                            return;
                    }
                    break;
                case 3:
                    switch (connectionNodePosition.NodeIndex)
                    {
                        case 0:
                            a = new Vector2D(x + _cellSize * 0f, y + _cellSize);
                            b = new Vector2D(x + _cellSize * 0.5f, y + _cellSize * 0.5f);
                            return;
                        case 1:
                            a = new Vector2D(x + _cellSize, y + _cellSize);
                            b = new Vector2D(x + _cellSize * 0.5f, y + _cellSize * 0.5f);
                            return;
                        case 2:
                            a = new Vector2D(x + _cellSize * 0f, y + _cellSize);
                            b = new Vector2D(x + _cellSize, y + _cellSize);
                            return;
                    }
                    break;
            }
            a = Vector2D.Zero;
            b = Vector2D.Zero;
        }
    }
}
