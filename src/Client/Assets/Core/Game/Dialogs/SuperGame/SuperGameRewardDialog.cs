// PORTED_CLASS: Assets.Core.Game.Dialogs.SuperGame.SuperGameRewardDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.SuperGame.Descriptions;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.SuperGame
{
    public class SuperGameRewardDialog : OkNotifyDialog
    {
        [Space]
        public GameObject BonusGo;
        [Space]
        public Image Icon;
        public GameObject RewardBackground;
        public CustomText RewardAmount;
        public Image BonusIcon;
        [Space]
        public CustomText Count;

        // PORTED_RVA: 0x4ddc8b4
        public void Setup(SuperGameDialogViewDescription superGameView, SuperGameRewardViewDescription rewardView)
        {
            InventoryStackView stackView = _manager.References.InventoryStackViews[rewardView.StackId];
            Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            Icon.SetNativeSize();
            bool hasAmount = !string.IsNullOrEmpty(rewardView.RewardAmount);
            RewardBackground.SetSafeActive(hasAmount);
            RewardAmount.gameObject.SetSafeActive(hasAmount);
            if (hasAmount)
            {
                RewardAmount.text = rewardView.RewardAmount;
            }
            if (!_manager.References.Requirements[superGameView.BonusRequirementId].Requirement.Check(_manager.Player))
            {
                BonusGo.SetSafeActive(false);
                return;
            }
            InventoryStackView bonusStackView = _manager.References.InventoryStackViews[rewardView.BonusStackId];
            BonusIcon.sprite = _manager.LoadManager.GetSprite(bonusStackView.Sprite);
            Count.text = string.Format(" +{0}", rewardView.BonusStackCount);
            BonusGo.SetSafeActive(rewardView.BonusStackCount > 0);
        }

        // PORTED_RVA: 0x4ddcc88
        public SuperGameRewardDialog()
        {
        }
    }
}
