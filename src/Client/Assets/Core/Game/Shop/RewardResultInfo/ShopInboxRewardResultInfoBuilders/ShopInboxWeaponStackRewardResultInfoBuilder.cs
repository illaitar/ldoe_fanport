// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders.ShopInboxWeaponStackRewardResultInfoBuilder
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Shop.ShopInboxItem;
using Client.Models.References;

namespace Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders
{
    public class ShopInboxWeaponStackRewardResultInfoBuilder : ShopInboxRewardResultInfoBuilder
    {
        // PORTED_RVA: 0x48c1728
        public ShopInboxWeaponStackRewardResultInfoBuilder(References references)
            : base(references)
        {
        }

        // PORTED_RVA: 0x48c3a14
        public override SingleRewardResultInfo Build(ShopInboxRewardResult rewardResult)
        {
            ShopInboxItemDescription itemDescription = _references.ShopInboxItemsDescription.Items[rewardResult.ItemId];
            InventoryStackDescription stackDescription = _references.InventoryStacks[rewardResult.ItemId];

            WeaponStackShopInboxRewardResult weaponRewardResult = rewardResult as WeaponStackShopInboxRewardResult;
            IDictionary<string, object> initNode = weaponRewardResult != null
                ? (IDictionary<string, object>)weaponRewardResult.GetWeaponInitNode()
                : new Dictionary<string, object>();

            WeaponInventoryStack weaponStack = (WeaponInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(
                stackDescription.Type,
                stackDescription.Id,
                stackDescription,
                initNode);

            InventoryStackView stackView = _references.InventoryStackViews[itemDescription.StackId];
            string spriteId;
            string material;
            bool hidePoints;
            if (weaponRewardResult != null)
            {
                spriteId = !string.IsNullOrEmpty(weaponRewardResult.RewardInfoData.Sprite)
                    ? stackView.CustomSprites[weaponRewardResult.RewardInfoData.Sprite]
                    : stackView.Sprite;
                material = !string.IsNullOrEmpty(weaponRewardResult.RewardInfoData.Material)
                    ? weaponRewardResult.RewardInfoData.Material
                    : null;
                hidePoints = weaponRewardResult.RewardInfoData.HidePoints;
            }
            else
            {
                spriteId = stackView.Sprite;
                material = null;
                hidePoints = false;
            }

            SingleRewardResultInfo resultInfo = new SingleRewardResultInfo(
                stackView.Id,
                spriteId,
                rewardResult.Amount,
                stackView.Name,
                stackView.Description,
                material);
            resultInfo.SetWeaponInfo(weaponStack, WeaponStackSlotsHelper.GetSlotsInfo(_references, weaponStack), hidePoints);
            return resultInfo;
        }
    }
}
