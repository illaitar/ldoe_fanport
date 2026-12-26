// PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerAvatarMovement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Runtime;
using UnityEngine;
using UnityEngine.AI;

namespace LocalPackages.Producer.Tasks
{
    internal static class ProducerAvatarMovement
    {
        public const float SampleRadius = 6f;
        public const float DirectionEpsilon = 0.0001f;
        private const string MovePathActionId = "move_path";
        private const string FollowActionId = "follow_bounced_target";
        private const float FanStep = 40f;
        private const int PointAttempts = 12;
        private const float FurnitureClearance = 0.6f;

        // PORTED_RVA: 0x47a8668
        private static readonly NavMeshPath ReusablePath = new NavMeshPath();
        private static readonly Vector3[] FurnitureProbes = new Vector3[]
        {
            Vector3.zero,
            new Vector3(FurnitureClearance, 0f, 0f),
            new Vector3(-FurnitureClearance, 0f, 0f),
            new Vector3(0f, 0f, FurnitureClearance),
            new Vector3(0f, 0f, -FurnitureClearance)
        };
        private static Vector3[] _cornerBuffer = new Vector3[16];

        // PORTED_RVA: 0x47a7678
        public static ILocationAction MoveTo(CharacterModel character, IProducerContext context, Vector3 target, float speedModifier)
        {
            if (context == null)
            {
                return null;
            }

            LocationModel location = context.Location;
            var references = context.EntityContext?.References;
            if (location == null || references == null)
            {
                return null;
            }

            if (!TryBuildPath(character, character.Position, target, 0f, out Vector3[] corners))
            {
                return null;
            }

            character.GetProperty<IPrimitiveProperty<Vector3[]>>("path").Value = corners;
            var description = references.LocationActions.Get<MovePathLocationActionDescription>(MovePathActionId);
            var battleContext = ProducerAvatars.BattleContextOf(context);
            var speedProvider = CompanionMovementSpeed.TryCreateProvider(character, context);
            var action = new AIMovePathLocationAction(description, battleContext, character, null, speedModifier, false, false, speedProvider);
            location.Actions.AddAction(action);
            return action;
        }

        // PORTED_RVA: 0x47a7e1c
        public static ILocationAction Follow(CharacterModel character, IProducerContext context, CharacterModel target, float speedModifier, bool adjustSpeed)
        {
            if (context == null)
            {
                return null;
            }

            LocationModel location = context.Location;
            var references = context.EntityContext?.References;
            if (location == null || references == null)
            {
                return null;
            }

            var description = references.LocationActions.Get<FollowLocationActionDescription>(FollowActionId);
            var battleContext = ProducerAvatars.BattleContextOf(context);
            var speedProvider = CompanionMovementSpeed.TryCreateProvider(character, context);
            var action = new AIFollowTargetLocationAction(description, battleContext, character, target, speedModifier, adjustSpeed, speedProvider);
            location.Actions.AddAction(action);
            return action;
        }

        // PORTED_RVA: 0x47a7a3c
        public static bool TryBuildPath(CharacterModel character, Vector3 source, Vector3 target, float minDistance, out Vector3[] corners)
        {
            corners = null;
            int areaMask = character.AvatarDescription.AreaMask;
            if (!NavMesh.SamplePosition(target, out NavMeshHit hit, SampleRadius, areaMask))
            {
                return false;
            }

            if (!NavMesh.CalculatePath(source, hit.position, areaMask, ReusablePath))
            {
                return false;
            }

            if (ReusablePath.status == NavMeshPathStatus.PathInvalid)
            {
                return false;
            }

            int count = ReadCorners();
            if (count <= 1)
            {
                return false;
            }

            if (minDistance > 0f)
            {
                Vector3 end = _cornerBuffer[count - 1];
                float dx = end.x - source.x;
                float dy = 0f - source.y;
                float dz = end.z - source.z;
                if (dx * dx + dy * dy + dz * dz < minDistance * minDistance)
                {
                    return false;
                }
            }

            corners = new Vector3[count];
            Array.Copy(_cornerBuffer, corners, count);
            return true;
        }

        // PORTED_RVA: 0x47a8180
        public static bool TryPickPointAround(CharacterModel character, IProducerContext context, Vector3 center, float radius, out Vector3 point)
        {
            for (int i = 0; i < PointAttempts; i++)
            {
                Vector2 offset = UnityEngine.Random.insideUnitCircle;
                Vector3 candidate = new Vector3(center.x + offset.x * radius, center.y, center.z + offset.y * radius);
                if (TryBuildPath(character, character.Position, candidate, 0f, out Vector3[] corners))
                {
                    point = corners[corners.Length - 1];
                    float dx = point.x - center.x;
                    float dz = point.z - center.z;
                    if (dx * dx + dz * dz <= radius * radius && !IsNearFurniture(context, point))
                    {
                        return true;
                    }
                }
            }

            point = center;
            return false;
        }

        // PORTED_RVA: 0x47a8348
        private static bool IsNearFurniture(IProducerContext context, Vector3 point)
        {
            LocationModel location = context?.Location;
            if (location == null || location.BuilderModel == null)
            {
                return false;
            }

            for (int i = 0; i < FurnitureProbes.Length; i++)
            {
                BuilderCellCoords coords = location.Description.RealPointToGrid(point + FurnitureProbes[i]);
                if (location.BuilderModel.TryGetFurnitureModel(coords.X, coords.Z, out IFurnitureBuilding _))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x47a8098
        private static int ReadCorners()
        {
            while (true)
            {
                int count = ReusablePath.GetCornersNonAlloc(_cornerBuffer);
                if (count < _cornerBuffer.Length)
                {
                    return count;
                }

                _cornerBuffer = new Vector3[_cornerBuffer.Length * 2];
            }
        }

        // PORTED_RVA: 0x47a8574
        public static Vector3 Fan(Vector3 away, int attempt)
        {
            if (attempt == 0)
            {
                return away;
            }

            int step = (attempt + 1) / 2;
            float angle = step * FanStep;
            if ((attempt & 1) != 1)
            {
                angle = -angle;
            }

            return Quaternion.Euler(0f, angle, 0f) * away;
        }

        // PORTED_RVA: 0x47a862c
        public static float ClipAxis(float distance, float origin, float direction, float min, float max)
        {
            if (direction > DirectionEpsilon)
            {
                float t = (max - origin) / direction;
                if (t <= distance)
                {
                    distance = t;
                }
            }
            else if (direction < -DirectionEpsilon)
            {
                float t = (min - origin) / direction;
                if (t <= distance)
                {
                    distance = t;
                }
            }

            return distance;
        }
    }
}
