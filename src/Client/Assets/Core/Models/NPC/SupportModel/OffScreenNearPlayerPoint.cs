// PORTED_CLASS: Assets.Core.Models.NPC.SupportModel.OffScreenNearPlayerPoint
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Models.NPC.SupportModel
{
    public static class OffScreenNearPlayerPoint
    {
        private const float MaxOffsetFromNavmesh = 3f;
        private const float MinDirectionSqrMagnitude = 0.01f;
        private const float FallbackDistance = 2.5f;
        private static readonly float[] SectorAngleOffsets;
        private static readonly float[] DistanceScales;

        // PORTED_RVA: 0x5ccbf90
        static OffScreenNearPlayerPoint()
        {
            SectorAngleOffsets = new float[] { 0f, -30f, 30f, -60f, 60f };
            DistanceScales = new float[] { 1f, 0.75f, 0.5f };
        }

        // PORTED_RVA: 0x5ccb6a0
        public static Vector3 GetPoint(LocationModel location, Vector3 playerPosition, Vector3? npcPosition, float distance, int areaMask)
        {
            if (location != null && TryGetPointInSector(location, playerPosition, npcPosition, distance, areaMask, out Vector3 point))
            {
                return point;
            }
            return SpawnNpcNearPlayerPoint.GetSpawnPoint(playerPosition, FallbackDistance);
        }

        // PORTED_RVA: 0x5ccb784
        private static bool TryGetPointInSector(LocationModel location, Vector3 playerPosition, Vector3? npcPosition, float distance, int areaMask, out Vector3 point)
        {
            float startAngle = GetStartAngle(playerPosition, npcPosition);
            foreach (float scale in DistanceScales)
            {
                foreach (float angleOffset in SectorAngleOffsets)
                {
                    Vector3 direction = Quaternion.Euler(0f, startAngle + angleOffset, 0f) * Vector3.forward;
                    Vector3 candidate = playerPosition + scale * direction * distance;
                    if (TryGetPointOnNavMesh(location, candidate, areaMask, out point) && HasPathToPlayer(location, point, playerPosition, areaMask))
                    {
                        return true;
                    }
                }
            }
            point = playerPosition;
            return false;
        }

        // PORTED_RVA: 0x5ccbb04
        private static float GetStartAngle(Vector3 playerPosition, Vector3? npcPosition)
        {
            if (!npcPosition.HasValue)
            {
                return Random.Range(0f, 360f);
            }
            Vector3 direction = new Vector3(npcPosition.Value.x - playerPosition.x, 0f, npcPosition.Value.z - playerPosition.z);
            if (direction.sqrMagnitude <= MinDirectionSqrMagnitude)
            {
                return Random.Range(0f, 360f);
            }
            return Vector3.SignedAngle(Vector3.forward, direction, Vector3.up);
        }

        // PORTED_RVA: 0x5ccbc84
        private static bool TryGetPointOnNavMesh(LocationModel location, Vector3 point, int areaMask, out Vector3 pointOnNavMesh)
        {
            IEither<Unit, Vector3> nearest = location.FindNearestPointOnNavMesh(OnNavMeshPlane(point), MaxOffsetFromNavmesh, areaMask);
            pointOnNavMesh = nearest.IsRight
                ? new Vector3(nearest.AsRight.x, point.y, nearest.AsRight.z)
                : point;
            return nearest.IsRight;
        }

        // PORTED_RVA: 0x5ccbed0
        private static bool HasPathToPlayer(LocationModel location, Vector3 point, Vector3 playerPosition, int areaMask)
        {
            return location.FindPath(OnNavMeshPlane(point), OnNavMeshPlane(playerPosition), 0.5f, areaMask) != null;
        }

        // PORTED_RVA: 0x5ccbf88
        private static Vector3 OnNavMeshPlane(Vector3 position)
        {
            return new Vector3(position.x, 0f, position.z);
        }
    }
}
