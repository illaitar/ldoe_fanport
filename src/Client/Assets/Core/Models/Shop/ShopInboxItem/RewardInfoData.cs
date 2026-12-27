// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.RewardInfoData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class RewardInfoData : Description.Description
    {
        public string Sprite { get; }
        public string Material { get; }
        public bool HidePoints { get; }

        // PORTED_RVA: 0x5bca274
        public RewardInfoData(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Sprite = descrNode.GetString("sprite", string.Empty);
            Material = descrNode.GetString("material", string.Empty);
            HidePoints = descrNode.GetBool("hide_points", false);
        }
    }
}
