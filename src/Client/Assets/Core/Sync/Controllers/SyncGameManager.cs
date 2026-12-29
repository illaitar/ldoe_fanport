// DISABLED_SCOPE: Offline-capable SyncGameManager constructing real local SyncModels + UserModel (energy/resources) without Crater network sockets, ABI preserved
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Factories;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.References;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Engine;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Resource.Renewable;
using Framework.Legacy.Utility.Logger;
using Framework.Legacy.Utility.LoggerLevel;
using Framework.Legacy.Utility.Loggers;
using Framework.Legacy.Utility.Profilers;
using Framework.Metrics.Metrics;
using LdoeClient.Controllers;
using LdoeClient.Controllers.Time;
using LdoeClient.Models.Tournaments;
using LdoeClient.Network;
using LdoeClient.Utils;
using Models.Model.Tag;
using UnityEngine;
using EcsTimers = Framework.Legacy.Ecs.Timers.Timers;
using LegacyLogger = Framework.Legacy.Utility.Logger.ILogger;

namespace Assets.Core.Sync.Controllers
{
    public class SyncGameManager
    {
        private sealed class OfflineLogger : LegacyLogger
        {
            public void Error(string message) { }
            public void Warning(string message) { }
            public void Info(string message) { }
            public void Debug(string message) { }
            public void Warning(string format, params object[] args) { }
            public void Info(string format, params object[] args) { }
            public bool IsLogAllowed(ILoggerLevel logLevel) => false;
        }

        private sealed class OfflineLoggers : ILoggers
        {
            private static readonly OfflineLogger Instance = new OfflineLogger();
            public LegacyLogger Get(string category) => Instance;
            public LegacyLogger ToggleableGet(string category) => Instance;
        }

        private sealed class OfflineProfilers : IProfilers
        {
        }

        private sealed class OfflinePlayerUidProvider : IPlayerUidProvider
        {
            public string PlayerUid => "offline_local_player";
        }

        private sealed class OfflineTournamentValidator : IBackwardsCompatibilityTournamentValidator
        {
            public bool IsValid(string tournamentRuleId) => false;
        }

        private sealed class OfflineUdpWrapper : IUdpWrapper
        {
            public event Action Connecting;
            public event Action<string> Closed;
            public event Action Authorized;
            public event Action Disconnected;
            public event Action<IValue, ICallbacks> RequestReceived;
            public event Action<int> LatencyUpdated;
            public INetworkStatistic Statistic => null;
            public bool IsAuthenticated => false;
            public NetworkClientConnectState ConnectState => default;
            public void SendMessage(IMessage message, ICallbacks callbacks) { }
            public void SendUnreliableMessage(IMessage message) { }
            public Framework.Legacy.Core.Awaiter.IAwaiter<IEither<ValueTuple<PeerConnectFail, string>, Framework.Legacy.Core.Custom.Async.Unit>> Connect(string address, int port, string destination, string peer, string token, int defaultPing) => null;
            public void Close(string reason) { }
            public void CloseNow(string reason) { }
            public bool IsConnectionParamsEquals(string address, int port, string token) => false;
        }

        private readonly float _clientTick;
        private readonly int _serverTick;
        private readonly int _serverTickRate;
        private readonly global::Assets.Core.Manager.BtlConnectManager.IBtlConnection _btlConnection;
        private readonly HashSet<string> _clanBadWords;
        private readonly string _platform;
        private readonly global::Assets.Core.Manager.IGameManagerContext _context;
        private readonly global::Assets.Core.Game.Dialogs.SystemNotificationDialog _systemNotificationDialog;
        private readonly IRegisterFactories _factories;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly TimeController _timeController;
        private EcsTimers _userUpdateTimers;
        private EcsTimers _battleUpdateTimers;
        private IEntityContext _userEntityContext;
        private IEntityContext _battleEntityContext;
        private ISyncModels _models;
        private global::Assets.Core.Sync.Models.ISyncCommonCombineModel _commonCombineModel;
        private SyncSenders _senders;
        private global::Assets.Core.Sync.BattleSessionManager _battleSessionManager;
        private global::Assets.Core.Game.Start.ServerRestartNotificationController _restartNotificationController;
        private global::LdoeClient.Models.RequestReceiverController _requestReceiverController;
        private readonly global::Assets.Core.Sync.Controllers.Social.Invites.InvitesQueueModel _invitesQueueModel;
        private readonly global::Assets.Core.Sync.Controllers.Social.Invites.SquadReadyCheckFailModel _readyCheckFailModel;
        private global::Assets.Assets.Core.Sync.Utils.ClusterSelector _clusterSelector;
        private bool _isInited;
        private bool _userEntitiesResetPending;
        private global::LdoeClient.Models.Chat.ChatWarningsObserver _chatWarningsObserver;
        private readonly global::Assets.Core.Sync.Controllers.Skins.NotifyLockModel _notifyLock;
        private readonly global::Assets.Core.Sync.Models.MusicPreserverModel _musicPreserver;
        public event Action<IValue> BattleUdpRequestReceived;

