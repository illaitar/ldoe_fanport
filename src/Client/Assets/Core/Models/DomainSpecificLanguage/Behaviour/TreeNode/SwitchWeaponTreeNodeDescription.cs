// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SwitchWeaponTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SwitchWeaponTreeNodeDescription : BehaviourTreeNodeDescription<SwitchWeaponTreeNode>
    {
        // PORTED_RVA: 0x46a3bec
        public Dictionary<string, float> Weapons { get; }

        // PORTED_RVA: 0x46a3bf4
        public float TotalWeightSum { get; }

        // PORTED_RVA: 0x46a3bfc
        public SwitchWeaponTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Weapons = new Dictionary<string, float>();
            IDictionary<string, object> weaponsNode = descrNode.GetNode("weapons");
            float sum = 0f;
            foreach (string key in weaponsNode.Keys)
            {
                float weight = weaponsNode.GetFloat(key, 0f);
                sum += weight;
                Weapons.Add(key, weight);
            }

            TotalWeightSum = sum;
        }
    }
}
