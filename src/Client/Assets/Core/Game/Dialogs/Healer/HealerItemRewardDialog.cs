// PORTED_CLASS: Assets.Core.Game.Dialogs.Healer.HealerItemRewardDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Healer.View;
using Framework.Legacy.Core.Awaiter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Healer
{
    public class HealerItemRewardDialog : ModalDialogController
    {
        public CustomText Caption;
        public CustomText Text;
        public Image Icon;
        public GameObject DurationPanel;
        public CustomText Duration;

        // PORTED_RVA: 0x4ffcd78
        protected override void OnShow()
        {
            base.OnShow();
            int index = _manager.Player.PlayerHealerModel.Indices[_manager.Player.PlayerHealerModel.SelectedItem];
            HealerItemView itemView = _manager.References.HealerViews["0"].Items[index];
            Caption.text = itemView.EffectName.GetLabel(_manager.Player);
            Text.text = itemView.EffectDescription.GetLabel(_manager.Player);
            Icon.sprite = _manager.LoadManager.GetSprite(itemView.Image);
            Icon.SetNativeSize();
            double duration = itemView.Duration.Generate(_manager.Player);
            DurationPanel.SetActive(duration > 0.0);
            Duration.text = TextHelper.ParsTime(duration);
        }

        // PORTED_RVA: 0x4ffd274
        public override void Dispose()
        {
            base.Dispose();
            Caption = null;
            Text = null;
        }

        // PORTED_RVA: 0x4ffd2a8
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4ffd2b0
        private void OnCloseClick()
        {
            Hide();
        }

        // PORTED_RVA: 0x4ffd2b8
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4ffd34c
        public HealerItemRewardDialog()
        {
        }
    }
}
