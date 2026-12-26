// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.SpellItemTooltipView
using Extensions;

namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class SpellItemTooltipView : global::Assets.Core.Game.Battle.Gui.Tooltips.BaseTooltipView<global::Assets.Core.Game.Battle.Gui.Tooltips.SpellItemTooltipParams>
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
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _spellIcon;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _spellHeader;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _spellDescription;

        // PORTED_RVA: 0x4c8c0f0
        protected override void InnerShow(global::Assets.Core.Game.Battle.Gui.Tooltips.SpellItemTooltipParams tooltipParams)
        {
            string statsSuffix = string.IsNullOrEmpty(tooltipParams.Stats) ? string.Empty : "\n\n" + tooltipParams.Stats;
            SetText(tooltipParams.Caption, tooltipParams.Description + statsSuffix, tooltipParams.AdditionalText);
            _gearScoreLabel.SetText(tooltipParams.GearScore);
            _gearScoreLabel.gameObject.SetSafeActive(tooltipParams.ShowGearScore);
            _separator.enabled = tooltipParams.ShowSeparator;
            ShowSpellTooltip(tooltipParams.SpellIcon, tooltipParams.SpellHeader, tooltipParams.SpellDescription);
        }

        // PORTED_RVA: 0x4c8c244
        private void ShowSpellTooltip(global::UnityEngine.Sprite spellIcon, string spellHeader, string spellBody)
        {
            _spellIcon.sprite = spellIcon;
            _spellHeader.text = spellHeader;
            _spellDescription.text = spellBody;
        }

        // PORTED_RVA: 0x4c8c1ec
        private void SetText(string caption, string text, string additionalText)
        {
            _captionLabel.text = caption;
            _textLabel.text = text;
            _additionalTextLabel.text = additionalText;
        }

        // PORTED_RVA: 0x4c8c29c
        public override void Dispose()
        {
            base.Dispose();
            _captionLabel.Release();
            _textLabel.Release();
            _gearScoreLabel.Release();
            _additionalTextLabel.Release();
            _spellHeader.Release();
            _spellDescription.Release();
        }

        // PORTED_RVA: 0x4c8c348
        public SpellItemTooltipView()
        {
        }
    }
}
