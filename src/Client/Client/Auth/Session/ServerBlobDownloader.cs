// PORTED_CLASS: Client.Auth.Session.ServerBlobDownloader
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Manager.BtlConnectManager;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Unit;

namespace Client.Auth.Session
{
    public static class ServerBlobDownloader
    {
        // PORTED_RVA: 0x53756cc
        // PORTED_RVA: 0x5376bc0
        public static async IAwaiter<IDictionary<string, object>> Download(GameManager manager)
        {
            PlayerBlobLoader loader = new PlayerBlobLoader(manager.RequestManager);
            string previouslyDeletedUid = null;
            while (true)
            {
                await WaitForAuthentication(manager);
                IEither<string, IDictionary<string, object>> result = await loader.Load();
                if (result.IsRight)
                {
                    return result.AsRight;
                }

                if (result.AsLeft == "account_deleted")
                {
                    string uid = manager.GameSessionManager.UidSocket;
                    TrackAccountDeleted(uid, previouslyDeletedUid);
                    previouslyDeletedUid = uid;
                }

                await Recover(manager, result.AsLeft);
            }
        }

        // PORTED_RVA: 0x5375798
        private static string TrackAccountDeleted(string uid, string previouslyDeletedUid)
        {
            if (!string.IsNullOrEmpty(uid) && uid == previouslyDeletedUid)
            {
                CrashlyticsManager.LogCustom("[blob] Account deleted again for " + uid + " after identity wipe");
                CrashlyticsManager.LogException(new FirstCustomException(
                    "[BlobDownloader] Deleted account signed in again after identity wipe",
                    new StackTrace().ToString()));
            }

            return uid;
        }

        // PORTED_RVA: 0x53758fc
        // PORTED_RVA: 0x5379130
        private static async IAwaiter<Unit> WaitForAuthentication(GameManager manager)
        {
            IBtlConnection btlConnection = manager.RequestManager.BtlConnection;
            if (!btlConnection.IsOpened)
            {
                await WaitCompleted(btlConnection);
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x53759c4
        // PORTED_RVA: 0x53776f4
        private static async IAwaiter<Unit> Recover(GameManager manager, string reason)
        {
            IBtlConnection btlConnection = manager.RequestManager.BtlConnection;
            if (reason == PlayerBlobLoader.Cancelled)
            {
                return Unit.unit;
            }

            if (reason == "account_deleted")
            {
                CrashlyticsManager.LogCustom("[blob] Account deleted on server, wiping identity");
                return await ResetAfterBan(manager);
            }

            if (!btlConnection.IsOpened)
            {
                CrashlyticsManager.LogCustom("[blob] Session is closed, waiting for reconnect after " + reason);
                return Unit.unit;
            }

            CrashlyticsManager.LogCustom("[blob] Connection lost dialog shown after " + reason);
            manager.ModalDialogsManager.ShowConnectionLostDialog("");
            return await WaitCompleted(btlConnection);
        }

        // PORTED_RVA: 0x5375aac
        // PORTED_RVA: 0x5375e3c
        // PORTED_RVA: 0x5375ee8
        private static IAwaiter<Unit> WaitCompleted(IBtlConnection btlConnection)
        {
            return new EventWaiter(
                handler => btlConnection.Opened += handler,
                handler => btlConnection.Opened -= handler).GetResult();
        }

        // PORTED_RVA: 0x5375be0
        // PORTED_RVA: 0x5377f10
        private static async IAwaiter<Unit> ResetAfterBan(GameManager manager)
        {
            await manager.GameSessionManager.InvalidateToken();
            await DeleteAllInfiniteRetry(manager);

            var restartResult = await manager.GameSessionManager.Restart(new SessionIntent.SignIn("sign_in_required_banned"));
            string log = restartResult.IsRight
                ? string.Format("[blob] Session reopened after account deletion, source={0}", restartResult.AsRight.Source)
                : "[blob] Session closed after account deletion, reason=" + restartResult.AsLeft.Reason;
            CrashlyticsManager.LogCustom(log);

            manager.SyncGameManager.Models.UserEntities.UserEntity.Bans.ClearBans();
            return Unit.unit;
        }

        // PORTED_RVA: 0x5375ca8
        // PORTED_RVA: 0x5375f94
        private static async IAwaiter<Unit> DeleteAllInfiniteRetry(GameManager manager)
        {
            IEither<IValue, IValue> result = await TryDeleteAll(manager);
            if (result.IsRight)
            {
                CrashlyticsManager.LogCustom("[blob] KeyStore wiped on first attempt");
                return Unit.unit;
            }

            int[] delays = new[] { 100, 300, 900, 2700, 8100 };
            int attempt = 0;
            while (result.IsLeft)
            {
                string.Format("KeyStore wipe failed: {0}, attempt={1}", result.AsLeft.AsString(string.Empty), attempt);
                int delayMs = delays[Math.Min(attempt, delays.Length - 1)];
                attempt++;
                await Task.Delay(delayMs).ContinueInMainThread();
                result = await TryDeleteAll(manager);
            }

            CrashlyticsManager.LogCustom(string.Format("[blob] KeyStore wiped after {0} attempts", attempt));
            return Unit.unit;
        }

        // PORTED_RVA: 0x5375d74
        // PORTED_RVA: 0x5378c5c
        private static async IAwaiter<IEither<IValue, IValue>> TryDeleteAll(GameManager manager)
        {
            try
            {
                return await manager.CryptoManager.DeleteAll();
            }
            catch (Exception ex)
            {
                return new Left<IValue, IValue>(new StringValue(ex.Message));
            }
        }
    }
}
