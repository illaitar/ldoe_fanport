// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SlotMachineLocationActionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SlotMachineLocationActionDescription : LocationActionDescriptionBase
    {
        public IReward StartReward
        {
            // PORTED_RVA: 0x45e3390
            get;
        }

        public IReward CompleteReward
        {
            // PORTED_RVA: 0x45e3398
            get;
        }

        // PORTED_RVA: 0x45e33a0
        public SlotMachineLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartReward = BuildTypedDescription<IReward>(descrNode.GetNode("start_reward"));
            CompleteReward = BuildTypedDescription<IReward>(descrNode.GetNode("complete_reward"));
        }
    }
}
