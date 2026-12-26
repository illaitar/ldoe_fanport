// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.DetectPlayerBehaviourDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class DetectPlayerBehaviourDescription : AttackBehaviourDescription
    {
        // PORTED_RVA: 0x4678e1c
        public IRequirement DetectRequirement { get; }

        // PORTED_RVA: 0x4678e24
        public IReward DetectReward { get; }

        // PORTED_RVA: 0x4678e2c
        public IReward UndetectReward { get; }

        // PORTED_RVA: 0x4678e34
        public DetectPlayerBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> detectReqNode = descrNode.GetNode("detect_requirement");
            DetectRequirement = FactoryManager.Factory.Build<IRequirement>(detectReqNode.GetString("type", string.Empty), detectReqNode);

            IDictionary<string, object> detectRewardNode = descrNode.GetNode("detect_reward");
            DetectReward = FactoryManager.Factory.Build<IReward>(detectRewardNode.GetString("type", string.Empty), detectRewardNode);

            IDictionary<string, object> undetectRewardNode = descrNode.GetNode("undetect_reward");
            UndetectReward = FactoryManager.Factory.Build<IReward>(undetectRewardNode.GetString("type", string.Empty), undetectRewardNode);
        }

        // PORTED_RVA: 0x46791a8
        public override IBehaviour GetBehaviour()
        {
            return new DetectPlayerBehaviour(this);
        }
    }
}