        private bool IsParseBinaryLogs => false;
        public ITagDescription TagDescription => _models?.TagDescription;
        public INow UserNow => _timeController?.UserNow;
        public INow BattleNow => _timeController?.BattleNow;
        public TimeController TimeController => _timeController;
        public IEntityContext UserEntityContext => _userEntityContext;
        public IEntityContext BattleEntityContext => _battleEntityContext;
        public ISyncModels Models => _models;
        public global::Assets.Core.Sync.Models.ISyncCommonCombineModel CommonCombineModel => _commonCombineModel;
        public SyncSenders Senders => _senders;
        public global::Assets.Assets.Core.Sync.Utils.ClusterSelector ClusterSelector => _clusterSelector;
        public int ServerTick => _serverTick;
        public int ServerTickRate => _serverTickRate;
        public bool IsInited => _isInited;
        public IUdpWrapper UserWrapper => null;
        public global::Assets.Core.Sync.BattleSessionManager BattleSessionManager => _battleSessionManager;
        public global::Assets.Core.Sync.Controllers.Social.Invites.InvitesQueueModel InvitesQueueModel => _invitesQueueModel;
        public global::Assets.Core.Sync.Controllers.Social.Invites.SquadReadyCheckFailModel ReadyCheckFailModel => _readyCheckFailModel;
        public global::Assets.Core.Sync.Controllers.Skins.NotifyLockModel NotifyLock => _notifyLock;
        public global::Assets.Core.Sync.Models.MusicPreserverModel MusicPreserver => _musicPreserver;
        public IPlayerUidProvider PlayerUidProvider { get; private set; }

        public SyncGameManager(
            global::Assets.Core.Manager.RequestManager requestManager,
            HashSet<string> clanBadWords,
            string platform,
            global::Assets.Core.Game.Dialogs.SystemNotificationDialog systemNotificationDialog,
            global::Assets.Core.Manager.IGameManagerContext context,
            IRegisterFactories factories,
            IReferences references,
            global::Assets.Core.Manager.NetworkContext networkContext,
            global::Assets.Core.Manager.GameManager manager)
        {
            _clientTick = 0.05f;
            _serverTick = 50;
            _serverTickRate = 20;
            _btlConnection = requestManager?.BtlConnection;
            _clanBadWords = clanBadWords ?? new HashSet<string>();
            _platform = platform;
            _context = context;
            _systemNotificationDialog = systemNotificationDialog;
            _factories = factories;
            _manager = manager;
            _notifyLock = new global::Assets.Core.Sync.Controllers.Skins.NotifyLockModel();
            _musicPreserver = new global::Assets.Core.Sync.Models.MusicPreserverModel();
            PlayerUidProvider = new OfflinePlayerUidProvider();

            SetNow userSetNow = new SetNow();
            SetNow battleSetNow = new SetNow();
            long nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            userSetNow.Set(nowMs);
            battleSetNow.Set(nowMs);
            RealNow realNow = new RealNow();
            OfflineUdpWrapper offlineUdp = new OfflineUdpWrapper();
            _timeController = new TimeController(battleSetNow, userSetNow, realNow, offlineUdp, offlineUdp, _serverTick, _clientTick, 1000L, false, 1000L, 100L);
            Init(references);
        }

