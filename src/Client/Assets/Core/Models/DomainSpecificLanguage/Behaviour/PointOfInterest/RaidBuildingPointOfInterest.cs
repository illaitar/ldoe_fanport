// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RaidBuildingPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public abstract class RaidBuildingPointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46af4e4
        protected RaidBuildingPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        protected abstract TargetType GetActionType();

        // PORTED_RVA: 0x46b422c
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            IRaidTarget raidTarget = location.GetRaidTarget(GetActionType());
            owner.AddTarget(GetActionType(), raidTarget);

            Vector3 targetPos = raidTarget.GetCoordinates(location);
            float radius = raidTarget.GetRadius();
            List<Vector3> reachable = new List<Vector3>();
            List<Vector3> offsets = new List<Vector3>
            {
                new Vector3(0f, 0f, 1f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, 0f, -1f),
                new Vector3(-1f, 0f, 0f)
            };

            foreach (Vector3 offset in offsets)
            {
                NavMeshPath path = new NavMeshPath();
                Vector3 candidate = targetPos + offset * radius;
                if (NavMesh.CalculatePath(owner.Position, candidate, owner.AvatarDescription.AreaMask, path) && path.status == NavMeshPathStatus.PathComplete)
                {
                    reachable.Add(candidate);
                }
            }

            float minDistance = float.PositiveInfinity;
            foreach (Vector3 candidate in reachable)
            {
                float dist = Vector3.Distance(candidate, owner.Position);
                if (dist < minDistance)
                {
                    targetPos = candidate;
                    minDistance = dist;
                }
            }

            return targetPos;
        }
    }
}
