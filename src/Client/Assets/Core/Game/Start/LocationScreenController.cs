// PORTED_CLASS: Assets.Core.Game.Start.LocationScreenController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Globalization;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using Assets.Core.Models.Sync;
using Assets.Core.Models.Users;
using I2.Loc;
using LdoeClient.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;

namespace Assets.Core.Game.Start
{
    public class LocationScreenController : LoadingScreenController
    {
        private const string InsetClassName = "location-screen--inset";
        private const string GlobalMapCategory = "global_map";
        private const string SyncGlobalMapCategory = "sync_global_map";

        [SerializeField]
        private Sprite Day;
        [SerializeField]
        private Sprite Night;
        [SerializeField]
        private Sprite Twilight;
        [SerializeField]
        private Sprite MapSprite;
        [SerializeField]
        private TMP_FontAsset _locationNameFont;
        private bool _isSync;
        private bool _isLocation;
        private SyncPlayerScreenValue _syncPlayerScreenValue;
        private string _syncLocationId;

        // PORTED_RVA: 0x4811994
        private LocationScreenView Container => (LocationScreenView)View;

        // PORTED_RVA: 0x48119f0
        public void SetLoadType(bool isLocation)
        {
            _isSync = false;
            _isLocation = isLocation;
        }

        // PORTED_RVA: 0x48119fc
        public void SetSyncLoadType(SyncPlayerScreenValue playerScreenValue, string locationId)
        {
            _isSync = true;
            _isLocation = !string.IsNullOrEmpty(locationId);
            _syncPlayerScreenValue = playerScreenValue;
            _syncLocationId = locationId;
        }

        // PORTED_RVA: 0x4811a5c
        protected override void OnShow()
        {
            base.OnShow();
            Container.EnableInClassList(InsetClassName, Platform.CurrentLdoePlatform == LdoePlatform.Pc || SystemRequirementHelper.IsLongScreen());
            LoadingScreenRoot.SetActive(Container.LocationParameters, _isLocation);
            string category;
            if (!_isSync)
            {
                var energyResource = Manager.SyncGameManager.UserModels.UserModel.Resources["energy"];
                Container.PlayerParams.Init(Manager.Player, energyResource);
                category = _isLocation ? DrawSingleLocation() : DrawGlobalMap(GlobalMapCategory);
            }
            else
            {
                Container.PlayerParams.Init(_syncPlayerScreenValue);
                category = _isLocation ? DrawSyncLocation() : DrawGlobalMap(SyncGlobalMapCategory);
            }

            DrawTip(category);
        }

        // PORTED_RVA: 0x4812a4c
        private string DrawSingleLocation()
        {
            var movement = Manager.Player.GlobalMapMovement;
            GlobalMapLocationDescription mapLocation = movement.GlobalMapLocationDescription;
            bool isDead = Manager.Player.Character.IsDead;
            string locationId = isDead ? "home" : mapLocation.Id;
            int level = isDead ? 0 : movement.CurrentLevel;
            GlobalMapLocationViewDescription locationView = Manager.References.GlobalMapsView["0"].Locations[locationId];
            string baseLocationId = mapLocation.Id;
            var levelIds = Manager.References.GlobalMaps["0"].Locations[locationId].LevelIds;
            string viewKey = level < levelIds.Count ? levelIds[level] : null;
            string encounterViewKey = Manager.Player.RegionalEncountersModelProvider.GetEncounterViewKey(locationId);
            if (encounterViewKey != null)
            {
                viewKey = encounterViewKey;
            }

            Container.LocationInfo.NameLabel.text = Manager.Player.OpponentNames.ContainsKey(baseLocationId)
                ? string.Format(LocalizationManager.GetTermTranslation("ui_destination_players_base"), TextHelper.CorrectName(_locationNameFont, Manager.Player.OpponentNames[baseLocationId]))
                : GetLocationName(locationView, viewKey);
            Container.LocationInfo.SetImage(GetLocationSprite(locationView, viewKey));
            string targetLocViewId = isDead ? "home" : movement.GetLocation().Id;
            LocationViewDescription locView = Manager.References.LocationsView[targetLocViewId];
            SetDifficulty(locView.Difficulty);
            LocationModel locationModel = Manager.LocationsManager.GetLocation(locationId, level);
            double timeSeconds = locView.HasCustomTime
                ? locView.CustomTime.Generate(locationModel, Manager.EntityContext.Arguments) * 3600.0
                : Manager.DayNightTimeManager.CurrentTimeSeconds;
            Container.LocationInfo.TimeLabel.text = TextHelper.ParsTimeDigits(timeSeconds, true);
            int temp = Manager.DayNightTimeManager.GetTemperature(locationView.Temperature[0], locationView.Temperature[1]);
            Container.LocationInfo.TemperatureLabel.text = string.Format("{0} °C", temp);
            DrawLocationEffects(locationView);
            DrawDayTime();
            return locationView.TipsCategory;
        }

