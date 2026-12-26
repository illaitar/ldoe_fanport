// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.TooltipView
using Extensions;

namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class TooltipView : global::Assets.Core.Game.Battle.Gui.Tooltips.BaseTooltipView<global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams>
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _captionLabel;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _textLabel;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _gearScoreLabel;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _additionalTextLabel;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _separator;

        // PORTED_RVA: 0x4c8cec4
        protected override void InnerShow(global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams tooltipParams)
        {
            string statsSuffix = string.IsNullOrEmpty(tooltipParams.Stats) ? string.Empty : "\n\n" + tooltipParams.Stats;
            SetText(tooltipParams.Caption, tooltipParams.Description + statsSuffix, tooltipParams.AdditionalText);
            SetColor(tooltipParams.CaptionColor);
            _gearScoreLabel.SetText(tooltipParams.GearScore);
            _gearScoreLabel.gameObject.SetSafeActive(tooltipParams.ShowGearScore);
            _separator.enabled = tooltipParams.ShowSeparator;
        }

        // PORTED_RVA: 0x4c8cfd8
        private void SetText(string caption, string text, string additionalText)
        {
            _captionLabel.text = caption;
            _textLabel.text = text;
            _additionalTextLabel.text = additionalText;
        }

        // PORTED_RVA: 0x4c8d030
        private void SetColor(global::System.Nullable<global::UnityEngine.Color> captionColor)
        {
            _captionLabel.color = captionColor.HasValue ? captionColor.Value : global::UnityEngine.Color.white;
        }

        // PORTED_RVA: 0x4c8d0c0
        public override void Dispose()
        {
            base.Dispose();
            _captionLabel.Release();
            _textLabel.Release();
            _gearScoreLabel.Release();
            _additionalTextLabel.Release();
        }

        // PORTED_RVA: 0x4c8d14c
        public TooltipView()
        {
        }
    }
}
