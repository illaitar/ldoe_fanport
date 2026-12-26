// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.OpenDiscordDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Models.Content;
using UnityEngine;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class OpenDiscordDialog : YesNowNotifyDialog
    {
        // PORTED_RVA: 0x4f16fc8
        protected override void OnInit()
        {
            base.OnInit();
            BackgroundButton.interactable = false;
        }

        // PORTED_RVA: 0x4f16ff0
        protected override void OnBackgroundButtonClick()
        {
            SendDiscordAnalyticsEvent(string.Empty);
            base.OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4f170b0
        protected override void OnConfirmButtonClick()
        {
            base.OnConfirmButtonClick();
            SendDiscordAnalyticsEvent("discord");
            ContentView contentView = _manager.References.ContentViews["discord_dialog"];
            string url = contentView.ParamsNode.GetNode("discord").GetString("url", string.Empty);
            Application.OpenURL(url);
        }

        // PORTED_RVA: 0x4f1701c
        private void SendDiscordAnalyticsEvent(string discordLabel)
        {
            int starsCount = GetParam("stars_count", 0);
            _manager.AnalyticsManager.EnqueueDevToDevEvent("rating", "stars", discordLabel, starsCount, string.Empty);
        }

        // PORTED_RVA: 0x4f171e0
        public OpenDiscordDialog()
        {
        }
    }
}
