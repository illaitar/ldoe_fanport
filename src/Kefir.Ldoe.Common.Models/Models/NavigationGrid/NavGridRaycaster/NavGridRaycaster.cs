// PORTED_CLASS: Models.NavigationGrid.NavGridRaycaster.NavGridRaycaster
using System.Collections.Generic;
using Models.Maths;
using Models.NavigationGrid.NavGrid;
using Models.NavigationGrid.NavGridColorsData;
using Models.NavigationGrid.Utils;

namespace Models.NavigationGrid.NavGridRaycaster
{
    public class NavGridRaycaster : INavGridRaycaster
    {
        private readonly INavGrid _navGrid;
        private readonly int _maxIterations;
        private readonly List<NavGridNodePosition> _nodeConnections = new List<NavGridNodePosition>();
        private readonly List<NavGridNodePosition> _possibleConnections = new List<NavGridNodePosition>();

        // PORTED_RVA: 0x8b0ffd4
        public NavGridRaycaster(INavGrid navGrid, int maxIterations)
        {
            _navGrid = navGrid;
            _maxIterations = maxIterations;
        }

        // PORTED_RVA: 0x8b100a8
        public NavGridRaycastResult Raycast(Vector2D position, int cellIndex, byte nodeIndex, Vector2D target, bool ignoreTriangles, byte ignoreNodeIndex, ObstacleLayer layerMask = ObstacleLayer.All)
        {
            if (cellIndex < 0 || cellIndex >= _navGrid.Width * _navGrid.Height || nodeIndex >= _navGrid.NodesPerCell)
            {
                return BuildRaycastResult(position, cellIndex, nodeIndex, true, true, Vector2D.Zero, nodeIndex);
            }
            _navGrid.GetCellIndexes(cellIndex, out int xIndex, out int yIndex);
            NavGridNodePosition navGridNodePosition = new NavGridNodePosition(xIndex, yIndex, nodeIndex);
            if (IsNodeObstacle(navGridNodePosition, ignoreTriangles, layerMask))
            {
                return BuildRaycastResult(position, navGridNodePosition, true, true, Vector2D.Zero, nodeIndex);
            }
            float distance = Vector2D.Distance(position, target);
            float traveled = 0f;
            int iter = 0;
            Vector2D currentPos = position;
            NavGridNodePosition currentNode = navGridNodePosition;
            byte currentIgnoreNode = ignoreNodeIndex;
            while (traveled < distance)
            {
                IList<NavGridNodePosition> connections = FindPossibleConnections(currentNode, position, target, currentIgnoreNode);
                if (!GetClosestConnection(currentNode, currentPos, connections, position, target, out NavGridNodePosition closestConnectionNodePosition, out Vector2D connectionIntersection))
                {
                    return BuildRaycastResult(currentPos, currentNode);
                }
                traveled += Vector2D.Distance(currentPos, connectionIntersection);
                if (traveled >= distance)
                {
                    return BuildRaycastResult(target, currentNode);
                }
                if (IsNodeObstacle(closestConnectionNodePosition, ignoreTriangles, layerMask))
                {
                    Vector2D connectionAlign = _navGrid.GetConnectionAlign(currentNode, closestConnectionNodePosition);
                    return BuildRaycastResult(connectionIntersection, currentNode, true, false, connectionAlign, closestConnectionNodePosition.NodeIndex);
                }
                iter++;
                currentIgnoreNode = currentNode.NodeIndex;
                currentNode = closestConnectionNodePosition;
                currentPos = connectionIntersection;
                if (iter >= _maxIterations)
                {
                    return BuildRaycastResult(currentPos, currentNode, true, true, Vector2D.Zero, currentNode.NodeIndex);
                }
            }
            return BuildRaycastResult(target, currentNode);
        }

