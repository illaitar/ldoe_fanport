// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCampFurniture
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Tasks;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.Companions
{
    internal sealed class CompanionCampFurniture
    {
        public const float ReachedRadius = 0.2f;
        private const float SampleRadius = 0.35f;
        private const float MinPointGap = 0.25f;
        private const float AlongEdge = 0.65f;

        // PORTED_RVA: 0x44fd3b0
        private static readonly Vector3[] Sides = new[]
        {
            Vector3.forward,
            Vector3.right,
            Vector3.back,
            Vector3.left
        };

        private readonly List<FurnitureSpotCandidate> _candidates = new List<FurnitureSpotCandidate>();
        private readonly Vector3[] _sides = new Vector3[4];
        private readonly NavMeshPath _path = new NavMeshPath();

        // PORTED_RVA: 0x44fd2b8
        public CompanionCampFurniture()
        {
        }

        // PORTED_RVA: 0x44fc61c
        public bool TryFind(LocationModel location, CharacterModel character, CompanionCampActivityDescription activity, Vector3 campCenter, float radius, CompanionCampSpot spot)
        {
            spot.Clear();
            if (!activity.NeedsTarget || !ProducerAvatars.IsAlive(character))
            {
                return false;
            }

            ProducerFurnitureSpots.Collect(location, activity.Furniture, Array.Empty<string>(), campCenter, radius, _candidates);
            int start = _candidates.Count == 0 ? 0 : UnityEngine.Random.Range(0, _candidates.Count);
            for (int i = 0; i < _candidates.Count; i++)
            {
                FurnitureSpotCandidate candidate = _candidates[(start + i) % _candidates.Count];
                if (candidate.Target is IFurnitureBuilding furniture && activity.Accepts(furniture))
                {
                    BuildPoints(character, activity, furniture, candidate, spot.Points);
                    if (spot.Points.Count >= RequiredPoints(activity))
                    {
                        spot.Set(furniture, candidate.Cell);
                        return true;
                    }
                }
            }

            spot.Clear();
            return false;
        }

        // PORTED_RVA: 0x44fcd10
        private static int RequiredPoints(CompanionCampActivityDescription activity)
        {
            return activity.PointCount > 1 ? 2 : 1;
        }

        // PORTED_RVA: 0x44fc910
        private void BuildPoints(CharacterModel character, CompanionCampActivityDescription activity, IFurnitureBuilding furniture, FurnitureSpotCandidate candidate, List<(Vector3, Vector3)> points)
        {
            points.Clear();
            if (activity.UseInteractionPoint)
            {
                Vector3 forward = Quaternion.Euler(0f, furniture.RotationIndex * 90f, 0f) * Vector3.forward;
                AddPoint(character, candidate.UsePoint, candidate.UsePoint + forward, points);
                return;
            }

            Vector3 toward = ProducerFurnitureSpots.Flat(character.Position - candidate.Center);
            SortSidesToward(toward);

            int count = Mathf.Clamp(activity.PointCount, 1, CompanionCampActivityDescription.MaxPoints);
            for (int s = 0; s < _sides.Length; s++)
            {
                Vector3 side = _sides[s];
                float depth = activity.DistanceFromCenter
                    ? 0f
                    : candidate.HalfExtents.x * Mathf.Abs(side.x) + candidate.HalfExtents.z * Mathf.Abs(side.z);
                float dist = activity.Offset + depth;
                float tangentHalf = (candidate.HalfExtents.z * Mathf.Abs(side.x) + candidate.HalfExtents.x * Mathf.Abs(side.z)) * AlongEdge;
                Vector3 tangent = new Vector3(side.z, 0f, -side.x);

                for (int i = 0; i < count; i++)
                {
                    float along = count > 1
                        ? (2f * tangentHalf * Mathf.Clamp01((float)i / (count - 1)) - tangentHalf)
                        : 0f;
                    Vector3 look = candidate.Center + tangent * along;
                    Vector3 probe = look + side * dist;
                    AddPoint(character, probe, look, points);
                }

                if (points.Count >= RequiredPoints(activity))
                {
                    return;
                }

                points.Clear();
            }
        }

        // PORTED_RVA: 0x44fd0e0
        private void SortSidesToward(Vector3 toward)
        {
            for (int i = 0; i < Sides.Length; i++)
            {
                _sides[i] = Sides[i];
            }

            for (int i = 1; i < _sides.Length; i++)
            {
                for (int j = i; j > 0 && Vector3.Dot(toward, _sides[j]) > Vector3.Dot(toward, _sides[j - 1]); j--)
                {
                    Vector3 tmp = _sides[j];
                    _sides[j] = _sides[j - 1];
                    _sides[j - 1] = tmp;
                }
            }
        }

        // PORTED_RVA: 0x44fcd30
        private void AddPoint(CharacterModel character, Vector3 probe, Vector3 look, List<(Vector3, Vector3)> points)
        {
            int areaMask = character.AvatarDescription.AreaMask;
            if (!NavMesh.SamplePosition(probe, out NavMeshHit hit, SampleRadius, areaMask))
            {
                return;
            }
            if (ProducerFurnitureSpots.Flat(hit.position - probe).sqrMagnitude > SampleRadius * SampleRadius)
            {
                return;
            }

            foreach ((Vector3 pos, _) in points)
            {
                if (ProducerFurnitureSpots.Flat(pos - hit.position).sqrMagnitude < MinPointGap * MinPointGap)
                {
                    return;
                }
            }

            if (ProducerFurnitureSpots.Flat(character.Position - hit.position).sqrMagnitude > ReachedRadius * ReachedRadius)
            {
                if (!NavMesh.CalculatePath(character.Position, hit.position, areaMask, _path) || _path.status != NavMeshPathStatus.PathComplete)
                {
                    return;
                }
            }

            points.Add((hit.position, look));
        }
    }
}
