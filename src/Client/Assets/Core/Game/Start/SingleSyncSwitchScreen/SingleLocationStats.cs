// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SingleLocationStats
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.GlobalMapMovementModel;
using Client.Models.References;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public class SingleLocationStats : ILocationStats
    {
        // PORTED_RVA: 0x481a7ac
        public string LocationName { get; }

        // PORTED_RVA: 0x481a7b4
        public int Difficulty { get; }

        // PORTED_RVA: 0x481a7bc
        public string Temp { get; }

        // PORTED_RVA: 0x481a7c4
        public string Time { get; }

        // PORTED_RVA: 0x481a7cc
        public Sprite Image { get; }

        // PORTED_RVA: 0x481a7d4
        public SingleLocationStats(GameManager manager)
        {
            GlobalMapMovement movement = manager.Player.GlobalMapMovement;
            GlobalMapLocationDescription globalMapLocation = movement.GlobalMapLocationDescription;
            string locationId = globalMapLocation.Id;
            int currentLevel = movement.CurrentLevel;
            GlobalMapLocationViewDescription locationView = manager.References.GlobalMapsView["0"].Locations[locationId];
            string viewKey = currentLevel < globalMapLocation.LevelIds.Count ? globalMapLocation.LevelIds[currentLevel] : null;
            string encounterViewKey = manager.Player.RegionalEncountersModelProvider.GetEncounterViewKey(locationId);
            if (encounterViewKey != null)
            {
                viewKey = encounterViewKey;
            }
            GlobalMapLocationViewOverrideDescription viewOverride = locationView.TryGetViewOverride(viewKey);
            string spriteKey = viewOverride != null
                ? viewOverride.LargeIcon.GetLabel(manager.Player, manager.EntityContext.Arguments)
                : null;
            if (string.IsNullOrEmpty(spriteKey))
            {
                spriteKey = locationView.LargeIcon.GetLabel(manager.Player, manager.EntityContext.Arguments);
            }
            Image = manager.LoadManager.GetSprite(spriteKey);
            Difficulty = References.Instance.LocationsView[movement.GetLocation().Id].Difficulty;
            Time = TextHelper.ParsTimeDigits(manager.DayNightTimeManager.CurrentTimeSeconds);
            Temp = manager.DayNightTimeManager.GetTemperature(locationView.Temperature[0], locationView.Temperature[1]) + " °C";
            string term = (viewOverride?.Name ?? locationView.Name).GetLabel(manager.Player, manager.EntityContext.Arguments);
            LocationName = LocalizationManager.GetTranslation(term);
        }
    }
}
