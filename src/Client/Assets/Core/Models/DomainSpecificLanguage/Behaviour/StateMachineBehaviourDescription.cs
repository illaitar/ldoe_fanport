// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.StateMachineBehaviourDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class StateMachineBehaviourDescription : BehaviourDescription
    {
        // PORTED_RVA: 0x467d3ac
        public string StartNode { get; }

        // PORTED_RVA: 0x467d3b4
        public IDictionary<string, IBehaviourNodeDescription> Nodes { get; }

        // PORTED_RVA: 0x467d3bc
        public bool RunOnPlayerDeath { get; }

        // PORTED_RVA: 0x467d284
        public StateMachineBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartNode = descrNode.GetString("start_node", "");
            Nodes = BuildTypedDictionaryDescription<IBehaviourNodeDescription>(descrNode.GetNode("nodes"));
            RunOnPlayerDeath = descrNode.GetBool("run_on_player_death", false);
        }

        // PORTED_RVA: 0x467d3c4
        public override IBehaviour GetBehaviour()
        {
            return new StateMachineBehaviour(this);
        }
    }
}
