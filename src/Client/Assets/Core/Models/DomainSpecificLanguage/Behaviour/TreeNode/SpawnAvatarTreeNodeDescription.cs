// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SpawnAvatarTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SpawnAvatarTreeNodeDescription : BehaviourTreeNodeDescription<SpawnAvatarTreeNode>
    {
        // PORTED_RVA: 0x46a2cf0
        public string Avatar { get; }

        // PORTED_RVA: 0x46a2cf8
        public IPointOfInterest Point { get; }

        // PORTED_RVA: 0x46a2d00
        public float Rotation { get; }

        // PORTED_RVA: 0x46a2d08
        public string Behaviour { get; }

        // PORTED_RVA: 0x46a2d10
        public List<string> Parties { get; }

        // PORTED_RVA: 0x46a2d18
        public int Amount { get; }

        // PORTED_RVA: 0x46a2d20
        public IReward Reward { get; }

        // PORTED_RVA: 0x46a2d28
        public SpawnAvatarTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Avatar = descrNode.GetString("avatar", string.Empty);
            Point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
            Rotation = descrNode.GetFloat("rotation", 0f);
            Behaviour = descrNode.GetString("behaviour", string.Empty);
            Parties = descrNode.GetStringList("parties");
            Amount = descrNode.GetInt("amount", 1);

            IDictionary<string, object> rewardNode = descrNode.TryGetNode("reward");
            if (rewardNode != null && rewardNode.Count > 0)
            {
                string type = rewardNode.GetString("type", string.Empty);
                Reward = FactoryManager.Factory.Build<IReward>(type, new object[] { rewardNode });
            }
        }
    }
}
