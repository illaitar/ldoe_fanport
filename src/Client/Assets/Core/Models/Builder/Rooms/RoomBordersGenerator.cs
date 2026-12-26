// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomBordersGenerator
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Builder;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomBordersGenerator
    {
        private readonly IBuilderModel _builderModel;
        private readonly BuilderController _builderController;
        private readonly BuilderGridWall _builderGridWall;
        private readonly float _offsetInsideRoom;

        // PORTED_RVA: 0x5eb5a70
        public RoomBordersGenerator(IBuilderModel builderModel, BuilderController builderController, float offsetInsideRoom)
        {
            _builderModel = builderModel;
            _builderController = builderController;
            _builderGridWall = _builderController.BuilderGridWall;
            _offsetInsideRoom = offsetInsideRoom;
        }

        // PORTED_RVA: 0x5eb5ae8
        public List<RoomBorderLine> Generate(IRoom room)
        {
            var result = new List<RoomBorderLine>();
            if (room.ExternalWalls.Count == 0)
            {
                return result;
            }

            var processedWalls = new HashSet<RoomWall>();
            var lines = new List<List<ValueTuple<Vector3, Vector3>>>();
            var wallsEdges = new List<ValueTuple<Vector3, Vector3>>();
            lines.Add(wallsEdges);

            var currentWall = room.ExternalWalls.First();
            var edges = currentWall.GetWallEdges(_builderController.BuilderGridWall);
            wallsEdges.Add((edges.Item1, currentWall.OutlineOffsetVector));
            wallsEdges.Add((edges.Item2, currentWall.OutlineOffsetVector));
            var lastPoint = edges.Item2;
            processedWalls.Add(currentWall);

            while (processedWalls.Count < room.ExternalWalls.Count)
            {
                var nearest = GetNearestWall(_builderModel, currentWall, lastPoint, room, processedWalls);
                currentWall = nearest.Item2;
                if (!nearest.Item1)
                {
                    CombineEndToStartPoints(wallsEdges);
                    currentWall = room.ExternalWalls.FirstOrDefault(wall => !processedWalls.Contains(wall));
                    if (currentWall == null)
                    {
                        break;
                    }

                    wallsEdges = new List<ValueTuple<Vector3, Vector3>>();
                    lines.Add(wallsEdges);
                    edges = currentWall.GetWallEdges(_builderController.BuilderGridWall);
                    wallsEdges.Add((edges.Item1, currentWall.OutlineOffsetVector));
                    wallsEdges.Add((edges.Item2, currentWall.OutlineOffsetVector));
                    lastPoint = edges.Item2;
                    processedWalls.Add(currentWall);
                }
                else
                {
                    var nearestEdges = nearest.Item3;
                    if (nearestEdges.Item1 == lastPoint)
                    {
                        var lastEdge = wallsEdges[wallsEdges.Count - 1];
                        if (lastEdge.Item2 != currentWall.OutlineOffsetVector)
                        {
                            wallsEdges[wallsEdges.Count - 1] = (lastEdge.Item1, lastEdge.Item2 + currentWall.OutlineOffsetVector);
                        }
                    }
                    else
                    {
                        wallsEdges.Add((nearestEdges.Item1, currentWall.OutlineOffsetVector));
                    }

                    wallsEdges.Add((nearestEdges.Item2, currentWall.OutlineOffsetVector));
                    processedWalls.Add(currentWall);
                    lastPoint = nearestEdges.Item2;
                }
            }

            CombineEndToStartPoints(wallsEdges);
            foreach (var line in lines)
            {
                var offsetEdges = GetOffsetEdges(line, _offsetInsideRoom);
                result.Add(new RoomBorderLine(offsetEdges.Item1, offsetEdges.Item2));
            }

            return result;
        }

        // PORTED_RVA: 0x5eb6924
        private static void CombineEndToStartPoints(List<ValueTuple<Vector3, Vector3>> wallsEdges)
        {
            var firstEdge = wallsEdges[0];
            var lastEdge = wallsEdges[wallsEdges.Count - 1];
            if (firstEdge.Item1 == lastEdge.Item1 && firstEdge.Item2 != lastEdge.Item2)
            {
                var combined = firstEdge.Item2 + lastEdge.Item2;
                wallsEdges[0] = (firstEdge.Item1, combined);
                wallsEdges[wallsEdges.Count - 1] = (lastEdge.Item1, combined);
            }
        }

        // PORTED_RVA: 0x5eb6834
        private ValueTuple<bool, RoomWall, ValueTuple<Vector3, Vector3>> GetNearestWall(IBuilderModel builderModel, RoomWall currentWall, Vector3 lastPoint, IRoom room, HashSet<RoomWall> processedWalls)
        {
            var result = FindWallByFoundation(builderModel, currentWall, lastPoint, room, processedWalls);
            if (!result.Item1)
            {
                return FindWallByEnumeration(currentWall, room, lastPoint, processedWalls);
            }

            return result;
        }

        // PORTED_RVA: 0x5eb6b24
        private ValueTuple<List<Vector3>, List<Vector3>> GetOffsetEdges(List<ValueTuple<Vector3, Vector3>> wallsEdges, float offsetInsideRoom)
        {
            var corners = new List<Vector3>();
            var directions = new List<Vector3>();
            foreach (var edge in wallsEdges)
            {
                corners.Add(edge.Item1 + edge.Item2 * offsetInsideRoom);
                directions.Add(edge.Item2);
            }

            return (corners, directions);
        }

        // PORTED_RVA: 0x5eb6e08
        private ValueTuple<bool, RoomWall, ValueTuple<Vector3, Vector3>> FindWallByFoundation(IBuilderModel builderModel, RoomWall currentWall, Vector3 lastPoint, IRoom room, HashSet<RoomWall> processedWalls)
        {
            for (int i = 0; i < 2; i++)
            {
                var foundationCoords = builderModel.WallToFoundationCoords(currentWall.BuilderWall.X, currentWall.BuilderWall.Y, i);
                if (room.ContainsPosition(foundationCoords.Item1, foundationCoords.Item2))
                {
                    for (int j = 0; j < 4; j++)
                    {
                        var wallCoords = builderModel.FoundationToWallCoords(foundationCoords.Item1, foundationCoords.Item2, j);
                        if (room.TryGetWall(wallCoords, out var wall) &&
                            !processedWalls.Contains(wall) &&
                            currentWall.HasJointPoint(wall) &&
                            wall.TryGetEdgesNextToLastPoint(_builderGridWall, lastPoint, out var edges))
                        {
                            return (true, wall, edges);
                        }
                    }
                }
            }

            return (false, null, default);
        }

        // PORTED_RVA: 0x5eb72a4
        private ValueTuple<bool, RoomWall, ValueTuple<Vector3, Vector3>> FindWallByEnumeration(RoomWall currentWall, IRoom room, Vector3 lastPoint, HashSet<RoomWall> processedWalls)
        {
            RoomWall wall;
            ValueTuple<Vector3, Vector3> edges;

            if (currentWall.Y % 2 == 1)
            {
                if (room.TryGetWall((currentWall.X, currentWall.Y + 2), out wall) &&
                    !processedWalls.Contains(wall) &&
                    currentWall.HasJointPoint(wall) &&
                    wall.TryGetEdgesNextToLastPoint(_builderGridWall, lastPoint, out edges))
                {
                    return (true, wall, edges);
                }

                if (room.TryGetWall((currentWall.X, currentWall.Y - 2), out wall) &&
                    !processedWalls.Contains(wall) &&
                    currentWall.HasJointPoint(wall) &&
                    wall.TryGetEdgesNextToLastPoint(_builderGridWall, lastPoint, out edges))
                {
                    return (true, wall, edges);
                }
            }
            else
            {
                if (room.TryGetWall((currentWall.X + 2, currentWall.Y), out wall) &&
                    !processedWalls.Contains(wall) &&
                    currentWall.HasJointPoint(wall) &&
                    wall.TryGetEdgesNextToLastPoint(_builderGridWall, lastPoint, out edges))
                {
                    return (true, wall, edges);
                }

                if (room.TryGetWall((currentWall.X - 2, currentWall.Y), out wall) &&
                    !processedWalls.Contains(wall) &&
                    currentWall.HasJointPoint(wall) &&
                    wall.TryGetEdgesNextToLastPoint(_builderGridWall, lastPoint, out edges))
                {
                    return (true, wall, edges);
                }
            }

            if (room.TryGetWall((currentWall.X + 1, currentWall.Y + 1), out wall) &&
                !processedWalls.Contains(wall) &&
                currentWall.HasJointPoint(wall) &&
                wall.TryGetEdgesNextToLastPoint(_builderGridWall, lastPoint, out edges))
            {
                return (true, wall, edges);
            }

            if (room.TryGetWall((currentWall.X + 1, currentWall.Y - 1), out wall) &&
                !processedWalls.Contains(wall) &&
                currentWall.HasJointPoint(wall) &&
                wall.TryGetEdgesNextToLastPoint(_builderGridWall, lastPoint, out edges))
            {
                return (true, wall, edges);
            }

            if (room.TryGetWall((currentWall.X - 1, currentWall.Y + 1), out wall) &&
                !processedWalls.Contains(wall) &&
                currentWall.HasJointPoint(wall) &&
                wall.TryGetEdgesNextToLastPoint(_builderGridWall, lastPoint, out edges))
            {
                return (true, wall, edges);
            }

            if (room.TryGetWall((currentWall.X - 1, currentWall.Y - 1), out wall) &&
                !processedWalls.Contains(wall) &&
                currentWall.HasJointPoint(wall) &&
                wall.TryGetEdgesNextToLastPoint(_builderGridWall, lastPoint, out edges))
            {
                return (true, wall, edges);
            }

            return (false, null, default);
        }
    }
}
