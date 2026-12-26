// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterTurnBackLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterTurnBackLocationActionDescription : LocationActionDescriptionBase
    {
        public float InertiaDuration
        {
            // PORTED_RVA: 0x45d9508
            get;
        }

        public float WaitDuration
        {
            // PORTED_RVA: 0x45d9510
            get;
        }

        public IReward TurnBackReward
        {
            // PORTED_RVA: 0x45d9518
            get;
        }

        // PORTED_RVA: 0x45d9520
        public CharacterTurnBackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InertiaDuration = descrNode.GetFloat("inertia_duration");
            WaitDuration = descrNode.GetFloat("wait_duration");
            TurnBackReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("turn_back_reward"));
        }
    }
}
