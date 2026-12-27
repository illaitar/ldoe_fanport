// PORTED_CLASS: Assets.Core.Game.Dialogs.SuperGame.RewardStackNotifyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.SuperGame
{
    public class RewardStackNotifyDialog : OkNotifyDialog
    {
        [Space]
        public Image Icon;
        public GameObject RewardBackground;
        public CustomText RewardAmount;
        [Space]
        public CustomText TitleText;
        public CustomText DescriptionText;

        // PORTED_RVA: 0x4dd980c
        protected override void OnShow()
        {
            base.OnShow();
            InventoryStackView stackView = _manager.References.InventoryStackViews[GetParam<string>("stack_id")];
            Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            Icon.SetNativeSize();
            string rewardAmount = GetParam<string>("reward_stack_amount");
            bool hasAmount = !string.IsNullOrEmpty(rewardAmount);
            RewardBackground.SetSafeActive(hasAmount);
            RewardAmount.gameObject.SetSafeActive(hasAmount);
            if (hasAmount)
            {
                RewardAmount.text = rewardAmount;
            }
            string title = GetParam<string>("title");
            IList<object> titleParams = GetParam<IList<object>>("title_parameters");
            TitleText.text = GetTextWithParameters(title, titleParams);
            string description = GetParam<string>("description");
            IList<object> descriptionParams = GetParam<IList<object>>("description_parameters");
            DescriptionText.text = GetTextWithParameters(description, descriptionParams);
        }

        // PORTED_RVA: 0x4dd9aa8
        private string GetTextWithParameters(string text, IList<object> parameters)
        {
            string translated = LocalizationManager.GetTermTranslation(text, true);
            if (parameters != null && parameters.Count > 0)
            {
                return string.Format(translated, parameters.ToArray());
            }
            return translated;
        }

        // PORTED_RVA: 0x4dd9bf4
        public RewardStackNotifyDialog()
        {
        }
    }
}
