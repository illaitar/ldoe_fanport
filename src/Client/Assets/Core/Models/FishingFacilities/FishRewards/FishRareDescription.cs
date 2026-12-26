// PORTED_CLASS: Assets.Core.Models.FishingFacilities.FishRewards.FishRareDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.FishingFacilities.FishRewards
{
    public class FishRareDescription : global::Assets.Core.Models.Description.Description
    {
        public Vector2 WeightRange { get; }
        public IReward Reward { get; }

        // PORTED_RVA: 0x5dd3b80
        public FishRareDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            WeightRange = descrNode.GetVector2("mass_range", default);
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
        }
    }
}
