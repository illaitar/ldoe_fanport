// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.VignetteNotifyLocationActionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class VignetteNotifyLocationActionDescription : OverlayDialogLocationActionDescription
    {
        public IReward Reward
        {
            // PORTED_RVA: 0x45e72d0
            get;
        }

        // PORTED_RVA: 0x45e72d8
        public VignetteNotifyLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }
    }
}
