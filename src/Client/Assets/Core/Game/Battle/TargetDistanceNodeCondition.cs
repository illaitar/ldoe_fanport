// PORTED_CLASS: Assets.Core.Game.Battle.TargetDistanceNodeCondition
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public class TargetDistanceNodeCondition : TypedDescription, IBehaviourConditionDescription
    {
        public bool IsEnemy;
        public string TargetId;
        public string Checker;
        public float Distance;

        // PORTED_RVA: 0x4a4952c
        public TargetDistanceNodeCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            IsEnemy = descrNode.GetBool("is_enemy", false);
            Distance = descrNode.GetFloat("distance", 0f);
            Checker = descrNode.GetString("checker", "");
            TargetId = descrNode.GetString("target", "");
        }

        // PORTED_RVA: 0x4a4968c
        public bool Check(Player player)
        {
            ILocationObject target = IsEnemy ? player.Character.EnemyTarget.Item : player.Character.UseTarget.Item;
            return CheckTarget(player, target) && CheckDistance(player, target);
        }

        // PORTED_RVA: 0x4a49734
        private bool CheckTarget(Player player, ILocationObject target)
        {
            if (target == null)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(TargetId) && target.LocationObjectId != TargetId)
            {
                return false;
            }

            return player.Context.References.LocationObjectCheckers[Checker].Check(
                player.Context.BattleContext,
                player.Character,
                target,
                EmptyReasoner.Default);
        }

        // PORTED_RVA: 0x4a49914
        private bool CheckDistance(Player player, ILocationObject target)
        {
            Vector3 targetPos = target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 playerPos = player.Character.Position;
            float dx = playerPos.x - targetPos.x;
            float dz = playerPos.z - targetPos.z;
            return dx * dx + dz * dz <= Distance * Distance;
        }
    }
}
