// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NullBehaviourDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class NullBehaviourDescription : TypedDescription, IBehaviourDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x467a488
        public IReward DisposeReward { get; }

        // PORTED_RVA: 0x467a490
        public string BlackboardDataId { get; }

        // PORTED_RVA: 0x467a498
        public NullBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("dispose_reward");
            DisposeReward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", string.Empty), rewardNode);
            BlackboardDataId = descrNode.GetString("blackboard", string.Empty);
        }

        // PORTED_RVA: 0x467a66c
        public IBehaviour GetBehaviour()
        {
            return new NullBehaviour(this);
        }

        // PORTED_RVA: 0x467a6c4
        public void PrepareOwner(CharacterModel owner)
        {
        }
    }
}
