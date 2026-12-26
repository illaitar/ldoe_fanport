// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.SwitchWeaponDetectBehaviourDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class SwitchWeaponDetectBehaviourDescription : SwitchWeaponAttackBehaviourDescription
    {
        // PORTED_RVA: 0x467dc90
        public IRequirement DetectRequirement { get; }

        // PORTED_RVA: 0x467dc98
        public IReward DetectReward { get; }

        // PORTED_RVA: 0x467d9fc
        public SwitchWeaponDetectBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> reqNode = descrNode.GetNode("detect_requirement");
            DetectRequirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", ""), reqNode);
            IDictionary<string, object> rewardNode = descrNode.GetNode("detect_reward");
            DetectReward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", ""), rewardNode);
        }

        // PORTED_RVA: 0x467dca0
        public override IBehaviour GetBehaviour()
        {
            return new SwitchWeaponDetectBehaviour(this);
        }
    }
}
