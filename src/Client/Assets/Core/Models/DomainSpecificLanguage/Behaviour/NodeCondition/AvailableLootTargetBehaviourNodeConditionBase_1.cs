// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AvailableLootTargetBehaviourNodeConditionBase`1
using System.Collections.Generic;
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AvailableLootTargetBehaviourNodeConditionBase<T> : BehaviourNodeCondition<T> where T : class, IBehaviourNodeConditionDescription
    {
        // PORTED_RVA: 0x7b26178
        protected virtual TargetType GetActionType()
        {
            return TargetType.Loot;
        }

        // PORTED_RVA: 0x7b26180
        public override bool Check(Player player, LocationModel location, CharacterModel owner)
        {
            List<IRaidTarget> raidTargets = location.RaidObjects[GetActionType()];
            List<Vector3> directions = new List<Vector3>
            {
                new Vector3(0f, 0f, 1f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, 0f, -1f),
                new Vector3(-1f, 0f, 0f),
            };

            foreach (IRaidTarget raidTarget in raidTargets)
            {
                Vector3 coordinates = raidTarget.GetCoordinates(location);
                float radius = raidTarget.GetRadius();
                foreach (Vector3 direction in directions)
                {
                    NavMeshPath path = new NavMeshPath();
                    NavMesh.CalculatePath(owner.Position, coordinates + direction * radius, owner.AvatarDescription.AreaMask, path);
                    if (path.status == NavMeshPathStatus.PathComplete)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x7b26814
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x7b26818
        public AvailableLootTargetBehaviourNodeConditionBase()
        {
        }
    }
}
