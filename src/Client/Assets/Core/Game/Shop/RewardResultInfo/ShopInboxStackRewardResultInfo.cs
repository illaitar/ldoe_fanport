// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.ShopInboxStackRewardResultInfo
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class ShopInboxStackRewardResultInfo : RewardResultInfo<ShopInboxRewardResult>
    {
        // PORTED_RVA: 0x48c1824
        private static readonly IDictionary<string, IShopInboxRewardResultInfoBuilder> _builders = new Dictionary<string, IShopInboxRewardResultInfoBuilder>();

        // PORTED_RVA: 0x48c0c48
        public ShopInboxStackRewardResultInfo(GameManager manager, ShopInboxRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c0ca8
        protected override void BuildRewardResultInfo()
        {
            if (_builders.Count == 0)
            {
                RegisterBuilders();
            }
            ShopInboxItemDescription itemDescription = _manager.References.ShopInboxItemsDescription.Items[_rewardResult.ItemId];
            ShopInboxItemGroupDescription groupDescription = _manager.References.ShopInboxItemsDescription.Groups[itemDescription.GroupId];
            IShopInboxRewardResultInfoBuilder builder = _builders.ContainsKey(groupDescription.Type) ? _builders[groupDescription.Type] : _builders["default"];
            _rewardResultInfo.Add(builder.Build(_rewardResult));
        }

        // PORTED_RVA: 0x48c10dc
        private void RegisterBuilders()
        {
            _builders.Add("dota_gacha", new ShopInboxDotaGachaRewardResultInfoBuilder(_manager.References));
            _builders.Add("special_box", new ShopInboxSpecialBoxRewardResultInfoBuilder(_manager.References));
            _builders.Add("pool_gacha", new ShopInboxPoolGachaRewardResultInfoBuilder(_manager.References));
            _builders.Add("stack", new ShopInboxStackRewardResultInfoBuilder(_manager.References));
            _builders.Add("default", new ShopInboxStackRewardResultInfoBuilder(_manager.References));
            _builders.Add("weapon_stack", new ShopInboxWeaponStackRewardResultInfoBuilder(_manager.References));
        }

        // PORTED_RVA: 0x48c1758
        private static void ResetStatics()
        {
            _builders.Clear();
        }
    }
}
