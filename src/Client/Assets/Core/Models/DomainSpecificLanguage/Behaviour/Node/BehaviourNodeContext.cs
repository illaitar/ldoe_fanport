// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node.BehaviourNodeContext
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node
{
    public sealed class BehaviourNodeContext : IBehaviourNodeContext
    {
        // PORTED_RVA: 0x46cd07c
        public double DeltaTime { get; set; }

        // PORTED_RVA: 0x46cd08c
        public EBehaviourTreeNodeResult BehaviourResult { get; set; }

        // PORTED_RVA: 0x46cd09c
        public CharacterModel Owner { get; set; }

        // PORTED_RVA: 0x46cd074
        public BehaviourNodeContext()
        {
        }
    }
}
