// PORTED_CLASS: Assets.Core.Models.Companions.CompanionThrowReach
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using LocalPackages.Producer.Tasks;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionThrowReach
    {
        public const int ArcSegments = 12;
        public static readonly Vector3 HandOffset = new Vector3(0f, 1.6f, 0f);
        private const string ObstacleLayer = "Obstacle";
        private const string AttackColliderLayer = "AttackCollider";
        private const float MaxTargetOffsetFromNavmesh = 1f;
        private const float SpotStep = 1f;

        private readonly float _speedCoeff;
        private readonly int _obstacleMask;
        private readonly NavMeshCompletePath _path;

        // PORTED_RVA: 0x44f320c
        public Vector3[] Arc { get; }

        // PORTED_RVA: 0x44f3214
        private CompanionThrowReach(NpcThrowItemLocationActionDescription description)
        {
            _path = new NavMeshCompletePath();
            Arc = new Vector3[ArcSegments + 1];
            _speedCoeff = description.SpeedCoeff;
            _obstacleMask = LayerMask.GetMask(ObstacleLayer, AttackColliderLayer);
        }

        // PORTED_RVA: 0x44f336c
        public static CompanionThrowReach TryCreate(global::Client.Models.References.References references, string throwActionId)
        {
            if (references != null &&
                !string.IsNullOrEmpty(throwActionId) &&
                references.LocationActions != null &&
                references.LocationActions.TryGetValue(throwActionId, out LocationActionDescriptionBase action) &&
                action is NpcThrowItemLocationActionDescription throwAction)
            {
                return new CompanionThrowReach(throwAction);
            }

            return null;
        }

        // PORTED_RVA: 0x44f346c
        public bool CanReach(Vector3 thrower, int areaMask, Vector3 target, float distance)
        {
            if (CanThrowFrom(thrower, target, distance))
            {
                return true;
            }

            if (!TryBuildPath(thrower, areaMask, target))
            {
                return false;
            }

            Vector3 pathEnd = _path.Corners[_path.CornerCount - 1];
            if (CanThrowFrom(pathEnd, target, distance))
            {
                return true;
            }

            return TryFindSpotOnPath(target, distance, out _);
        }

        // PORTED_RVA: 0x44f3950
        public bool TryFindSpot(Vector3 thrower, int areaMask, Vector3 target, float distance, out Vector3 spot)
        {
            spot = thrower;
            if (CanThrowFrom(thrower, target, distance))
            {
                return true;
            }

            if (!TryBuildPath(thrower, areaMask, target))
            {
                return false;
            }

            return TryFindSpotOnPath(target, distance, out spot);
        }

        // PORTED_RVA: 0x44f358c
        public bool CanThrowFrom(Vector3 thrower, Vector3 target, float distance)
        {
            float dx = target.x - thrower.x;
            float dz = target.z - thrower.z;
            if (dx * dx + dz * dz > distance * distance)
            {
                return false;
            }

            return !IsBlocked(thrower + HandOffset, target);
        }

        // PORTED_RVA: 0x44f3b5c
        public void FillArc(Vector3 start, Vector3 end)
        {
            float flightTime = AttackHelper.CalculateFlightTime(start, end);
            flightTime = Mathf.Max(0.05f, flightTime / _speedCoeff);
            Vector3 velocity = AttackHelper.CalculateVelocity(start, end, flightTime);
            for (int i = 0; i < Arc.Length; i++)
            {
                Arc[i] = AttackHelper.CalculateFlightPosition(start, velocity, (flightTime * i) / ArcSegments);
            }
        }

        // PORTED_RVA: 0x44f3720
        private bool TryFindSpotOnPath(Vector3 target, float distance, out Vector3 spot)
        {
            spot = Vector3.zero;
            bool found = false;
            for (int i = 1; i < _path.CornerCount; i++)
            {
                Vector3 a = _path.Corners[i - 1];
                Vector3 b = _path.Corners[i];
                int steps = Math.Max(1, Mathf.CeilToInt(Vector3.Distance(a, b) / SpotStep));
                bool prevValid = found;
                for (int step = 1; step <= steps; step++)
                {
                    Vector3 candidate = Vector3.Lerp(a, b, (float)step / steps);
                    found = CanThrowFrom(candidate, target, distance);
                    if (found)
                    {
                        spot = candidate;
                    }

                    if (prevValid)
                    {
                        return true;
                    }

                    prevValid = found;
                }
            }

            return found;
        }

        // PORTED_RVA: 0x44f3a24
        private bool IsBlocked(Vector3 start, Vector3 end)
        {
            FillArc(start, end);
            for (int i = 1; i < Arc.Length; i++)
            {
                if (Physics.Linecast(Arc[i - 1], Arc[i], _obstacleMask))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x44f3678
        private bool TryBuildPath(Vector3 source, int areaMask, Vector3 target)
        {
            if (NavMesh.SamplePosition(target, out NavMeshHit hit, MaxTargetOffsetFromNavmesh, areaMask))
            {
                return _path.TryBuild(source, hit.position, areaMask);
            }

            return false;
        }
    }
}
