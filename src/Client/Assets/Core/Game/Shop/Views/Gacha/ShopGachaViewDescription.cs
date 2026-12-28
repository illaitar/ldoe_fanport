// PORTED_CLASS: Assets.Core.Game.Shop.Views.Gacha.ShopGachaViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Shop.Views.Gacha
{
    public class ShopGachaViewDescription : Description
    {
        // PORTED_RVA: 0x48aa860
        public string Name { get; }

        // PORTED_RVA: 0x48aa868
        public string Title { get; }

        // PORTED_RVA: 0x48aa870
        public string InboxSprite { get; }

        // PORTED_RVA: 0x48aa878
        public string BigSprite { get; }

        // PORTED_RVA: 0x48aa880
        public string Prefab { get; }

        // PORTED_RVA: 0x48aa888
        public string PrefabAddressable { get; }

        // PORTED_RVA: 0x48aa890
        public string BuyDialogShopPackId { get; }

        // PORTED_RVA: 0x48aa898
        public string RewardsDescription { get; }

        // PORTED_RVA: 0x48aa8a0
        public IReward ViewReward { get; }

        // PORTED_RVA: 0x48aa8a8
        public List<string> FramedItemsIds { get; }

        // PORTED_RVA: 0x48aa8b0
        public string Material { get; }

        // PORTED_RVA: 0x48aa8b8
        public ShopGachaViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", string.Empty);
            Title = descrNode.GetString("title", string.Empty);
            InboxSprite = descrNode.GetString("inbox_sprite", string.Empty);
            BigSprite = descrNode.GetString("big_sprite", string.Empty);
            Prefab = descrNode.GetString("prefab", string.Empty);
            PrefabAddressable = descrNode.GetString("prefab_addressable", string.Empty);
            BuyDialogShopPackId = descrNode.GetString("buy_dialog_shop_pack", string.Empty);
            RewardsDescription = descrNode.GetString("rewards_description", string.Empty);
            if (descrNode.ContainsKey("view_reward"))
            {
                ViewReward = BuildTypedDescription<IReward>(descrNode.GetNode("view_reward"));
            }

            FramedItemsIds = descrNode.GetStringList("framed_items");
            Material = descrNode.GetString("material", string.Empty);
        }
    }
}
