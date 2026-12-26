using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Any;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Helpers;
using Assets.Core.Models.Users.Migrations;
using Client.Auth.Session;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Manager
{
    public class PlayerLoader
    {
        private const int ReportedSaveValueMaxLength = 32;
        private readonly GameManager _manager;
        private IDictionary<string, object> _localSaveData;
        private IDictionary<string, object> _serverBlob;
        private bool _tsNowUpdated;
        private bool _isUnloading;
        private string _restoreCandidateUid;
        private string _restoreStoreLabel;

        public PlayerLoader(GameManager manager)
        {
            _manager = manager;
        }

        public async IAwaiter<PlayerLoadResult> Load()
        {
            SubscribeToBtl();
            _localSaveData = _manager.CryptoManager.GetData(_manager.References);
            IDictionary<string, object> playerNode = _localSaveData.TryGetNode("player");
            string saveFileUid = playerNode.GetString("socket_uid", "");
            IValue saveFileAuth = SocketAuthCodec.Decode(playerNode.GetString("socket_auth", ""));
            IValue storageAuth = await _manager.CryptoManager.GetSocketAuth();
            (string uid, IValue auth) = ResolveStartupAuth(saveFileUid, saveFileAuth, storageAuth, _manager.CryptoManager.LastSocketAuthStoreLabel());
            SessionIntent intent = ResolveStartupIntent(uid, auth);
            CrashlyticsManager.LogCustom("[loader] Startup intent=" + intent.GetType().Name + " source=" + StartupIntentSource(intent));
            _manager.GameSessionManager.Start(new SessionIntent.Launch(intent));
            _serverBlob = await ServerBlobDownloader.Download(_manager);
            if (await PlaytestOldProgressReset.Offer(_manager, _serverBlob))
            {
                _localSaveData = _manager.CryptoManager.GetData(_manager.References);
                _serverBlob = await ServerBlobDownloader.Download(_manager);
            }

            TrySendProgressRestoreAnalytics();
            await AsyncExtensions.WaitForConditionAsync(() => _tsNowUpdated);
            return LoadPlayer();
        }

        private static SessionIntent ResolveStartupIntent(string uid, IValue auth)
        {
            if (!string.IsNullOrEmpty(uid) && !auth.IsNull)
            {
                return new SessionIntent.LegacyPair(uid, auth);
            }

            return new SessionIntent.Auto();
        }

        private string StartupIntentSource(SessionIntent intent)
        {
            if (intent is SessionIntent.KefirId)
            {
                return "browser_recovery";
            }

            if (intent is SessionIntent.LegacyPair)
            {
                if (!string.IsNullOrEmpty(_restoreCandidateUid))
                {
                    return "uid_auth_store:" + _restoreStoreLabel;
                }

                return "save_file";
            }

            return "none";
        }

        private ValueTuple<string, IValue> ResolveStartupAuth(string saveFileUid, IValue saveFileAuth, IValue storageAuth, string storageLabel)
        {
            if (!string.IsNullOrEmpty(saveFileUid) && !saveFileAuth.IsNull)
            {
                return new ValueTuple<string, IValue>(saveFileUid, saveFileAuth);
            }

            if (storageAuth != null && !storageAuth.IsNull)
            {
                _restoreCandidateUid = storageAuth[0].AsString();
                _restoreStoreLabel = storageLabel;
                return new ValueTuple<string, IValue>(_restoreCandidateUid, storageAuth[1]);
            }

            return new ValueTuple<string, IValue>(string.Empty, new NullValue());
        }

        private void SubscribeToBtl()
        {
            _manager.RequestManager.BtlConnection.UdpHost.LogUdpConnected += BtlConnectManagerOnLogUdpConnected;
        }

        private void TrySendProgressRestoreAnalytics()
        {
            if (string.IsNullOrEmpty(_restoreCandidateUid))
            {
                return;
            }

            if (_manager.GameSessionManager.UidSocket != _restoreCandidateUid)
            {
                return;
            }

            _manager.Context.UidAuthAnalytics.TrackAutoRestore(_restoreStoreLabel);
        }

        private void BtlConnectManagerOnLogUdpConnected(int obj)
        {
        }

        public void TsNowUpdated()
        {
            _tsNowUpdated = true;
        }

        public async IAwaiter<PlayerLoadResult> ReloadProgress(IDictionary<string, object> node)
        {
            if (_isUnloading)
            {
                return null;
            }

            _serverBlob = node;
            _isUnloading = true;
            await _manager.GameSceneManager.UnloadScene();
            _isUnloading = false;
            DisposeManagers();
            _manager.CryptoManager.Init(_manager);
            if (_serverBlob == null)
            {
                _serverBlob = await ServerBlobDownloader.Download(_manager);
            }

            string rawData = _serverBlob.GetString("data", "");
            IDictionary<string, object> parsedData = _manager.CryptoManager.GetData(rawData, 0x600000);
            if (parsedData == null)
            {
                if (!string.IsNullOrEmpty(rawData))
                {
                    CrashlyticsManager.LogException(new FirstCustomException("Progress load error: corrupted save", new StackTrace().ToString()));
                    return null;
                }

                parsedData = CryptoManager.GetEmptySave(_manager.References);
            }

            PlayerLoadResult result = ReloadPlayer(parsedData);
            _serverBlob = null;
            return result;
        }

        private PlayerLoadResult LoadPlayer()
        {
            _manager.DayNightTimeManager.Init(_manager);
            if (_localSaveData == null)
            {
                AnalyticsManager.TrackClientError("save data = null", "GameManager.LoadPlayer");
                return null;
            }

            IDictionary<string, object> serverSave = ReadServerSave();
            IDictionary<string, object> resolvedSave = ResolveSave(_localSaveData, serverSave);
            _localSaveData = null;

            IDictionary<string, object> patchNode = _manager.CryptoManager.LoadPatch();
            if (patchNode != null)
            {
                string patchUid = patchNode.GetString("uid", "");
                if (patchUid == _manager.GameSessionManager.UidSocket)
                {
                    IDictionary<string, object> actionNode = patchNode.GetNode("action");
                    long patchVersion = actionNode.GetLong("version", 0L);
                    IDictionary<string, object> playerNode = resolvedSave.TryGetNode("player");
                    IDictionary<string, object> serverCommandNode = playerNode.TryGetNode("server_command");
                    long saveVersion = serverCommandNode.GetLong("version", 0L);
                    if (saveVersion < patchVersion)
                    {
                        playerNode["server_command"] = actionNode;
                        CrashlyticsManager.LogCustom(string.Format("[loader] Version patch applied version={0} save_version={1}", patchVersion, saveVersion));
                    }
                }
            }

            return Create(resolvedSave);
        }

        private IDictionary<string, object> ReadServerSave()
        {
            string rawData = _serverBlob.GetString("data", "");
            IDictionary<string, object> parsedData = _manager.CryptoManager.GetData(rawData);
            if (parsedData == null)
            {
                if (string.IsNullOrEmpty(rawData))
                {
                    CrashlyticsManager.LogCustom("[loader] Server save is empty, starting from an empty save");
                }
                else
                {
                    if (rawData.Length <= ReportedSaveValueMaxLength)
                    {
                        CrashlyticsManager.LogCustom("[loader] Server save is corrupted, value=" + rawData);
                    }
                    else
                    {
                        CrashlyticsManager.LogCustom(string.Format("[loader] Server save is corrupted, length={0}", rawData.Length));
                    }

                    CrashlyticsManager.LogException(new FirstCustomException("[PlayerLoader] Server save is corrupted", new StackTrace().ToString()));
                }

                return CryptoManager.GetEmptySave(_manager.References);
            }

            CrashlyticsManager.LogCustom("[loader] Server save is valid");
            return parsedData;
        }

        private IDictionary<string, object> ResolveSave(IDictionary<string, object> localSave, IDictionary<string, object> serverSave)
        {
            string localUid = localSave.TryGetNode("player").GetString("socket_uid", "");
            string currentUid = _manager.GameSessionManager.UidSocket;
            bool isOwnerless = string.IsNullOrEmpty(localUid);
            bool isMismatch = localUid != currentUid;

            if ((Platform.CurrentEnvironment == Platform.Environment.Editor || Platform.CurrentLdoePlatform == LdoePlatform.UITest) && UiTestSettingsContainer.UseScriptedSave)
            {
                return SelectNewestSave(UiTestSettingsContainer.GetPlayerSave(), serverSave, "scripted");
            }

            if (!isOwnerless && isMismatch)
            {
                CrashlyticsManager.LogCustom("[loader] Save resolved mode=owner_mismatch picked=server owner=" + localUid + " uid=" + currentUid);
                return serverSave;
            }

            return SelectNewestSave(localSave, serverSave, isOwnerless ? "ownerless" : "own");
        }

        private static IDictionary<string, object> SelectNewestSave(IDictionary<string, object> localSave, IDictionary<string, object> serverSave, string mode)
        {
            double localTs = localSave.TryGetNode("player").GetDouble("last_save_ts", 0.0);
            double serverTs = serverSave.TryGetNode("player").GetDouble("last_save_ts", 0.0);
            bool pickLocal = serverTs < localTs;
            CrashlyticsManager.LogCustom(string.Format(
                "[loader] Save resolved mode={0} picked={1} local_ts={2} server_ts={3}",
                mode,
                pickLocal ? "local" : "server",
                localTs,
                serverTs));
            return pickLocal ? localSave : serverSave;
        }

        private void ClaimIdentity(IDictionary<string, object> data)
        {
            IDictionary<string, object> playerNode = data.TryGetNode("player");
            playerNode["socket_uid"] = _manager.GameSessionManager.UidSocket;
            SessionIntent.LegacyPair pendingLegacyPair = _manager.GameSessionManager.PendingLegacyPair;
            if (pendingLegacyPair != null)
            {
                CrashlyticsManager.LogCustom("[loader] Live legacy pair written to the save: it has not been exchanged for a stored token");
            }

            EtfEncoder encoder = new EtfEncoder();
            IValue authValue = pendingLegacyPair != null ? pendingLegacyPair.Auth : new NullValue();
            playerNode["socket_auth"] = Convert.ToBase64String(encoder.Encode(authValue));
        }

        private PlayerLoadResult Create(IDictionary<string, object> saveData)
        {
            if (MigrateRawData(saveData, out IDictionary<string, object> migratedData))
            {
                ClaimIdentity(migratedData);
                return new PlayerLoadResult(migratedData, _serverBlob);
            }

            CrashlyticsManager.LogException(new FirstCustomException("Save migration has failed", new StackTrace().ToString()));
            _manager.ModalDialogsManager.UpdateGameDialogController.Show();
            return null;
        }

        private bool MigrateRawData(IDictionary<string, object> data, out IDictionary<string, object> migratedData)
        {
            migratedData = data;
            return new PlayerMigrationManager(
                FactoryManager.Factory,
                _manager.References,
                _manager.TsNow,
                _manager.SyncGameManager.Models.UserEntities.UserEntity).Migrate(migratedData);
        }

        private PlayerLoadResult ReloadPlayer(IDictionary<string, object> nodePlayer)
        {
            if (!MigrateRawData(nodePlayer, out IDictionary<string, object> migratedData))
            {
                _manager.ModalDialogsManager.UpdateGameDialogController.Show();
                return null;
            }

            ClaimIdentity(migratedData);
            return new PlayerLoadResult(migratedData, _serverBlob);
        }

        private void DisposeManagers()
        {
            _manager.StopAllCoroutines();
            _manager.AnalyticsManager.Dispose();
            _manager.CacheManager.Dispose();
            _manager.CryptoManager.Dispose();
            _manager.GpgsAchievementsManager?.Dispose();
            _manager.PlayersManager.Dispose();
            _manager.ServerCommandModelController?.Dispose();
            _manager.LocalCommandModelController?.Deactivate();
            _manager.TransactionManager.Dispose();
            _manager.LocationsManager.Dispose();
        }
    }
}
