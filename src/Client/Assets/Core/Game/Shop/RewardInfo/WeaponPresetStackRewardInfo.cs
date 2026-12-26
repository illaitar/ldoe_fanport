// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.WeaponPresetStackRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class WeaponPresetStackRewardInfo : RewardInfo<WeaponPresetStackReward>
    {
        // PORTED_RVA: 0x48f205c
        public WeaponPresetStackRewardInfo(GameManager manager, WeaponPresetStackReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48f20c0
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            string stackId = _reward.Stack;
            if (string.IsNullOrEmpty(stackId))
            {
                return;
            }

            if (!_manager.References.InventoryStackViews.TryGetValue(stackId, out InventoryStackView stackView))
            {
                return;
            }

            SingleRewardInfo info = new SingleRewardInfo(stackView.Id, stackView.Sprite, 1.0, stackView.Name, stackView.Description);
            info.SetViewId(_reward.ViewId);
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            info.SetPreview3D(PreviewHelper.GetWeapon3dPreviewDescription(_reward.Stack));
            _rewardInfo.Add(info);
        }
    }
}
