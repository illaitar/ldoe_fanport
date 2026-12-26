// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SetSkinRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Client.UI.Common.Preview.RewardPreviewViewDescription;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public abstract class SetSkinRewardInfo : RewardInfo<SetSkinReward>
    {
        // PORTED_RVA: 0x48d1cdc
        protected SetSkinRewardInfo(GameManager manager, SetSkinReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48d21cc
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            InventoryStackView stackView = _manager.References.InventoryStackViews[_reward.SkinStackId];
            SingleRewardInfo info = new SingleRewardInfo(
                stackView.Id,
                stackView.Sprite,
                1.0,
                stackView.Name,
                stackView.Description,
                null,
                true,
                null,
                ViewAction);
            info.SetPreview3D(GetRewardPreview());
            info.SetViewId(_reward.ViewId);
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            _rewardInfo.Add(info);
        }

        // PORTED_RVA: 0x48d2438
        private void ViewAction()
        {
            if (!CheckToView())
            {
                return;
            }

            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "caption_term", GetSkinMessage() },
                { "sprite", GetSpriteId() }
            };
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("new_skin_notify", param));
        }

        protected abstract bool CheckToView();
        protected abstract string GetSpriteId();
        protected abstract string GetSkinMessage();
        protected abstract IRewardPreviewDescription GetRewardPreview();
    }
}
