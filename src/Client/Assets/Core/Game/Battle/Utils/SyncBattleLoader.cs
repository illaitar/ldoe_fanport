// PORTED_CLASS: Assets.Core.Game.Battle.Utils.SyncBattleLoader
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.Sync;

namespace Assets.Core.Game.Battle.Utils
{
    public static class SyncBattleLoader
    {
        // PORTED_RVA: 0x4a4e75c
        public static void Load(GameManager gameManager)
        {
            var locationView = PrepareLoad(gameManager);
            gameManager.GameSceneManager.SwitchLevel(locationView.Scene);
        }

        // PORTED_RVA: 0x4a4e794
        private static SyncLocationViewDescription PrepareLoad(GameManager gameManager)
        {
            gameManager.RequestManager.BtlConnection.UdpHost.FreezeAllNetworkHandlers();
            string battleId = gameManager.SyncGameManager.Models.BattleModel.FieldCurrentBattle.Id;
            var battleView = gameManager.References.SyncBattleViewDescriptions[battleId];
            gameManager.LoadingScreensManager.SetSyncLocationScreen(gameManager.SyncGameManager.Models.PlayerScreenValue, battleView.Location);
            return gameManager.References.SyncLocationViewDescriptions[battleView.Location];
        }
    }
}
