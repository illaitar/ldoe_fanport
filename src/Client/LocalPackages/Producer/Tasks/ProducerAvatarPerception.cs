// PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerAvatarPerception
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    internal static class ProducerAvatarPerception
    {
        // PORTED_RVA: 0x47a2d70
        public static bool IsPlayerSide(CharacterModel character)
        {
            if (character == null || character.AvatarDescription == null)
            {
                return false;
            }

            if (character.IsPlayerCreated)
            {
                return true;
            }

            if (character.AvatarDescription.Tags.Contains("kill_as_player"))
            {
                return true;
            }

            return character.AvatarDescription.AnyDeathIsPlayerKill;
        }

        // PORTED_RVA: 0x47a87fc
        public static bool InSight(Vector3 origin, float facingDegrees, Vector3 point, float radius, float viewAngle)
        {
            Vector3 delta = point - origin;
            delta.y = 0f;

            if (radius > 0f && delta.sqrMagnitude > radius * radius)
            {
                return false;
            }

            if (viewAngle <= 0f || viewAngle >= 360f)
            {
                return true;
            }

            if (delta.sqrMagnitude < ProducerAvatarMovement.DirectionEpsilon)
            {
                return true;
            }

            Vector3 forward = Quaternion.Euler(0f, facingDegrees, 0f) * Vector3.forward;
            float angle = Vector3.Angle(forward, delta.normalized);
            return angle <= viewAngle * 0.5f;
        }

        // PORTED_RVA: 0x47a8aac
        public static bool Within(Vector3 origin, Vector3 point, float radius)
        {
            if (radius <= 0f)
            {
                return true;
            }

            float dx = point.x - origin.x;
            float dz = point.z - origin.z;
            return dx * dx + dz * dz <= radius * radius;
        }

        // PORTED_RVA: 0x47a8ae0
        public static CharacterModel TargetCharacter(IProducerContext context, CharacterModel character)
        {
            if (character.TargetPlayer)
            {
                return context?.EntityContext?.Player?.Character;
            }

            string targetIndex = character.TargetIndex;
            if (string.IsNullOrEmpty(targetIndex))
            {
                return null;
            }

            return context?.Location?.Characters?.GetItem(targetIndex);
        }

        // PORTED_RVA: 0x47a8cc4
        public static CharacterModel LockTarget(IProducerContext context)
        {
            CharacterModel target = context?.EntityContext?.Player?.Character?.ManualTarget;
            if (target != null && !target.IsDead && !target.IsDisposed)
            {
                return target;
            }

            return null;
        }

        // PORTED_RVA: 0x47a8e18
        public static bool HasAnyTag(IProducerContext context, CharacterModel candidate, IReadOnlyList<string> tags)
        {
            LocationModel location = context?.Location;
            if (location == null || location.Characters?.CharactersByTags == null)
            {
                return false;
            }

            Dictionary<string, HashSet<CharacterModel>> byTags = location.Characters.CharactersByTags;
            for (int i = 0; i < tags.Count; i++)
            {
                if (byTags.TryGetValue(tags[i], out HashSet<CharacterModel> set) && set.Contains(candidate))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x47a9054
        public static bool HasAnyId(IProducerContext context, LocationObjectModel locationObject, IReadOnlyList<string> objectIds)
        {
            for (int i = 0; i < objectIds.Count; i++)
            {
                if (ProducerLocationQueries.ObjectsWithId(context.Location, objectIds[i]).Contains(locationObject))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x47a9284
        public static bool TryAssignCharacter(IProducerContext context, CharacterModel character, CharacterModel target)
        {
            CharacterModel playerAvatar = context?.EntityContext?.Player?.Character;
            if (target == playerAvatar)
            {
                character.SetPlayerTarget();
                character.ClearUseTarget();
                return true;
            }

            LocationModel location = context.Location;
            if (location == null)
            {
                return false;
            }

            if (!location.Characters.TryGetIndex(target, out string index))
            {
                return false;
            }

            character.SetTarget(index);
            character.ClearUseTarget();
            return true;
        }

        // PORTED_RVA: 0x47a9514
        public static void AssignLocationObject(CharacterModel character, LocationObjectModel target)
        {
            character.ClearTarget();
            character.UseTarget.Item = target;
        }

        // PORTED_RVA: 0x47a957c
        public static CharacterModel FindCharacter(IProducerContext context, CharacterModel owner, Vector3 origin, float facing, IReadOnlyList<string> tags, float radius, float viewAngle, bool hostileOnly, Predicate<CharacterModel> canSelect = null)
        {
            LocationModel location = context?.Location;
            if (location == null)
            {
                return null;
            }

            CharacterModel best = null;
            float bestSqrDist = float.MaxValue;

            // PORTED_RVA: 0x47a9db0
            void Consider(CharacterModel candidate)
            {
                if (candidate == null || candidate == owner || candidate.IsDead || candidate.IsDisposed)
                {
                    return;
                }

                if (!InSight(origin, facing, candidate.Position, radius, viewAngle))
                {
                    return;
                }

                Vector3 diff = candidate.Position - origin;
                float sqrDist = diff.sqrMagnitude;
                if (sqrDist >= bestSqrDist)
                {
                    return;
                }

                if (hostileOnly && !ProducerAvatars.IsHostileToPlayer(context, candidate))
                {
                    return;
                }

                if (canSelect != null && !canSelect(candidate))
                {
                    return;
                }

                best = candidate;
                bestSqrDist = sqrDist;
            }

            if (tags != null && tags.Count > 0)
            {
                Dictionary<string, HashSet<CharacterModel>> byTags = location.Characters.CharactersByTags;
                for (int i = 0; i < tags.Count; i++)
                {
                    if (byTags.TryGetValue(tags[i], out HashSet<CharacterModel> tagged))
                    {
                        foreach (CharacterModel candidate in tagged)
                        {
                            Consider(candidate);
                        }
                    }
                }

                return best;
            }

            CharacterModel playerAvatar = context.EntityContext?.Player?.Character;
            Consider(playerAvatar);

            var characters = ProducerLocationQueries.CharactersOf(location);
            if (characters != null)
            {
                foreach (CharacterModel candidate in characters)
                {
                    Consider(candidate);
                }
            }
            else
            {
                foreach (CharacterModel candidate in location.Characters)
                {
                    Consider(candidate);
                }
            }

            return best;
        }

        // PORTED_RVA: 0x47a9f8c
        public static LocationObjectModel FindLocationObject(IProducerContext context, Vector3 origin, float facing, IReadOnlyList<string> objectIds, float radius, float viewAngle)
        {
            LocationModel location = context?.Location;
            if (location == null || objectIds == null || objectIds.Count == 0)
            {
                return null;
            }

            LocationObjectModel best = null;
            float bestSqrDist = float.MaxValue;

            for (int i = 0; i < objectIds.Count; i++)
            {
                HashSet<LocationObjectModel> objects = ProducerLocationQueries.ObjectsWithId(location, objectIds[i]);
                foreach (LocationObjectModel obj in objects)
                {
                    if (!obj.HasHealthComponent || obj.IsDead)
                    {
                        continue;
                    }

                    if (!InSight(origin, facing, obj.Position, radius, viewAngle))
                    {
                        continue;
                    }

                    Vector3 diff = obj.Position - origin;
                    float sqrDist = diff.sqrMagnitude;
                    if (sqrDist < bestSqrDist)
                    {
                        bestSqrDist = sqrDist;
                        best = obj;
                    }
                }
            }

            return best;
        }
    }
}
