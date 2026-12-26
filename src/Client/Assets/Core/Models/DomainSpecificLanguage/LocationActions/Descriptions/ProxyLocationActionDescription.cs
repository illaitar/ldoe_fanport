// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ProxyLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ProxyLocationActionDescription : SimpleLocationActionDescription
    {
        public string ProxyLocationActionId
        {
            // PORTED_RVA: 0x45e1750
            get;
        }

        public IReward CancelReward
        {
            // PORTED_RVA: 0x45e1758
            get;
        }

        public IReward SuccessCompleteReward
        {
            // PORTED_RVA: 0x45e1760
            get;
        }

        public bool IsSimple
        {
            // PORTED_RVA: 0x45e1768
            get;
        }

        // PORTED_RVA: 0x45da1ec
        public ProxyLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ProxyLocationActionId = descrNode.GetString("proxy_location_action_id", string.Empty);
            CancelReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("cancel_reward"));
            SuccessCompleteReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("success_complete_reward"));
            IsSimple = descrNode.GetBool("is_simple");
        }
    }
}
