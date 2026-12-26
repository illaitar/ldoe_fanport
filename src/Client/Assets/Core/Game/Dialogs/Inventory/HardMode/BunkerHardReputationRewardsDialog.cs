// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.BunkerHardReputationRewardsDialog
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class BunkerHardReputationRewardsDialog : OkNotifyDialog
    {
        [Space]
        public Image BaseRewardIcon;
        public CustomText BaseRewardCaption;
        public CustomText BaseRewardDescription;
        [Space]
        public List<BunkerHardReputationRewardController> Rewards;

        // PORTED_RVA: 0x50c3b38
        public void Setup(BunkerHardReputationViewDescription view)
        {
            BaseRewardIcon.sprite = _manager.LoadManager.GetSprite(view.DefaultRewardIcon);
            BaseRewardIcon.SetNativeSize();
            BaseRewardCaption.text = LocalizationManager.GetTranslation(view.DefaultRewardCaption);
            BaseRewardDescription.text = LocalizationManager.GetTranslation(view.DefaultRewardDescription);

            int index = 0;
            foreach (KeyValuePair<string, BunkerHardReputationRewardViewDescription> kvp in view.Rewards)
            {
                Rewards[index].Init(_manager, view, kvp.Key);
                index++;
            }

            while (index < Rewards.Count)
            {
                Rewards[index].Dispose();
                index++;
            }
        }

        // PORTED_RVA: 0x50c3e24
        protected override void OnHidden()
        {
            base.OnHidden();
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x50c3e5c
        public override void Dispose()
        {
            foreach (BunkerHardReputationRewardController reward in Rewards)
            {
                reward.Dispose();
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x50c3fa4
        public BunkerHardReputationRewardsDialog()
        {
        }
    }
}
