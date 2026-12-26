// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.JumpAttackFeasibilityHelper
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public static class JumpAttackFeasibilityHelper
    {
        private const int _checkPointsCount = 5;
        private const float _launchSampleStep = 15f;
        private const float _launchMaxAngle = 120f;

        // PORTED_RVA: 0x456bcf4
        public static bool CanStart(JumpWeaponAttackLocationActionDescription description, Player player, LocationModel location, CharacterModel owner)
        {
            return CanStartFrom(description, player, location, owner, owner.Position);
        }

        // PORTED_RVA: 0x456bd4c
        public static bool CanStartFrom(JumpWeaponAttackLocationActionDescription description, Player player, LocationModel location, CharacterModel owner, Vector3 startPosition)
        {
            Vector3 start = CalcStart(description, startPosition);
            Vector3 finish = CalcFinish(description, player, location, owner);
            float height = CalcHeight(description, player, start, finish);
            return !CancelByDistance(description, player, start, finish)
                && !CancelByObstacle(description, location, start, finish, height);
        }

        // PORTED_RVA: 0x456c408
        public static bool TryFindLaunchPoint(JumpWeaponAttackLocationActionDescription description, Player player, LocationModel location, CharacterModel owner, out Vector3 launchPoint)
        {
            Vector3 finish = CalcFinish(description, player, location, owner);
            Vector3 toOwner = owner.Position - finish;
            float dist = toOwner.magnitude;
            Vector3 dirToOwner = dist >= 0.001f ? toOwner / dist : Vector3.forward;

            double minDist = description.MinAttackDistance.Generate(player, player.Context.Arguments);
            double maxDist = description.MaxAttackDistance.Generate(player, player.Context.Arguments);
            float desiredDist = Mathf.Clamp(dist, (float)minDist, (float)maxDist);
            int areaMask = owner.AvatarDescription.AreaMask;

            for (float angle = 0f; angle <= _launchMaxAngle; angle += _launchSampleStep)
            {
                Vector3? candidate = Sample(angle);
                if (candidate.HasValue)
                {
                    launchPoint = candidate.Value;
                    return true;
                }

                if (angle > 0f)
                {
                    candidate = Sample(-angle);
                    if (candidate.HasValue)
                    {
                        launchPoint = candidate.Value;
                        return true;
                    }
                }
            }

            launchPoint = default;
            return false;

            // PORTED_RVA: 0x456c7e4
            Vector3? Sample(float signedAngle)
            {
                Vector3 samplePos = finish + Quaternion.Euler(0f, signedAngle, 0f) * dirToOwner * desiredDist;
                if (location.CheckPointOnNavMesh(samplePos, areaMask, ignoreYPosition: true)
                    && location.FindPath(owner.Position, samplePos, areaMask: areaMask) != null
                    && CanStartFrom(description, player, location, owner, samplePos))
                {
                    return samplePos;
                }

                return null;
            }
        }

        // PORTED_RVA: 0x456c950
        public static Vector3 CalcStart(JumpWeaponAttackLocationActionDescription description, CharacterModel owner)
        {
            return CalcStart(description, owner.Position);
        }

        // PORTED_RVA: 0x456be44
        public static Vector3 CalcStart(JumpWeaponAttackLocationActionDescription description, Vector3 startPosition)
        {
            if (description.ConstraintStartPositionY)
            {
                startPosition.y = 0f;
            }

            return startPosition;
        }

        // PORTED_RVA: 0x456be64
        public static Vector3 CalcFinish(JumpWeaponAttackLocationActionDescription description, Player player, LocationModel location, CharacterModel owner)
        {
            Vector3 finish = description.TargetPoint.Generate(player, location, owner);
            if (description.ConstraintEndPositionY)
            {
                finish.y = 0f;
            }

            return finish;
        }

        // PORTED_RVA: 0x456bf40
        public static float CalcHeight(JumpWeaponAttackLocationActionDescription description, Player player, Vector3 start, Vector3 finish)
        {
            float distance = Vector3.Distance(start, finish);
            double coeff = description.CoeffJumpDistanceToHeight.Generate(player, player.Context.Arguments);
            return distance * (float)coeff;
        }

        // PORTED_RVA: 0x456c0a0
        public static bool CancelByDistance(JumpWeaponAttackLocationActionDescription description, Player player, Vector3 start, Vector3 finish)
        {
            double minDist = description.MinAttackDistance.Generate(player, player.Context.Arguments);
            double maxDist = description.MaxAttackDistance.Generate(player, player.Context.Arguments);
            double sqrDist = (finish - start).sqrMagnitude;
            return sqrDist > maxDist * maxDist || sqrDist < minDist * minDist;
        }

        // PORTED_RVA: 0x456c268
        public static bool CancelByObstacle(JumpWeaponAttackLocationActionDescription description, LocationModel location, Vector3 start, Vector3 finish, float height)
        {
            if (!location.CheckPointOnNavMesh(finish))
            {
                return false;
            }

            Vector3 prevPoint = start;
            for (int i = 1; i <= _checkPointsCount; i++)
            {
                float t = (float)i / _checkPointsCount;
                Vector3 nextPoint = Vector3.Lerp(start, finish, t) + Vector3.up * (CalcYOnNormalizedParabola(t) * height);
                if (IsPathObstacle(description, prevPoint, nextPoint))
                {
                    return true;
                }

                prevPoint = nextPoint;
            }

            return false;
        }

        // PORTED_RVA: 0x456c994
        public static float CalcYOnNormalizedParabola(float normalizedTime)
        {
            return (normalizedTime - normalizedTime * normalizedTime) * 4f;
        }

        // PORTED_RVA: 0x456c9a8
        private static bool IsPathObstacle(JumpWeaponAttackLocationActionDescription description, Vector3 start, Vector3 end)
        {
            Vector3 diff = end - start;
            float distance = diff.magnitude;
            Vector3 direction = distance > 1E-05f ? diff / distance : Vector3.zero;
            int mask = LayerMask.GetMask(description.ObstacleLayers);
            return Physics.Raycast(start, direction, out _, distance, mask);
        }
    }
}
