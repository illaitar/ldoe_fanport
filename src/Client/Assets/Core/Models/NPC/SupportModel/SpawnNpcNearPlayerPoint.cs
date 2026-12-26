// PORTED_CLASS: Assets.Core.Models.NPC.SupportModel.SpawnNpcNearPlayerPoint
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.NPC.SupportModel
{
    public static class SpawnNpcNearPlayerPoint
    {
        // PORTED_RVA: 0x5ccba44
        public static Vector3 GetSpawnPoint(Vector3 playerPosition, float distance = 2f)
        {
            if (!TryFindFreePoint(playerPosition, distance, out Vector3 freePoint))
            {
                freePoint = playerPosition;
            }
            return LocationGrounding.PutOnTheReachableGround(freePoint);
        }

        // PORTED_RVA: 0x5ccc074
        private static bool TryFindFreePoint(Vector3 playerPosition, float distance, out Vector3 freePoint)
        {
            List<Vector3> directions = new List<Vector3>
            {
                Vector3.left,
                new Vector3(-0.5f, 0f, 0.5f),
                Vector3.forward,
                new Vector3(0.5f, 0f, 0.5f),
                Vector3.right,
                new Vector3(0.5f, 0f, -0.5f),
                Vector3.back,
                new Vector3(-0.5f, 0f, -0.5f)
            };
            foreach (Vector3 direction in directions)
            {
                freePoint = playerPosition + direction * distance;
                if (!NavMesh.Raycast(new Vector3(playerPosition.x, 0f, playerPosition.z), new Vector3(freePoint.x, 0f, freePoint.z), out _, -1))
                {
                    return true;
                }
            }
            freePoint = Vector3.zero;
            return false;
        }
    }
}
