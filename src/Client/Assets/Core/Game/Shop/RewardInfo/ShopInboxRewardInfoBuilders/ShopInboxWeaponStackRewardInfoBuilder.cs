// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders.ShopInboxWeaponStackRewardInfoBuilder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Shop.ShopInboxItem;
using Client.UI.Common.Preview.RewardPreviewViewDescription;

namespace Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders
{
    public class ShopInboxWeaponStackRewardInfoBuilder : ShopInboxStackRewardInfoBuilder
    {
        // PORTED_RVA: 0x48f582c
        public ShopInboxWeaponStackRewardInfoBuilder(GameManager gameManager)
            : base(gameManager)
        {
        }

        // PORTED_RVA: 0x48f5830
        public override SingleRewardInfo Build(ShopInboxReward reward)
        {
            ShopInboxItemDescription itemDesc = _references.ShopInboxItemsDescription.Items[reward.StackId];
            InventoryStackDescription stackDesc = _references.InventoryStacks[reward.StackId];
            IDictionary<string, object> weaponInitNode = reward is WeaponStackShopInboxReward weaponReward
                ? weaponReward.GetWeaponInitNode(_manager.Player, _manager.EntityContext.Arguments)
                : new Dictionary<string, object>();
            WeaponInventoryStack weaponStack = (WeaponInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(
                stackDesc.Type,
                stackDesc.Id,
                stackDesc,
                weaponInitNode);
            weaponStack.SetAdditionalData(reward.AdditionalData);

            InventoryStackView stackView = _references.InventoryStackViews[itemDesc.StackId];
            string sprite = !string.IsNullOrEmpty(reward.RewardInfoData.Sprite)
                ? stackView.CustomSprites[reward.RewardInfoData.Sprite]
                : stackView.Sprite;
            string material = !string.IsNullOrEmpty(reward.RewardInfoData.Material)
                ? reward.RewardInfoData.Material
                : null;
            bool hidePoints = reward.RewardInfoData.HidePoints;
            int amount = reward.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            SingleRewardInfo info = new SingleRewardInfo(stackView.Id, sprite, amount, stackView.Name, stackView.Description, material);
            info.SetInventoryStack(weaponStack);
            info.SetWeaponDots(hidePoints, WeaponStackSlotsHelper.GetSlotsInfo(_references, weaponStack));
            info.SetHasPerk(!string.IsNullOrEmpty(weaponStack.GetPerkId(_manager.Player, _manager.EntityContext.Arguments)));
            info.SetPerk(WeaponStackSlotsHelper.GetPerk(_manager, weaponStack));
            info.SetStats(WeaponStackSlotsHelper.GetWeaponStats(_references, _manager.Player, weaponStack));
            info.SetViewId(reward.ViewId);
            info.SetRarity(reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(reward.AdditionalData.GetInt("weight", 0));
            info.SetRank(SingleRewardBuilderHelper.CalculateRank(_manager, reward.StackId));
            info.SetPreview3D(new WeaponRewardPreviewViewDescription(new Dictionary<string, object> { { "stack", reward.StackId } }));
            return info;
        }
    }
}