        // PORTED_RVA: 0x8b10d68
        private bool GetClosestConnection(NavGridNodePosition nodePosition, Vector2D position, IList<NavGridNodePosition> connections, Vector2D originPosition, Vector2D target, out NavGridNodePosition closestConnectionNodePosition, out Vector2D connectionIntersection)
        {
            closestConnectionNodePosition = new NavGridNodePosition(-1, -1, 0);
            connectionIntersection = Vector2D.Zero;
            bool found = false;
            float minSqrDist = 0f;
            foreach (NavGridNodePosition connection in connections)
            {
                _navGrid.GetConnectionSector(nodePosition, connection, out Vector2D a, out Vector2D b);
                if (!MathsUtils.FindClosestRayIntersectionOnSegment(originPosition, target, a, b, out Vector2D intersection))
                {
                    float sqrDist = Vector2D.SqrDistance(position, intersection);
                    if (!found || sqrDist < minSqrDist)
                    {
                        found = true;
                        closestConnectionNodePosition = connection;
                        connectionIntersection = intersection;
                        minSqrDist = sqrDist;
                    }
                }
            }
            return found;
        }

        // PORTED_RVA: 0x8b10a50
        private IList<NavGridNodePosition> FindPossibleConnections(NavGridNodePosition nodePosition, Vector2D from, Vector2D to, byte ignoreNodeIndex)
        {
            _possibleConnections.Clear();
            _navGrid.GetNodeConnections(nodePosition, _nodeConnections);
            Vector2D velocity = to - from;
            foreach (NavGridNodePosition nodeConnection in _nodeConnections)
            {
                if (nodeConnection.NodeIndex != ignoreNodeIndex && CheckPossibleIntersection(velocity, nodePosition, nodeConnection))
                {
                    _possibleConnections.Add(nodeConnection);
                }
            }
            return _possibleConnections;
        }

        // PORTED_RVA: 0x8b112ac
        private bool CheckPossibleIntersection(Vector2D velocity, NavGridNodePosition nodePosition, NavGridNodePosition connectionNodePosition)
        {
            Vector2D connectionNormal = _navGrid.GetConnectionNormal(nodePosition, connectionNodePosition);
            return Vector2D.Dot(velocity, connectionNormal) < 0f;
        }

        // PORTED_RVA: 0x8b10654
        private bool IsNodeObstacle(NavGridNodePosition nodePosition, bool ignoreTriangles, ObstacleLayer layerMask)
        {
            if (nodePosition.CellIndexX < 0 || nodePosition.CellIndexY < 0 || nodePosition.CellIndexX >= _navGrid.Width || nodePosition.CellIndexY >= _navGrid.Height)
            {
                return true;
            }
            int cellIndex = _navGrid.GetCellIndex(nodePosition.CellIndexX, nodePosition.CellIndexY);
            if (ignoreTriangles)
            {
                return _navGrid.IsCellColored(cellIndex, layerMask);
            }
            return _navGrid.IsNodeColored(cellIndex, nodePosition.NodeIndex, layerMask);
        }

        // PORTED_RVA: 0x8b111ec
        private NavGridRaycastResult BuildRaycastResult(Vector2D position, NavGridNodePosition nodePosition)
        {
            return BuildRaycastResult(position, nodePosition, false, false, Vector2D.Zero, nodePosition.NodeIndex);
        }

        // PORTED_RVA: 0x8b10918
        private NavGridRaycastResult BuildRaycastResult(Vector2D position, NavGridNodePosition nodePosition, bool isContact, bool isContactStop, Vector2D contactAlign, byte ignoreNodeIndex)
        {
            int cellIndex = _navGrid.GetCellIndex(nodePosition.CellIndexX, nodePosition.CellIndexY);
            return new NavGridRaycastResult(position, cellIndex, nodePosition.NodeIndex, isContact, isContactStop, contactAlign, ignoreNodeIndex);
        }

        // PORTED_RVA: 0x8b1062c
        private NavGridRaycastResult BuildRaycastResult(Vector2D position, int cellIndex, byte nodeIndex, bool isContact, bool isContactStop, Vector2D contactAlign, byte ignoreNodeIndex)
        {
            return new NavGridRaycastResult(position, cellIndex, nodeIndex, isContact, isContactStop, contactAlign, ignoreNodeIndex);
        }
    }
}
