// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GridBreachOutsideGridStep
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Grid;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public static class GridBreachOutsideGridStep
    {
        private const float NavMeshCrossingStep = 0.5f;
        private const float NavMeshExitConfirmDistance = 1f;
        private const float NavMeshSampleRadius = 0.1f;
        private const int MaxDetourCorners = 64;
        private const float WallApproachBuffer = 1.5f;
        private const float MinObstacleHitDistance = 0.3f;
        private const float LockedCellProbeAheadDistance = 0.5f;
        private const float LockedObstaclePassThroughStep = 0.2f;
        private const int MaxLockedObstacleSkipsPerSegment = 4;
        private static readonly NavMeshPath DetourNavMeshPath;
        private static readonly Vector3[] DetourCornersBuffer;

        // PORTED_RVA: 0x4693620
        static GridBreachOutsideGridStep()
        {
            DetourNavMeshPath = new NavMeshPath();
            DetourCornersBuffer = new Vector3[MaxDetourCorners];
        }

        // PORTED_RVA: 0x46917c8
        public static bool TryFindEntryPointTowardsTarget(IBuilderGridModel foundationGrid, LocationModel location, LocationDescription locationDescription, Vector3 sourcePosition, Vector3 targetPosition, float gridSampleStep, float maxCrossingDistance, out Vector3 entryPoint)
        {
            entryPoint = default;
            float dx = targetPosition.x - sourcePosition.x;
            float dz = targetPosition.z - sourcePosition.z;
            float sqrDist = dx * dx + dz * dz;
            if (sqrDist < 0.0001f)
            {
                return false;
            }

            float dist = Mathf.Sqrt(sqrDist);
            Vector3 dir = dist > 1e-05f ? new Vector3(dx / dist, 0f, dz / dist) : Vector3.zero;
            int steps = Mathf.FloorToInt(maxCrossingDistance / gridSampleStep);
            for (int i = 1; i <= steps; i++)
            {
                float t = i * gridSampleStep;
                float z = sourcePosition.z + dir.z * t;
                Vector3 sample = new Vector3(sourcePosition.x + dir.x * t, sourcePosition.y + dir.y * t, z);
                BuilderCellCoords cell = locationDescription.RealPointToGrid(sample);
                if (foundationGrid.PointInsideGrid(cell.X, cell.Z))
                {
                    if (GridBreachMoveToPointOfInterestTreeNode.IsFurnitureBlocking(location, cell.X, cell.Z))
                    {
                        return false;
                    }

                    Vector3 world = locationDescription.GridPointToReal(cell.X, cell.Z);
                    entryPoint = new Vector3(world.x, 0f, z);
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4691a68
        public static bool TryFindNearestEntryPoint(IBuilderGridModel foundationGrid, LocationModel location, LocationDescription locationDescription, Vector3 sourcePosition, out Vector3 outsidePoint, out Vector3 entryPoint)
        {
            outsidePoint = default;
            entryPoint = default;
            bool found = false;
            float bestSqrDist = float.PositiveInfinity;
            int sizeX = foundationGrid.SizeX;
            for (int x = 0; x < sizeX; x++)
            {
                int sizeY = foundationGrid.SizeY;
                for (int z = 0; z < sizeY; z++)
                {
                    if (!GridBreachMoveToPointOfInterestTreeNode.IsFurnitureBlocking(location, x, z) &&
                        TryGetOutsideNeighborDirection(foundationGrid, x, z, out int outsideX, out int outsideZ))
                    {
                        Vector3 outsideWorld = locationDescription.GridPointToReal(outsideX, outsideZ);
                        float sqrDist = (outsideWorld - sourcePosition).sqrMagnitude;
                        if (sqrDist < bestSqrDist)
                        {
                            bestSqrDist = sqrDist;
                            outsidePoint = new Vector3(outsideWorld.x, 0f, outsideWorld.z);
                            Vector3 entryWorld = locationDescription.GridPointToReal(x, z);
                            entryPoint = new Vector3(entryWorld.x, 0f, entryWorld.z);
                            found = true;
                        }
                    }
                }
            }

            return found;
        }

        // PORTED_RVA: 0x4692a30
        private static bool TryGetOutsideNeighborDirection(IBuilderGridModel foundationGrid, int x, int z, out int outsideX, out int outsideZ)
        {
            ValueTuple<int, int>[] offsets = GridBreachAStar.NeighborOffsets;
            for (int i = 0; i < offsets.Length; i++)
            {
                int nx = offsets[i].Item1 + x;
                int nz = offsets[i].Item2 + z;
                if (!foundationGrid.PointInsideGrid(nx, nz))
                {
                    outsideX = nx;
                    outsideZ = nz;
                    return true;
                }
            }

            outsideX = 0;
            outsideZ = 0;
            return false;
        }

        // PORTED_RVA: 0x4690c30
        public static Vector3[] AvoidObstaclesAlongPath(IBuilderGridModel foundationGrid, IBuilderModel builderModel, LocationDescription locationDescription, Vector3[] waypoints, int areaMask, float maxCrossingDistance, float maxDetourLength, bool allowExitInsideGrid, out bool obstacleFound)
        {
            obstacleFound = false;
            using (PooledList<Vector3> result = PooledList<Vector3>.Get())
            {
                List<Vector3> list = result.List;
                list.Add(waypoints[0]);
                for (int i = 1; i < waypoints.Length; i++)
                {
                    Vector3 from = list[list.Count - 1];
                    Vector3 to = waypoints[i];
                    int skipsRemaining = MaxLockedObstacleSkipsPerSegment;
                    while (true)
                    {
                        if (!TryRaycastAwayFromDestination(from, to, areaMask, out NavMeshHit hit))
                        {
                            list.Add(to);
                            break;
                        }

                        Vector3 hitPos = hit.position;
                        if (skipsRemaining == 0 || !IsLockedPlotObstacle(foundationGrid, builderModel, locationDescription, hitPos, to))
                        {
                            obstacleFound = true;
                            list.Add(new Vector3(hitPos.x, 0f, hitPos.z));
                            if (TryFindPointBeyondObstacle(foundationGrid, locationDescription, hitPos, to, areaMask, maxCrossingDistance, allowExitInsideGrid, out Vector3 exitPoint))
                            {
                                TryFindLocalDetourPath(hitPos, exitPoint, areaMask, maxDetourLength, list);
                            }

                            return list.ToArray();
                        }

                        float dx = to.x - hitPos.x;
                        float dz = to.z - hitPos.z;
                        float sqrDist = dx * dx + dz * dz;
                        if (sqrDist < 0.0001f)
                        {
                            list.Add(to);
                            break;
                        }

                        float dist = Mathf.Sqrt(sqrDist);
                        Vector3 dir = dist > 1e-05f ? new Vector3(dx / dist, 0f, dz / dist) : Vector3.zero;
                        from = hitPos + dir * LockedObstaclePassThroughStep;
                        skipsRemaining--;
                    }
                }

                return list.ToArray();
            }
        }

        // PORTED_RVA: 0x4692cc4
        private static bool IsLockedPlotObstacle(IBuilderGridModel foundationGrid, IBuilderModel builderModel, LocationDescription locationDescription, Vector3 hitPoint, Vector3 target)
        {
            if (IsCellLockedAt(foundationGrid, builderModel, locationDescription, hitPoint))
            {
                return true;
            }

            float dx = target.x - hitPoint.x;
            float dz = target.z - hitPoint.z;
            float sqrDist = dx * dx + dz * dz;
            if (sqrDist < 0.0001f)
            {
                return false;
            }

            float dist = Mathf.Sqrt(sqrDist);
            Vector3 dir = dist > 1e-05f ? new Vector3(dx / dist, 0f, dz / dist) : Vector3.zero;
            return IsCellLockedAt(foundationGrid, builderModel, locationDescription, hitPoint + dir * LockedCellProbeAheadDistance);
        }

        // PORTED_RVA: 0x469348c
        private static bool IsCellLockedAt(IBuilderGridModel foundationGrid, IBuilderModel builderModel, LocationDescription locationDescription, Vector3 worldPoint)
        {
            BuilderCellCoords cell = locationDescription.RealPointToGrid(worldPoint);
            if (!foundationGrid.PointInsideGrid(cell.X, cell.Z))
            {
                return false;
            }

            return builderModel.IsCellLocked(cell.X, cell.Z);
        }

        // PORTED_RVA: 0x4692ba4
        private static bool TryRaycastAwayFromDestination(Vector3 from, Vector3 to, int areaMask, out NavMeshHit hit)
        {
            hit = default;
            float dx = to.x - from.x;
            float dz = to.z - from.z;
            float dist = Mathf.Sqrt(dx * dx + dz * dz);
            if (dist <= WallApproachBuffer)
            {
                return false;
            }

            Vector3 target = new Vector3(to.x - dx / dist * WallApproachBuffer, to.y, to.z - dz / dist * WallApproachBuffer);
            if (!NavMesh.Raycast(from, target, out hit, areaMask))
            {
                return false;
            }

            return hit.distance >= MinObstacleHitDistance;
        }

        // PORTED_RVA: 0x4692ecc
        private static bool TryFindPointBeyondObstacle(IBuilderGridModel foundationGrid, LocationDescription locationDescription, Vector3 stopPoint, Vector3 target, int areaMask, float maxCrossingDistance, bool allowExitInsideGrid, out Vector3 exitPoint)
        {
            exitPoint = default;
            float dx = target.x - stopPoint.x;
            float dz = target.z - stopPoint.z;
            float sqrDist = dx * dx + dz * dz;
            if (sqrDist < 0.0001f)
            {
                return false;
            }

            float dist = Mathf.Sqrt(sqrDist);
            Vector3 dir = dist > 1e-05f ? new Vector3(dx / dist, 0f, dz / dist) : Vector3.zero;
            for (float d = NavMeshCrossingStep; d <= maxCrossingDistance; d += NavMeshCrossingStep)
            {
                Vector3 probe = stopPoint + dir * d;
                if (NavMesh.SamplePosition(probe, out NavMeshHit hit, NavMeshSampleRadius, areaMask))
                {
                    Vector3 hitPos = hit.position;
                    if (!allowExitInsideGrid)
                    {
                        BuilderCellCoords cell = locationDescription.RealPointToGrid(new Vector3(hitPos.x, 0f, hitPos.z));
                        if (foundationGrid.PointInsideGrid(cell.X, cell.Z))
                        {
                            return false;
                        }
                    }

                    if (NavMesh.SamplePosition(probe + dir * NavMeshExitConfirmDistance, out _, NavMeshSampleRadius, areaMask))
                    {
                        exitPoint = new Vector3(hitPos.x, 0f, hitPos.z);
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4693170
        private static bool TryFindLocalDetourPath(Vector3 source, Vector3 target, int areaMask, float maxDetourLength, List<Vector3> destination)
        {
            if (!NavMesh.CalculatePath(source, target, areaMask, DetourNavMeshPath) || DetourNavMeshPath.status != NavMeshPathStatus.PathComplete)
            {
                return false;
            }

            int count = DetourNavMeshPath.GetCornersNonAlloc(DetourCornersBuffer);
            if (count <= 1 || count >= DetourCornersBuffer.Length)
            {
                return false;
            }

            float totalLength = 0f;
            for (int i = 1; i < count; i++)
            {
                totalLength += Vector3.Distance(DetourCornersBuffer[i - 1], DetourCornersBuffer[i]);
            }

            if (totalLength >= maxDetourLength)
            {
                return false;
            }

            for (int i = 1; i < count; i++)
            {
                Vector3 corner = DetourCornersBuffer[i];
                destination.Add(new Vector3(corner.x, 0f, corner.z));
            }

            return true;
        }
    }
}
