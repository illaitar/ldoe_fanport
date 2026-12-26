// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.FishingChestRewardInfo
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class FishingChestRewardInfo
    {
        public float Weight
        {
            // PORTED_RVA: 0x45dc264
            get;
        }

        public string Stack
        {
            // PORTED_RVA: 0x45dc26c
            get;
        }

        public Vector2 Amount
        {
            // PORTED_RVA: 0x45dc274
            get;
        }

        public IRequirement Requirement
        {
            // PORTED_RVA: 0x45dc27c
            get;
        }

        // PORTED_RVA: 0x45dc284
        public FishingChestRewardInfo(IDictionary<string, object> descrNode)
        {
            Weight = descrNode.GetFloat("weight");
            Stack = descrNode.GetString("stack", string.Empty);
            Amount = descrNode.GetVector2("amount");
            IDictionary<string, object> reqNode = descrNode.TryGetNode("requirement");
            Requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", string.Empty), reqNode);
        }
    }
}
