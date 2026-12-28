// PORTED_CLASS: Assets.Core.Models.Shop.ShopGacha.ShopGachaDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Shop.ShopGacha
{
    public class ShopGachaDescription : Description.Description
    {
        // PORTED_RVA: 0x5bda148
        // PORTED_RVA: 0x5bda150
        public IReward MainReward { get; private set; }

        // PORTED_RVA: 0x5bda158
        // PORTED_RVA: 0x5bda160
        public IReward OtherReward { get; private set; }

        // PORTED_RVA: 0x5bda168
        public ShopGachaDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MainReward = BuildTypedDescription<IReward>(descrNode.GetNode("main_reward"));
            OtherReward = BuildTypedDescription<IReward>(descrNode.GetNode("other_reward"));
        }
    }
}
