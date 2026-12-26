// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SiegeObjectByToolLocationActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SiegeObjectByToolLocationActionDescription : LocationActionDescriptionBase
    {
        public IReward DestroyReward
        {
            // PORTED_RVA: 0x45e31e0
            get;
        }

        // PORTED_RVA: 0x45e31e8
        public SiegeObjectByToolLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> node = descrNode.TryGetNode("destroy_reward");
            DestroyReward = FactoryManager.Factory.Build<IReward>(node.GetString("type"), node);
        }
    }
}
