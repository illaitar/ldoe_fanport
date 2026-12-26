using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Client.Auth.Session;
using Client.Auth.Storage;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Manager
{
    public static class PlaytestOldProgressReset
    {
        private const string PromptKey = "playtest_old_progress_prompt_build";
        private const string ServerSaveKey = "data";
        private static readonly TimeSpan KeyStoreTimeout = TimeSpan.FromSeconds(10.0);

        private static bool IsPlaytestBuild => false;

        public static async IAwaiter<bool> Offer(GameManager manager, IDictionary<string, object> serverBlob)
        {
            if (!IsPlaytestBuild)
            {
                return false;
            }

            manager.ModalDialogsManager.PlaytestProgressResetDialog.Show();
            bool confirmed = await manager.ModalDialogsManager.PlaytestProgressResetDialog.WaitAnswer();
            if (!confirmed)
            {
                return false;
            }

            await ReenterAsNewGuest(manager);
            return true;
        }

        private static async IAwaiter<Unit> ReenterAsNewGuest(GameManager manager)
        {
            CrashlyticsManager.LogCustom("[playtest] Erasing progress of " + manager.GameSessionManager.UidSocket + ", reentering as a new guest");
            await AssignNewDeviceId(manager);
            await manager.GameSessionManager.InvalidateToken();
            var deleteResult = await manager.CryptoManager.DeleteAll();
            _ = deleteResult.IsLeft;
            await manager.GameSessionManager.Restart(new SessionIntent.Auto());
            return Unit.unit;
        }

        private static async IAwaiter<Unit> AssignNewDeviceId(GameManager manager)
        {
            string deviceId = DeviceIdFactory.CreateNew();
            manager.Context.AppClientInfo.DeviceId = deviceId;
            var result = await manager.Context.KeyStore.Put("device_id", deviceId).WithTimeout(KeyStoreTimeout);
            if (!result.IsLeft)
            {
                _ = result.AsRight.IsLeft;
            }

            return Unit.unit;
        }
    }
}
