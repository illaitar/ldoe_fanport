// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetRandomSkinReward.WeightSkinDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.SetRandomSkinReward
{
    public sealed class WeightSkinDescription : Description.Description
    {
        // PORTED_RVA: 0x473ac2c
        public IAmount Weight { get; }

        // PORTED_RVA: 0x473ac34
        public IIdentified Skin { get; }

        // PORTED_RVA: 0x473a81c
        public WeightSkinDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Weight = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("weight", 1) });
            Skin = CreateSkinDescription(descrNode.GetNode("skin"));
        }

        // PORTED_RVA: 0x473ac3c
        private static IIdentified CreateSkinDescription(IDictionary<string, object> node)
        {
            string type = node.GetString("type", "");
            if (type == "bodypart")
            {
                return new BodypartSkinDescription(node);
            }
            if (type == "bike")
            {
                return new TransportSkinDescription(node);
            }
            throw new ArgumentOutOfRangeException();
        }
    }
}
