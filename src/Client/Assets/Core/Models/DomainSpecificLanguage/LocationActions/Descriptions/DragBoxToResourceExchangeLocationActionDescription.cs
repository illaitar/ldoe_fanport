// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DragBoxToResourceExchangeLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DragBoxToResourceExchangeLocationActionDescription : DelayLocationActionDescription
    {
        public string ConverterGroupId
        {
            // PORTED_RVA: 0x45dbc4c
            get;
        }

        public IReward Reward
        {
            // PORTED_RVA: 0x45dbc54
            get;
        }

        // PORTED_RVA: 0x45dbc5c
        public DragBoxToResourceExchangeLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ConverterGroupId = descrNode.GetString("converter_group_id", string.Empty);
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
        }
    }
}
