// PORTED_CLASS: Assets.Core.Game.Start.SyncLocationScreenController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Sync;
using Extensions;
using I2.Loc;
using LdoeClient.Models;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Start
{
    public class SyncLocationScreenController : LoadingScreenController
    {
        [Space]
        [SerializeField]
        private LocationScreenContainer _container;
        private SyncPlayerScreenValue _playerScreenValue;
        private string _locationId;

        // PORTED_RVA: 0x4818448
        public void Init(SyncPlayerScreenValue playerScreenValue, string locationId)
        {
            _playerScreenValue = playerScreenValue;
            _locationId = locationId;
        }

        // PORTED_RVA: 0x4818464
        protected override void OnShow()
        {
            base.OnShow();
            DrawPlayerHealth();
            DrawLocationInfo();
        }

        // PORTED_RVA: 0x48184d0
        private void DrawLocationInfo()
        {
            bool emptyLoc = string.IsNullOrEmpty(_locationId);
            _container.LocationParametersGo.SetSafeActive(!emptyLoc);
            string tipsCategory;
            if (!emptyLoc)
            {
                SyncLocationViewDescription syncLocation = Manager.References.SyncLocationViewDescriptions[_locationId];
                _container.LocationNameLabel.text = !string.IsNullOrEmpty(syncLocation.Name)
                    ? LocalizationManager.GetTermTranslation(syncLocation.Name)
                    : string.Format(LocalizationManager.GetTermTranslation("sync_map_ui_location_sector_title"), syncLocation.SectorName);
                _container.LocationImage.sprite = Manager.LoadManager.GetSprite(syncLocation.LargeIcon);
                SetDifficulty(syncLocation.DifficultyRank);
                float time = Manager.DayNightTimeManager.ApplyTimeCurve((float)(Manager.TsNow.Now % 3600.0 / 3600.0 * 24.0));
                _container.TimeLabel.text = TextHelper.ParsTimeDigits(time * 3600f, true);
                int temp = Manager.DayNightTimeManager.GetTemperature(syncLocation.Temperature[0], syncLocation.Temperature[1]);
                _container.TemperatureLabel.text = string.Format("{0} °C", temp);
                DrawDayTime();
                tipsCategory = syncLocation.TipsCategory;
            }
            else
            {
                _container.LocationNameLabel.text = LocalizationManager.GetTermTranslation("tips_globalmap_caption");
                _container.LocationImage.sprite = _container.MapSprite;
                _container.ThreatLevelPanelGo.SetSafeActive(false);
                tipsCategory = "sync_global_map";
            }

            DrawDayTime();
            DrawTips(tipsCategory);
        }

        // PORTED_RVA: 0x4818488
        private void DrawPlayerHealth()
        {
            _container.PlayerParamsController.Init(_playerScreenValue);
        }

        // PORTED_RVA: 0x4818a54
        private void DrawDayTime()
        {
            _container.DayNightIcon.sprite = Manager.DayNightTimeManager.CurrentState switch
            {
                DayNightState.Night => _container.Night,
                DayNightState.Day => _container.Day,
                _ => _container.Twilight,
            };
            _container.DayNightIcon.SetNativeSize();
        }

        // PORTED_RVA: 0x4818adc
        private void DrawTips(string category)
        {
            Tip tip = Manager.References.Tips.GetRandomTip(category, Manager.Player, null);
            _container.TipCaptionLocalize.Term = tip.Caption;
            _container.TipTextLocalize.Term = tip.Text;
            if (!string.IsNullOrEmpty(tip.Image))
            {
                _container.TipImageGo.SetSafeActive(true);
                _container.TipImage.sprite = Manager.LoadManager.GetSprite(tip.Image);
                _container.TipImage.SetNativeSize();
            }
            else
            {
                _container.TipImageGo.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4818980
        public void SetDifficulty(int difficulty)
        {
            _container.ThreatLevelPanelGo.SetSafeActive(difficulty != 0);
            if (difficulty == 0)
            {
                return;
            }

            for (int i = 0; i < _container.ThreatLevelList.Count; i++)
            {
                _container.ThreatLevelList[i].SetAlpha(i < difficulty ? 1f : 0.5f);
            }
        }

        // PORTED_RVA: 0x4818fd8
        public SyncLocationScreenController()
        {
        }
    }
}
