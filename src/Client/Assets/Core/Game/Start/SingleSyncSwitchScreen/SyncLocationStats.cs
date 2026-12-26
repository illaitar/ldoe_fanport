// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SyncLocationStats
using Assets.Core.Manager;
using Assets.Core.Models.Sync;
using I2.Loc;
using LdoeClient.Models;
using Models.Model.BattleDescription;
using Models.Model.MapPoint;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public class SyncLocationStats : ILocationStats
    {
        // PORTED_RVA: 0x4822b70
        public string LocationName { get; }

        // PORTED_RVA: 0x4822b78
        public int Difficulty { get; }

        // PORTED_RVA: 0x4822b80
        public string Temp { get; }

        // PORTED_RVA: 0x4822b88
        public string Time { get; }

        // PORTED_RVA: 0x4822b90
        public Sprite Image { get; }

        // PORTED_RVA: 0x481bcac
        public SyncLocationStats(GameManager manager)
        {
            IMapPointDescription currentPoint = manager.SyncGameManager.Models.UserModel.GlobalMapUserModel.CurrentPoint;
            IBattleDescription battle = currentPoint.Battle;
            if (battle == null)
            {
                HomeState homeState = manager.SyncGameManager.Models.HomeModel.CurrentState;
                battle = homeState switch
                {
                    HomeState.Clan => currentPoint.ClanBattle,
                    HomeState.Slums => currentPoint.SlumBattle,
                    _ => currentPoint.DormitoryBattle,
                };
            }
            string locationId = battle.IsProceduralLocation
                ? battle.ProceduralLocationDescription.Id
                : battle.LocationDescription.Id;
            SyncLocationViewDescription viewDescription = manager.References.SyncLocationViewDescriptions[locationId];
            Difficulty = viewDescription.DifficultyRank;
            Image = manager.LoadManager.GetSprite(viewDescription.LargeIcon);
            LocationName = LocalizationManager.GetTranslation(viewDescription.Name);
            Temp = manager.DayNightTimeManager.GetTemperature(viewDescription.Temperature[0], viewDescription.Temperature[1]) + " °C";
            Time = TextHelper.ParsTimeDigits(manager.DayNightTimeManager.CurrentTimeSeconds);
        }
    }
}
