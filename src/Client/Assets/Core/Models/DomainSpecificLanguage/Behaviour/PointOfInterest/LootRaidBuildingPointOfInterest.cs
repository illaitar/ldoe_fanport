// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.LootRaidBuildingPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class LootRaidBuildingPointOfInterest : RaidBuildingPointOfInterest
    {
        // PORTED_RVA: 0x46af4e0
        public LootRaidBuildingPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46af548
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            List<IRaidTarget> raidTargets = location.RaidObjects[GetActionType()];
            List<Vector3> offsets = new List<Vector3>
            {
                new Vector3(0f, 0f, 1f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, 0f, -1f),
                new Vector3(-1f, 0f, 0f)
            };
            Vector3 result = Vector3.zero;
            List<CustomTuple<Vector3, IRaidTarget, float>> candidates = new List<CustomTuple<Vector3, IRaidTarget, float>>();

            foreach (IRaidTarget raidTarget in raidTargets)
            {
                Vector3 coords = raidTarget.GetCoordinates(location);
                float radius = raidTarget.GetRadius();
                foreach (Vector3 offset in offsets)
                {
                    NavMeshPath path = new NavMeshPath();
                    Vector3 candidate = coords + offset * radius;
                    if (NavMesh.CalculatePath(owner.Position, candidate, owner.AvatarDescription.AreaMask, path) && path.status == NavMeshPathStatus.PathComplete)
                    {
                        candidates.Add(new CustomTuple<Vector3, IRaidTarget, float>(candidate, raidTarget, GetPathLength(path)));
                    }
                }
            }

            IRaidTarget bestTarget = null;
            float minLength = float.PositiveInfinity;
            foreach (CustomTuple<Vector3, IRaidTarget, float> entry in candidates)
            {
                if (entry.Item3 < minLength)
                {
                    result = entry.Item1;
                    bestTarget = entry.Item2;
                    minLength = entry.Item3;
                }
            }

            if (bestTarget != null)
            {
                raidTargets.Remove(bestTarget);
                owner.AddTarget(GetActionType(), bestTarget);
            }

            return result;
        }

        // PORTED_RVA: 0x46afef4
        private float GetPathLength(NavMeshPath path)
        {
            if (path.corners.Length < 2)
            {
                return 0f;
            }

            float length = 0f;
            for (int i = 1; i < path.corners.Length; i++)
            {
                length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
            }
            return length;
        }

        // PORTED_RVA: 0x46b0050
        protected override TargetType GetActionType()
        {
            return TargetType.Loot;
        }
    }
}
