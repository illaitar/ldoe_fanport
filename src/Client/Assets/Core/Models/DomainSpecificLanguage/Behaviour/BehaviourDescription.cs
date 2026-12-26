// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.BehaviourDescription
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
    public abstract class BehaviourDescription : TypedDescription, IBehaviourDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly bool _clearOnStart;

        // PORTED_RVA: 0x4674134
        public IReward DisposeReward { get; }

        // PORTED_RVA: 0x467413c
        public string BlackboardDataId { get; }

        // PORTED_RVA: 0x4673f24
        protected BehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> disposeRewardNode = descrNode.TryGetNode("dispose_reward");
            DisposeReward = FactoryManager.Factory.Build<IReward>(disposeRewardNode.GetString("type", string.Empty), disposeRewardNode);
            BlackboardDataId = descrNode.GetString("blackboard", string.Empty);
            _clearOnStart = descrNode.GetBool("clear_on_start", true);
        }

        public abstract IBehaviour GetBehaviour();

        // PORTED_RVA: 0x4674144
        public void PrepareOwner(CharacterModel owner)
        {
            if (!_clearOnStart)
            {
                return;
            }

            owner.ClearTarget();
            owner.ClearVars();
        }
    }
}
