// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GridBreachAStar
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Models.Builder.Grid;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public static class GridBreachAStar
    {
        public static readonly ValueTuple<int, int>[] NeighborOffsets;

        // PORTED_RVA: 0x468ed98
        static GridBreachAStar()
        {
            NeighborOffsets = new ValueTuple<int, int>[]
            {
                new ValueTuple<int, int>(0, -1),
                new ValueTuple<int, int>(-1, 0),
                new ValueTuple<int, int>(0, 1),
                new ValueTuple<int, int>(1, 0),
            };
        }

        // PORTED_RVA: 0x468d790
        public static bool TryFindGridDetour(LocationDescription locationDescription, IBuilderGridModel foundationGrid, LocationModel location, Vector3 sourcePosition, Vector3 targetPosition, out Vector3[] path, out float length)
        {
            path = null;
            length = 0f;

            BuilderCellCoords start = locationDescription.RealPointToGrid(sourcePosition);
            BuilderCellCoords goal = locationDescription.RealPointToGrid(targetPosition);
            if (!foundationGrid.PointInsideGrid(start.X, start.Z) || !foundationGrid.PointInsideGrid(goal.X, goal.Z))
            {
                return false;
            }

            int sizeX = foundationGrid.SizeX;
            int sizeY = foundationGrid.SizeY;
            float[,] gScore = new float[sizeX, sizeY];
            float[,] fScore = new float[sizeX, sizeY];
            int[,] cameFromX = new int[sizeX, sizeY];
            int[,] cameFromY = new int[sizeX, sizeY];
            bool[,] inOpenSet = new bool[sizeX, sizeY];
            bool[,] closedSet = new bool[sizeX, sizeY];

            for (int x = 0; x < sizeX; x++)
            {
                for (int y = 0; y < sizeY; y++)
                {
                    gScore[x, y] = float.PositiveInfinity;
                }
            }

            gScore[start.X, start.Z] = 0f;
            fScore[start.X, start.Z] = Heuristic(start.X, start.Z, goal.X, goal.Z);

            using (PooledList<(int, int)> openSet = PooledList<(int, int)>.Get())
            {
                List<(int, int)> list = openSet.List;
                list.Add((start.X, start.Z));
                inOpenSet[start.X, start.Z] = true;

                while (list.Count > 0)
                {
                    int bestIndex = 0;
                    for (int i = 1; i < list.Count; i++)
                    {
                        if (fScore[list[i].Item1, list[i].Item2] < fScore[list[bestIndex].Item1, list[bestIndex].Item2])
                        {
                            bestIndex = i;
                        }
                    }

                    (int, int) current = list[bestIndex];
                    list.RemoveAt(bestIndex);

                    if (current.Item1 == goal.X && current.Item2 == goal.Z)
                    {
                        path = BuildWorldPath(locationDescription, sourcePosition, cameFromX, cameFromY, start, current);
                        length = PathLength(path);
                        return true;
                    }

                    closedSet[current.Item1, current.Item2] = true;

                    for (int i = 0; i < NeighborOffsets.Length; i++)
                    {
                        int nx = current.Item1 + NeighborOffsets[i].Item1;
                        int nz = current.Item2 + NeighborOffsets[i].Item2;
                        if (!foundationGrid.PointInsideGrid(nx, nz) || closedSet[nx, nz] || GridBreachMoveToPointOfInterestTreeNode.IsFurnitureBlocking(location, nx, nz))
                        {
                            continue;
                        }

                        float tentativeG = gScore[current.Item1, current.Item2] + 1f;
                        if (tentativeG < gScore[nx, nz])
                        {
                            cameFromX[nx, nz] = current.Item1;
                            cameFromY[nx, nz] = current.Item2;
                            gScore[nx, nz] = tentativeG;
                            fScore[nx, nz] = tentativeG + Heuristic(nx, nz, goal.X, goal.Z);
                            if (!inOpenSet[nx, nz])
                            {
                                inOpenSet[nx, nz] = true;
                                list.Add((nx, nz));
                            }
                        }
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x468e3e0
        private static float Heuristic(int x, int y, int goalX, int goalY)
        {
            return Math.Abs(x - goalX) + Math.Abs(y - goalY);
        }

        // PORTED_RVA: 0x468e494
        private static Vector3[] BuildWorldPath(LocationDescription locationDescription, Vector3 sourcePosition, int[,] cameFromX, int[,] cameFromY, BuilderCellCoords start, ValueTuple<int, int> goal)
        {
            using (PooledList<(int, int)> cells = PooledList<(int, int)>.Get())
            {
                List<(int, int)> list = cells.List;
                (int, int) curr = goal;
                list.Add(curr);
                while (curr.Item1 != start.X || curr.Item2 != start.Z)
                {
                    curr = new ValueTuple<int, int>(cameFromX[curr.Item1, curr.Item2], cameFromY[curr.Item1, curr.Item2]);
                    list.Add(curr);
                }

                list.Reverse();
                Vector3[] worldPath = new Vector3[list.Count];
                worldPath[0] = sourcePosition;
                for (int i = 1; i < list.Count; i++)
                {
                    Vector3 world = locationDescription.GridPointToReal(list[i].Item1, list[i].Item2);
                    worldPath[i] = new Vector3(world.x, 0f, world.z);
                }

                return worldPath;
            }
        }

        // PORTED_RVA: 0x468e894
        private static float PathLength(Vector3[] path)
        {
            float length = 0f;
            for (int i = 1; i < path.Length; i++)
            {
                length += Vector3.Distance(path[i - 1], path[i]);
            }

            return length;
        }
    }
}