        private void Init(IReferences syncReferences)
        {
            if (syncReferences == null)
            {
                return;
            }

            try
            {
                _userUpdateTimers = new EcsTimers(_timeController.UserNow);
                _battleUpdateTimers = new EcsTimers(_timeController.BattleNow);
                OfflineLoggers loggers = new OfflineLoggers();
                OfflineProfilers profilers = new OfflineProfilers();
                EmptyMetrics metrics = new EmptyMetrics();
                Engine userSystems = new Engine();
                Engine battleSystems = new Engine();
                _userEntityContext = new EntityContext(_factories, syncReferences, loggers, profilers, _userUpdateTimers, userSystems, metrics);
                _battleEntityContext = new EntityContext(_factories, syncReferences, loggers, profilers, _battleUpdateTimers, battleSystems, metrics);
                OfflineUdpWrapper offlineUdp = new OfflineUdpWrapper();
                _models = new SyncModels(
                    _userEntityContext,
                    _battleEntityContext,
                    _timeController,
                    _clanBadWords,
                    string.Empty,
                    "en",
                    string.Empty,
                    offlineUdp,
                    _serverTick,
                    PlayerUidProvider,
                    false,
                    false,
                    new OfflineTournamentValidator());

                if (_models.UserModel.Resources.TryGetValue("energy", out Framework.Legacy.Ecs.Resource.IResource energyResource) && energyResource is RenewableResource renewableEnergy)
                {
                    RestoreOfflineEnergy(renewableEnergy);
                    renewableEnergy.AmountChanged += OnOfflineEnergyChanged;
                }

                if (_models.UserModel.Resources.TryGetValue("coins", out Framework.Legacy.Ecs.Resource.IResource coinsResource))
                {
                    coinsResource.Amount = 0L;
                }

                _isInited = false;
            }
            catch (Exception ex)
            {
                Debug.LogError("[SyncGameManager] Offline SyncModels init failed: " + ex);
            }
        }

        private void OnIdentityCleared()
        {
        }

        private void ResetUserEntitiesIfPending()
        {
        }

        public bool IsCoop()
        {
            return false;
        }

        private void CreateRequestReceiveController()
        {
        }

        private void OnBattleUdpRequestReceived(IValue value)
        {
            BattleUdpRequestReceived?.Invoke(value);
        }

        private void DebugLogs(IValue value)
        {
        }

        private void DebugLog(IValue value, bool isWhole)
        {
        }

        public void UpdateClanRegion()
        {
        }

        public void MonoUpdate()
        {
            if (_timeController != null)
            {
                long nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                _timeController.UserNow.Set(nowMs);
                _timeController.BattleNow.Set(nowMs);
            }
            _userUpdateTimers?.Update();
            _battleUpdateTimers?.Update();
        }

        private static string GetOfflineEnergyPath()
        {
            return System.IO.Path.Combine(global::Assets.Core.Helpers.SaveRootPath.Get(), "offline_energy.dat");
        }

        private void RestoreOfflineEnergy(RenewableResource energy)
        {
            long max = energy.Description.Maximum;
            long target = max;
            try
            {
                string path = GetOfflineEnergyPath();
                if (System.IO.File.Exists(path))
                {
                    string[] parts = System.IO.File.ReadAllText(path).Trim().Split('|');
                    if (parts.Length == 2
                        && long.TryParse(parts[0], out long savedAmount)
                        && long.TryParse(parts[1], out long savedTsMs))
                    {
                        long nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                        long elapsedMs = Math.Max(0L, nowMs - savedTsMs);
                        long recoveryTime = Math.Max(1000L, energy.Description.RecoveryTime);
                        long recovered = (elapsedMs / recoveryTime) * energy.Description.RecoveryStep;
                        target = Math.Max(0L, Math.Min(max, savedAmount + recovered));
                    }
                }
            }
            catch (Exception)
            {
                target = max;
            }
            energy.Amount = target;
        }

        private void OnOfflineEnergyChanged(Framework.Legacy.Ecs.Resource.IResource resource, long oldValue, long newValue)
        {
            SaveOfflineEnergy();
        }

        public void SaveOfflineEnergy()
        {
            if (_models?.UserModel?.Resources == null)
            {
                return;
            }
            if (!_models.UserModel.Resources.TryGetValue("energy", out Framework.Legacy.Ecs.Resource.IResource energyResource)
                || !(energyResource is RenewableResource renewableEnergy))
            {
                return;
            }
            try
            {
                string path = GetOfflineEnergyPath();
                string dir = System.IO.Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir))
                {
                    System.IO.Directory.CreateDirectory(dir);
                }
                long nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                System.IO.File.WriteAllText(path, renewableEnergy.Amount + "|" + nowMs);
            }
            catch (Exception)
            {
            }
        }
    }
}
