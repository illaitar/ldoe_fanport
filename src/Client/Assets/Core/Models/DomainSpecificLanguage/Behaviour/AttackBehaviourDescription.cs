// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.AttackBehaviourDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public abstract class AttackBehaviourDescription : BehaviourDescription
    {
        // PORTED_RVA: 0x4673dc0
        public ITargetSelectorDescription Target { get; private set; }

        // PORTED_RVA: 0x4673dd0
        public float SpeedModifier { get; }

        // PORTED_RVA: 0x4673dd8
        public List<string> ActivateStates { get; }

        // PORTED_RVA: 0x4673de0
        public bool HiDefinition { get; }

        // PORTED_RVA: 0x4673de8
        public AttackBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Target = BuildTypedDescription<ITargetSelectorDescription>(descrNode.GetNode("target"));
            SpeedModifier = descrNode.GetFloat("speed_modifier", 1f);
            ActivateStates = descrNode.GetStringList("activate_states");
            HiDefinition = descrNode.GetBool("hi_definition", false);
        }
    }
}