        // PORTED_RVA: 0x48121c0
        private string DrawSyncLocation()
        {
            SyncLocationViewDescription syncLocation = Manager.References.SyncLocationViewDescriptions[_syncLocationId];
            string locationName = !string.IsNullOrEmpty(syncLocation.Name)
                ? LocalizationManager.GetTermTranslation(syncLocation.Name)
                : string.Format(LocalizationManager.GetTermTranslation("sync_map_ui_location_sector_title"), syncLocation.SectorName);
            Container.LocationInfo.NameLabel.text = locationName;
            Container.LocationInfo.SetImage(Manager.LoadManager.GetSprite(syncLocation.LargeIcon));
            SetDifficulty(syncLocation.DifficultyRank);
            float time = Manager.DayNightTimeManager.ApplyTimeCurve((float)(Manager.TsNow.Now % 3600.0 / 3600.0 * 24.0));
            Container.LocationInfo.TimeLabel.text = TextHelper.ParsTimeDigits(time * 3600f, true);
            int temp = Manager.DayNightTimeManager.GetTemperature(syncLocation.Temperature[0], syncLocation.Temperature[1]);
            Container.LocationInfo.TemperatureLabel.text = string.Format("{0} °C", temp);
            DrawLocationEffects(null);
            DrawDayTime();
            return syncLocation.TipsCategory;
        }

        // PORTED_RVA: 0x48120a0
        private string DrawGlobalMap(string category)
        {
            Container.LocationInfo.NameLabel.text = LocalizationManager.GetTermTranslation("tips_globalmap_caption");
            Container.LocationInfo.SetImage(MapSprite);
            LoadingScreenRoot.SetActive(Container.LocationInfo.ThreatLevel, false);
            return category;
        }

        // PORTED_RVA: 0x48133c0
        private string GetLocationName(GlobalMapLocationViewDescription locationView, string viewKey)
        {
            GlobalMapLocationViewOverrideDescription viewOverride = locationView.TryGetViewOverride(viewKey);
            var label = viewOverride?.Name ?? locationView.Name;
            return LocalizationManager.GetTermTranslation(label.GetLabel(Manager.Player, Manager.EntityContext.Arguments));
        }

        // PORTED_RVA: 0x4813530
        private Sprite GetLocationSprite(GlobalMapLocationViewDescription locationView, string viewKey)
        {
            GlobalMapLocationViewOverrideDescription viewOverride = locationView.TryGetViewOverride(viewKey);
            string spriteId = viewOverride != null
                ? viewOverride.LargeIcon.GetLabel(Manager.Player, Manager.EntityContext.Arguments)
                : null;
            if (string.IsNullOrEmpty(spriteId))
            {
                spriteId = locationView.LargeIcon.GetLabel(Manager.Player, Manager.EntityContext.Arguments);
            }

            return Manager.LoadManager.GetSprite(spriteId);
        }

        // PORTED_RVA: 0x4813720
        private void SetDifficulty(int difficulty)
        {
            LoadingScreenRoot.SetActive(Container.LocationInfo.ThreatLevel, difficulty != 0);
            Container.LocationInfo.SetDifficulty(difficulty);
        }

        // PORTED_RVA: 0x4813778
        private void DrawLocationEffects(GlobalMapLocationViewDescription locationView)
        {
            VisualElement container = Container.LocationEffects;
            for (int i = 0; i < container.childCount; i++)
            {
                VisualElement item = container[i];
                if (locationView == null || i >= locationView.LocationEffects.Count || locationView.LocationEffects[i] == null)
                {
                    LoadingScreenRoot.SetActive(item, false);
                }
                else
                {
                    GlobalMapLocationEffectDescription effect = locationView.LocationEffects[i];
                    bool check = effect.Requirement.Check(Manager.Player, Manager.EntityContext.Arguments);
                    LoadingScreenRoot.SetActive(item, check);
                    if (check)
                    {
                        item.Q("effect-icon").style.backgroundImage = new StyleBackground(Manager.LoadManager.GetSprite(effect.EffectIcon));
                        item.Q<Label>("effect-label").text = effect.EffectProtectionValue.Generate(Manager.Player, Manager.EntityContext.Arguments).ToString(CultureInfo.InvariantCulture);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4813c94
        private void DrawDayTime()
        {
            Sprite icon = Manager.DayNightTimeManager.CurrentState switch
            {
                DayNightState.Night => Night,
                DayNightState.Day => Day,
                _ => Twilight,
            };
            SetNativeSizeImage(Container.DayNightIcon, icon);
        }

        // PORTED_RVA: 0x48131f0
        private void DrawTip(string category)
        {
            Tip tip = Manager.References.Tips.GetRandomTip(category, Manager.Player, null);
            Container.TipTitle.Term = tip.Caption;
            Container.TipText.Term = tip.Text;
            bool emptyImage = string.IsNullOrEmpty(tip.Image);
            LoadingScreenRoot.SetActive(Container.TipImagePanel, !emptyImage);
            if (!emptyImage)
            {
                SetNativeSizeImage(Container.TipImage, Manager.LoadManager.GetSprite(tip.Image));
            }
        }

        // PORTED_RVA: 0x4813e44
        private static void SetNativeSizeImage(VisualElement element, Sprite sprite)
        {
            element.style.backgroundImage = new StyleBackground(sprite);
            element.style.width = sprite.rect.width;
            element.style.height = sprite.rect.height;
        }

        // PORTED_RVA: 0x4814370
        public LocationScreenController()
        {
        }
    }
}
