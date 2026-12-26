// PORTED_CLASS: LocalPackages.Producer.Tasks.CompanionTargetReachability
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using UnityEngine;
using UnityEngine.AI;

namespace LocalPackages.Producer.Tasks
{
    internal sealed class CompanionTargetReachability
    {
        private struct CachedPath
        {
            public Vector3 Source;
            public Vector3 Destination;
            public int AreaMask;
            public float CheckedAt;
            public bool Reachable;
        }

        private const float CacheLifetime = 0.5f;
        private const float MovementThresholdSquared = 1f;
        private const float StraightLineMaxHeightDifference = 1f;
        private const int CacheLimit = 64;
        private readonly NavMeshCompletePath _path;
        private readonly Dictionary<CharacterModel, CachedPath> _cache;
        private CharacterModel _owner;

        // PORTED_RVA: 0x4793648
        public CompanionTargetReachability()
        {
            _path = new NavMeshCompletePath();
            _cache = new Dictionary<CharacterModel, CachedPath>();
        }

        // PORTED_RVA: 0x4793180
        public bool CanReach(CharacterModel owner, CharacterModel target, float now)
        {
            if (_owner != owner)
            {
                _owner = owner;
                _cache.Clear();
            }

            Vector3 source = owner.Position;
            Vector3 destination = target.GetPointToFollow(source);
            int areaMask = owner.AvatarDescription.AreaMask;

            if (_cache.TryGetValue(target, out CachedPath cached) &&
                cached.CheckedAt <= now &&
                now < cached.CheckedAt + CacheLifetime &&
                cached.AreaMask == areaMask &&
                (source - cached.Source).sqrMagnitude <= MovementThresholdSquared &&
                (destination - cached.Destination).sqrMagnitude <= MovementThresholdSquared)
            {
                return cached.Reachable;
            }

            bool reachable = Calculate(source, destination, areaMask);
            if (_cache.Count >= CacheLimit)
            {
                _cache.Clear();
            }

            _cache[target] = new CachedPath
            {
                Source = source,
                Destination = destination,
                AreaMask = areaMask,
                CheckedAt = now,
                Reachable = reachable
            };

            return reachable;
        }

        // PORTED_RVA: 0x4793408
        private bool Calculate(Vector3 source, Vector3 destination, int areaMask)
        {
            if (Mathf.Abs(destination.y - source.y) <= StraightLineMaxHeightDifference &&
                !NavMesh.Raycast(source, destination, out _, areaMask))
            {
                return true;
            }

            return _path.TryBuild(source, destination, areaMask);
        }
    }
}
