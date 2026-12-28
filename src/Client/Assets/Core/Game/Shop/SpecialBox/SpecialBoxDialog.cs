// PORTED_CLASS: Assets.Core.Game.Shop.SpecialBox.SpecialBoxDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Shop.SpecialBox
{
    public sealed class SpecialBoxDialog : OkNotifyDialog
    {
        [Space]
        public Image TitleIcon;
        public CustomText TitleLabel;
        public Localize DescriptionLocalize;
        [Space]
        public List<RewardCell> RewardCells;
        public StateGroup CellsQuantityStateGroup;

        // PORTED_RVA: 0x48b2e84
        public void Setup(List<SingleRewardInfo> rewardsInfo, string title, string iconSprite, string descriptionLocalize = default)
        {
            SetRewardsQuantityMode(rewardsInfo.Count);
            RewardsDrawer.DrawRewards(_manager, RewardCells, rewardsInfo);
            TitleLabel.text = LocalizationManager.GetTermTranslation(title, true);
            if (TitleIcon != null)
            {
                TitleIcon.sprite = _manager.LoadManager.GetSprite(iconSprite);
                TitleIcon.SetNativeSize();
            }

            DescriptionLocalize.SetTerm(string.IsNullOrEmpty(descriptionLocalize)
                ? "shop_ads_pack_reward_sent_to_inbox_label"
                : descriptionLocalize);
        }

        // PORTED_RVA: 0x48b3034
        private void SetRewardsQuantityMode(int rewardsCount)
        {
            if (CellsQuantityStateGroup == null)
            {
                return;
            }

            int state = rewardsCount > 4 ? (rewardsCount > 8 ? 2 : 1) : 0;
            CellsQuantityStateGroup.State = state;
        }

        // PORTED_RVA: 0x48b30e0
        public SpecialBoxDialog()
        {
        }
    }
}
