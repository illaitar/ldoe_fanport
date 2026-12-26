// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SwitchWeaponTreeNode
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SwitchWeaponTreeNode : BehaviourTreeNode<SwitchWeaponTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a39f8
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            float totalWeightSum = _description.TotalWeightSum;
            float roll = Random.Range(0f, 1f);
            float sum = 0f;
            foreach (KeyValuePair<string, float> kvp in _description.Weapons)
            {
                sum += kvp.Value;
                if (sum / totalWeightSum >= roll)
                {
                    behaviourOwner.SwitchDefaultWeapon(kvp.Key, false);
                    break;
                }
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46a3ba4
        public SwitchWeaponTreeNode()
        {
        }
    }
}
