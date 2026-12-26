// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EmergenceSeasonDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class EmergenceSeasonDialog : global::Assets.Core.Game.Dialogs.OverlayDialogs.EmergenceDialogBase
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image SeasonIcon;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText Header;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText TimerLabel;
        [global::UnityEngine.SpaceAttribute]
        public global::I2.Loc.Localize HeaderLabel;
        private double _time;
        private double _endSeasonTs;

        // PORTED_RVA: 0x4f0fdec
        protected override void InitContent(global::Assets.Core.Models.Content.ContentView contentView)
        {
            base.InitContent(contentView);
            Description.text = global::I2.Loc.LocalizationManager.GetTermTranslation(_view.Description, true, 0, true, false, null, null, true);
            Image.sprite = _manager.LoadManager.GetSprite(_view.Sprite);
            string endSeasonTsId = global::Extensions.RawNodeExtension.GetString(contentView.ParamsNode, "end_season_ts_id", string.Empty);
            _endSeasonTs = _manager.References.Amounts[endSeasonTsId].Amount.Generate(_manager.Player);
            _time = _endSeasonTs - _manager.TsNow.Now;
            SetTime(_time);
            string captionTerm = global::Extensions.RawNodeExtension.GetString(contentView.ParamsNode, "caption", string.Empty);
            string iconId = global::Extensions.RawNodeExtension.GetString(contentView.ParamsNode, "icon", string.Empty);
            Header.text = global::I2.Loc.LocalizationManager.GetTermTranslation(captionTerm, true, 0, true, false, null, null, true);
            HeaderLabel.Term = global::Extensions.RawNodeExtension.GetString(contentView.ParamsNode, "header_label_term", "global_maps_view_seasonal_event_name");
            SeasonIcon.sprite = _manager.LoadManager.GetSprite(iconId);
        }

        // PORTED_RVA: 0x4f10240
        private void SetTime(double time)
        {
            TimerLabel.text = global::Utils.TextHelper.ParsTime(global::System.Math.Max(0.0, time), false);
        }

        // PORTED_RVA: 0x4f102fc
        private void Update()
        {
            if (!IsShow)
            {
                return;
            }
            double remaining = _endSeasonTs - _manager.TsNow.Now;
            if (global::System.Math.Abs(_time - remaining) > 0.0010000000474974513)
            {
                _time = remaining;
                SetTime(remaining);
            }
            if (remaining < 0.0)
            {
                CallBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x4f1043c
        public EmergenceSeasonDialog()
        {
        }
    }
}
