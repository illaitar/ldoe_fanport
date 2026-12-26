// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.WeaponInventoryStackRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class WeaponInventoryStackRewardInfo : RewardInfo<WeaponInventoryStackReward>
    {
        // PORTED_RVA: 0x48f0c84
        public WeaponInventoryStackRewardInfo(GameManager gameManager, WeaponInventoryStackReward weaponInventoryStackReward)
            : base(gameManager, weaponInventoryStackReward)
        {
        }

        // PORTED_RVA: 0x48f0ce8
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            InventoryStackView stackView = _manager.References.InventoryStackViews[_reward.Stack];
            SingleRewardInfo info = new SingleRewardInfo(stackView.Id, stackView.Sprite, 1.0, stackView.Name, stackView.Description);
            WeaponInventoryStack weaponStack = _reward.GetWeaponStack(_manager.Player);
            info.SetInventoryStack(weaponStack);
            info.SetWeaponDots(false, WeaponStackSlotsHelper.GetSlotsInfo(_manager.References, weaponStack));
            info.SetHasPerk(!string.IsNullOrEmpty(weaponStack.GetPerkId(_manager.Player, _manager.EntityContext.Arguments)));
            info.SetPerk(WeaponStackSlotsHelper.GetPerk(_manager, weaponStack));
            info.SetStats(WeaponStackSlotsHelper.GetWeaponStats(_manager.References, _manager.Player, weaponStack));
            info.SetViewId(_reward.ViewId);
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            info.SetRank(SingleRewardBuilderHelper.CalculateRank(_manager, _reward.Stack));
            info.SetPreview3D(PreviewHelper.GetWeapon3dPreviewDescription(_reward.Stack));
            _rewardInfo.Add(info);
        }
    }
}
