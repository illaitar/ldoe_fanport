// PORTED_CLASS: Assets.Core.Manager.AnalyticsManager
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AppsFlyerSDK;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Manager.AppsFlyerWrappers;
using Assets.Core.Manager.InitAnalyticsEventParameterDescriptions;
using Assets.Core.Manager.TechnicalAnalyticsTracks;
using Assets.Core.Models.Analytics;
using Assets.Core.Models.Analytics.Aggeration;
using Assets.Core.Models.Analytics.Event.Model;
using Assets.Core.Models.Analytics.LocationComplete;
using Assets.Core.Models.Analytics.RadioDefence;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.RegionalEncounters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.LdoeCMP;
using Client.Auth.Session;
using Client.Game.Dialogs.HelpshiftProvider;
using Client.Manager.Analytics.FirebaseAnalytics;
using Client.Manager.Analytics.InitAnalyticsEventParameterDescriptions;
using DevToDev.Analytics;
using Extensions;
using fastJSON;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using JetBrains.Annotations;
using LdoeClient.Controllers.Time;
using LdoeClient.Utils;
using Models.Extensions;
using Models.Unit;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Purchasing;
using Utils;

namespace Assets.Core.Manager
{
    public class AnalyticsManager : ManagerBase, IAnalyticsManager, ISaveManager, ISerializableObject
    {
        private static readonly int DevToDevIncorrectId;
        private readonly HashSet<string> _stepSended = new HashSet<string>();
        private readonly Dictionary<string, DevToDevSender> _devToDevSenders = new Dictionary<string, DevToDevSender>();
        private readonly HashSet<string> _ignoreRequests = new HashSet<string> { "battle_input" };
        private readonly List<TutorAnalyticListener> _tutorAnalyticListener = new List<TutorAnalyticListener>();
        private const string LastLocationMovementType = "analitycs_last_location_movement_type";
        private const string QuestsNoneCategory = "quests_none_source";
        private const string RegionalSideQuestCategory = "regional_daily";
        private const string LastRegionalSideQuestId = "analytics_last_regional_side_quest";
        private const string LastRegionalSideQuestTaskId = "analytics_last_regional_side_quest_task";
        private const string NullPointOfInterestId = "NULL";
        private readonly string _performanceUrl = "https://stats.ldoe.kefir.games/stats/rustz_perfomance_log";
        private GameManager _manager;
        private static string _devToDevDeviceId;
        private static int _devToDevDeviceIdHash;
        public const int AB_TEST_VARIANTS = 4;
        private MidSeasonAnalyticsSender _midSeasonAnalyticsSender;
        private Awaiter<bool> _initAwaiter = new Awaiter<bool>();
        private readonly ITechnicalTracksSender _technicalTracksSender = TechnicalTracksSenderFactory.Build();
#pragma warning disable 0169
        private string _lastStep;
        private DateTime _lastStepTs;
#pragma warning restore 0169
        private IFluentAnalyticsSender _fluentSender;
        private ServerResourceIncomingAnalyticsObserver _serverResourceIncomingAnalyticsObserver;
        private readonly List<ClientResourceAnalyticsObserver> _clientResourceAnalyticsObserverList = new List<ClientResourceAnalyticsObserver>();
        private IAwaiter<IEither<string, Unit>> _fluentSendWaiter = CompletedAwaiter.Of<IEither<string, Unit>>(new Right<string, Unit>(Unit.unit));
        private WaitUntil _fluentParametersInitWaiter;
        private AnalyticsLeaveLocationsController _leaveLocationsController;
        [CanBeNull]
        private AnalyticTutorialController _tutorialController;
        private string _actualDeeplink = string.Empty;
        private RadioDefenceRunStatsModel _radioDefenceRunStats;
        private LocationCompleteStatsModel _locationCompleteStats;
        private Coroutine _battleStatisticsPing;
        private bool _battleStatisticsEnabled;

        // PORTED_RVA: 0x576f3c0
        public static string DevToDevDeviceId => _devToDevDeviceId;

        // PORTED_RVA: 0x576f418
        public bool IsSerializable => true;

        // PORTED_RVA: 0x576f420
        // PORTED_RVA: 0x576f428
        public int CountMessage { get; private set; }

        // PORTED_RVA: 0x576f430
        // PORTED_RVA: 0x576f438
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x576f440
        // PORTED_RVA: 0x576f448
        public ICMPController CmpController { get; private set; }

        // PORTED_RVA: 0x576f450
        // PORTED_RVA: 0x576f458
        public LocationsAnalyticsAggregatorModel LocationsAnalyticsAggregatorModel { get; private set; }

        // PORTED_RVA: 0x576f460
        // PORTED_RVA: 0x576f468
        public LocationsAnalyticsAggregatorController LocationsAnalyticsAggregatorController { get; private set; }

        // PORTED_RVA: 0x576f470
        // PORTED_RVA: 0x576f478
        public AnalyticsCoopController AnalyticsCoopController { get; private set; }

        // PORTED_RVA: 0x576f480
        // PORTED_RVA: 0x576f488
        public RadioDefenceStatsController RadioDefenceStats { get; private set; }

        // PORTED_RVA: 0x576f490
        // PORTED_RVA: 0x576f498
        public LocationCompleteStatsController LocationComplete { get; private set; }

        // PORTED_RVA: 0x577e858
        static AnalyticsManager()
        {
            DevToDevIncorrectId = 99;
            _devToDevDeviceIdHash = -1;
        }

        // PORTED_RVA: 0x576f4a0
        public AnalyticsManager(GameManager manager)
        {
            _manager = manager;
            _fluentParametersInitWaiter = new WaitUntil(CheckForFluentParametersInited);
        }

        // PORTED_RVA: 0x576f844
        // PORTED_RVA: 0x5780ff4
        // PORTED_RVA: 0x5781c48
        protected override async IAwaiter<Unit> OnInit(GameManager manager, IDictionary<string, object> data)
        {
            if (IsInitialized)
            {
                return Unit.unit;
            }

            CountMessage = 0;
            _fluentSender = GetFluentSender(manager);
            DTDAnalytics.SetLogLevel(DTDLogLevel.No);
            BindHelpshift();
            DisposeTutorialListeners();
            InitTutorialListeners();
            await InitDevToDev();
            CmpController = BuildCMPController(manager);
            CmpController.Activate();
            InitServerHistoryPointsObserver(_manager);
            _manager.GameSessionManager.CurrentSession.IdentityChanged += OnKefirIdLinkChanged;
            _manager.GameSessionManager.SessionClosed += OnSessionClosed;
            InitClientResourceObservers();
            _initAwaiter.Complete(IsDeviceIdCorrect());
            LocationsAnalyticsAggregatorModel = new LocationsAnalyticsAggregatorModel(
                manager,
                data.TryGetNode("locations_analytics"),
                new ILocationStatsSummarySender[]
                {
                    new SwampStatsSummarySender(manager),
                    new LaboratoryStatsSummarySender(manager),
                    new RaidStatsSummarySender(manager)
                });
            _radioDefenceRunStats = new RadioDefenceRunStatsModel(data.TryGetNode("radio_defence_run"));
            RadioDefenceStats = new RadioDefenceStatsController(_manager, _manager.References.Analytics.RadioDefenceStats, _radioDefenceRunStats);
            RadioDefenceStats.Activate();
            _locationCompleteStats = new LocationCompleteStatsModel(_manager.TsNow, data.TryGetNode("location_complete_run"));
            _leaveLocationsController = new AnalyticsLeaveLocationsController(_manager);
            _leaveLocationsController.Activate();
            AnalyticsCoopController = new AnalyticsCoopController(_manager);
            AnalyticsCoopController.Activate();
            if (AnalyticTutorialController.CheckNeedCreateController(_manager))
            {
                _tutorialController = new AnalyticTutorialController(_manager);
                _tutorialController.Activate();
            }

            IsInitialized = true;
            TryStartBattleStatisticsPing();
            return Unit.unit;
        }

        // PORTED_RVA: 0x576f940
        public void SetEnableStatistics(bool enableStatistics)
        {
            _battleStatisticsEnabled = enableStatistics;
            TryStartBattleStatisticsPing();
        }

        // PORTED_RVA: 0x576f948
        private void TryStartBattleStatisticsPing()
        {
            if (_battleStatisticsEnabled && IsInitialized && _battleStatisticsPing == null)
            {
                _battleStatisticsPing = Manager.StartCoroutine(BattleStatisticsPing());
            }
        }

        // PORTED_RVA: 0x576f9b0
        // PORTED_RVA: 0x576fa1c
        // PORTED_RVA: 0x577ea40
        // PORTED_RVA: 0x577ea44
        // PORTED_RVA: 0x577ef1c
        // PORTED_RVA: 0x577ef24
        // PORTED_RVA: 0x577ef5c
        private IEnumerator BattleStatisticsPing()
        {
            while (true)
            {
                yield return new WaitForSeconds(30f);
                INetworkStatistic statistic = Manager.RequestManager.BtlConnection.UdpHost.UdpBattleWrapper.Statistic;
                if (statistic != null)
                {
                    TimeController timeController = Manager.SyncGameManager.TimeController;
                    if (statistic.Check())
                    {
                        BattleStatisticEvent(
                            statistic.GetPercentile(50.0),
                            statistic.GetPacketLoss(),
                            timeController.InterpolationTime,
                            statistic.GetForcedCluster(),
                            statistic.Cluster());
                    }

                    statistic.Clear();
                }
            }
        }

        // PORTED_RVA: 0x576fa44
        public void OnEngineLoad()
        {
            LocationsAnalyticsAggregatorController = new LocationsAnalyticsAggregatorController(_manager, this);
            LocationsAnalyticsAggregatorController.Activate();
            LocationComplete = new LocationCompleteStatsController(_manager, _manager.References.Analytics.LocationComplete, _locationCompleteStats);
            LocationComplete.Activate();
        }

        // PORTED_RVA: 0x576fb4c
        public override void Dispose()
        {
            if (!IsInitialized)
            {
                return;
            }

            IsInitialized = false;
            _manager.GameSessionManager.CurrentSession.IdentityChanged -= OnKefirIdLinkChanged;
            _manager.GameSessionManager.SessionClosed -= OnSessionClosed;
            if (_battleStatisticsPing != null)
            {
                Manager.StopCoroutine(_battleStatisticsPing);
                _battleStatisticsPing = null;
            }

            CmpController.Deactivate();
            _midSeasonAnalyticsSender.Dispose();
            _leaveLocationsController.Deactivate();
            _tutorialController?.Deactivate();
            AnalyticsCoopController.Deactivate();
            _serverResourceIncomingAnalyticsObserver.Deactivate();
            DisposeClientResourceObservers();
            RadioDefenceStats.Deactivate();
            LocationsAnalyticsAggregatorController.Deactivate();
            LocationComplete?.Deactivate();
            _initAwaiter = new Awaiter<bool>();
        }

        // PORTED_RVA: 0x5770078
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x577007c
        private void InitClientResourceObservers()
        {
            foreach (ClientResourceAnalyticsObserverDescription description in _manager.References.Analytics.ClientResourcesObserverList)
            {
                ClientResourceAnalyticsObserver observer = new ClientResourceAnalyticsObserver(_manager.EntityContext, description);
                observer.Activate();
                _clientResourceAnalyticsObserverList.Add(observer);
            }
        }

        // PORTED_RVA: 0x576ff08
        private void DisposeClientResourceObservers()
        {
            foreach (ClientResourceAnalyticsObserver observer in _clientResourceAnalyticsObserverList)
            {
                observer.Deactivate();
            }

            _clientResourceAnalyticsObserverList.Clear();
        }

        // PORTED_RVA: 0x57702cc
        private ICMPController BuildCMPController(GameManager manager)
        {
            return new AndroidSfbxCMPController(manager);
        }

        // PORTED_RVA: 0x5770328
        public bool CheckCmpFormAvailability()
        {
            return CmpController.CheckConsentFormAvailability();
        }

        // PORTED_RVA: 0x57703cc
        public void ReOpenCMPForm()
        {
            CmpController.ReOpenCMPForm();
        }

        // PORTED_RVA: 0x5770470
        public void ResetCmp()
        {
            CmpController.ResetConsent();
        }

        // PORTED_RVA: 0x5770514
        private void InitServerHistoryPointsObserver(GameManager manager)
        {
            _serverResourceIncomingAnalyticsObserver = new ServerResourceIncomingAnalyticsObserver(manager.EntityContext);
            _serverResourceIncomingAnalyticsObserver.Activate();
        }

        // PORTED_RVA: 0x57705a8
        private static IFluentAnalyticsSender GetFluentSender(GameManager manager)
        {
            if (!manager.ConnectionInfo.FluentAnalyticsEnable)
            {
                return new EmptyFluentAnalyticsSender();
            }

            IFluentAnalyticsSender sender = new AttemptsFluentAnalyticsSender(
                new FluentAnalyticsSender(manager, manager.ConnectionInfo.FluentAnalyticsUrl),
                3);

            return Platform.CurrentBuild switch
            {
                Platform.Build.Develop => new DebugFluentAnalyticsSender(sender),
                Platform.Build.Release => sender,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        // PORTED_RVA: 0x5770a84
        private static string GetDevToDevCredentials()
        {
            if (Platform.CurrentBuild == Platform.Build.Develop || Platform.CurrentEnvironment == Platform.Environment.Editor)
            {
                return "c124d5a7-db2d-013d-b4e6-37e8f62ad2c8";
            }

            switch (Platform.CurrentLdoePlatform)
            {
                case LdoePlatform.Mobile:
                    if (Platform.CurrentDevice == Platform.Device.Standalone)
                    {
                        return "5664c71e-5d09-0efb-a3cc-38ddb864ead2";
                    }

                    switch (Platform.CurrentMobile)
                    {
                        case Platform.Mobile.Ios:
                            return "4714a137-fddc-096b-acb2-2482c57c5b73";
                        case Platform.Mobile.Android:
                            return Platform.CurrentAndroid switch
                            {
                                Platform.Android.Google => "5664c71e-5d09-0efb-a3cc-38ddb864ead2",
                                Platform.Android.Samsung => "1394dd9e-2c47-01cb-a98a-069b0e0596e3",
                                Platform.Android.Amazon => "eec32351-ef04-0ce6-9487-49da6c968e60",
                                Platform.Android.Huawei => "91372833-d8f2-0b83-8318-2871e16f6b88",
                                Platform.Android.RuStore => "1851846c-b652-0fef-921b-e38ae1d34d62",
                                Platform.Android.AppBazar => "c17c837e-27f9-0fe2-81b9-9778d47af762",
                                Platform.Android.Catappult => "51ea2efd-1582-0672-b460-ca3ba64aac5b",
                                Platform.Android.Xiaomi => "1ad6ffc3-8de7-090c-9f6b-25b1428451e7",
                                Platform.Android.Kefir => "cc5448fe-66d3-0cd0-8a7a-59d25e490783",
                                _ => throw new ArgumentOutOfRangeException(nameof(Platform.CurrentAndroid), Platform.CurrentAndroid, null)
                            };
                        default:
                            throw new ArgumentOutOfRangeException(nameof(Platform.CurrentMobile), Platform.CurrentMobile, null);
                    }
                case LdoePlatform.Pc:
                    return "0ac6e885-271b-0bee-b0f8-ca85e8261849";
                case LdoePlatform.Support:
                case LdoePlatform.UITest:
                    return "c124d5a7-db2d-013d-b4e6-37e8f62ad2c8";
                default:
                    throw new ArgumentOutOfRangeException(nameof(Platform.CurrentLdoePlatform), Platform.CurrentLdoePlatform, null);
            }
        }

        // PORTED_RVA: 0x5770dcc
        // PORTED_RVA: 0x577e9d0
        // PORTED_RVA: 0x577fa60
        // PORTED_RVA: 0x5780424
        private async IAwaiter<Unit> InitDevToDev()
        {
            string credentials = GetDevToDevCredentials();
            DTDAnalyticsConfiguration config = new DTDAnalyticsConfiguration
            {
                LogLevel = DTDLogLevel.No,
                TrackingAvailability = DTDTrackingStatus.Enable,
                UserId = _manager.GameSessionManager.UidSocket,
                ApplicationVersion = _manager.Version.ToString(CultureInfo.InvariantCulture),
                CurrentLevel = GetPlayerCurrentLevel(_manager.Player)
            };
            DTDAnalytics.Initialize(credentials, config);
            DTDUserCard.Set("name", _manager.Player.Name);
            if (Platform.CurrentLdoePlatform == LdoePlatform.UITest)
            {
                _devToDevDeviceId = "ldoe_ui_test";
            }
            else if (string.IsNullOrEmpty(_devToDevDeviceId))
            {
                _devToDevDeviceId = "offline_local_device";
            }

            bool hasDeviceId = IsDeviceIdCorrect();
            if (Options.TestDTDHashId.enabled)
            {
                _devToDevDeviceIdHash = Options.TestDTDHashId.value;
            }
            else if (_manager.Player.IsDevToDevHashCodeStored)
            {
                _devToDevDeviceIdHash = _manager.Player.DevToDevHashCode;
            }
            else
            {
                _devToDevDeviceIdHash = hasDeviceId ? _devToDevDeviceId.GetHashCode() : DevToDevIncorrectId;
            }

            _manager.Player.SetDevToDevVersion(_devToDevDeviceIdHash);
            int abVersion = GetABVersion(AB_TEST_VARIANTS);
            SendFluentEvent("devtodev_version", "set", abVersion.ToString(CultureInfo.InvariantCulture), 1);
            EnqueueDevToDevEvent("devtodev_version", "set", abVersion.ToString(CultureInfo.InvariantCulture), 1);
            _midSeasonAnalyticsSender = new MidSeasonAnalyticsSender(_manager);
            _midSeasonAnalyticsSender.Init();
            return Unit.unit;
        }

        // PORTED_RVA: 0x5770e94
        public static int GetABVersion(int versionsCount)
        {
            return Math.Abs(_devToDevDeviceIdHash) % versionsCount;
        }

        // PORTED_RVA: 0x5770f38
        // PORTED_RVA: 0x578309c
        // PORTED_RVA: 0x578332c
        private static async IAwaiter<bool> WaitForDeviceId()
        {
            float devToDevWait = 0f;
            while (!IsDeviceIdCorrect() && devToDevWait < 10000f)
            {
                await Task.Delay(100);
                devToDevWait += 100f;
            }

            return IsDeviceIdCorrect();
        }

        // PORTED_RVA: 0x5770fec
        private static bool IsDeviceIdCorrect()
        {
            return !string.IsNullOrEmpty(_devToDevDeviceId);
        }

        // PORTED_RVA: 0x5771054
        private static int GetPlayerCurrentLevel(Player player)
        {
            IExperienceResource experience = player.Resources.Get<IExperienceResource>("experience");
            return experience != null ? experience.CurrentLevelIndex + 1 : 0;
        }

        // PORTED_RVA: 0x57711ac
        // PORTED_RVA: 0x577f560
        // PORTED_RVA: 0x577fa08
        public async IAwaiter<Unit> InitAppsFlyer()
        {
            string userId = _manager.GameSessionManager.UidSocket;
            AppsFlyerAdditionalData additionalData = await FillDefaultAppsFlyerAdditionalData(new AppsFlyerAdditionalData());
            AppsFlyerInitializer.Init(userId, additionalData, _manager.AppsFlyerTrackerCallbacks, _manager.AppsFlyerPurchaseValidationCallbacks, CmpController);
            return Unit.unit;
        }

        // PORTED_RVA: 0x5771278
        private void OnSessionClosed(IGameSession session)
        {
            if (!session.Closure.Requested)
            {
                DisconnectEvent();
            }
        }

        // PORTED_RVA: 0x57716a8
        private void OnKefirIdLinkChanged(PlayerIdentity identity)
        {
            UpdateAppsflyerAdditionalData(new AppsFlyerAdditionalData());
        }

        // PORTED_RVA: 0x5771704
        // PORTED_RVA: 0x5782d58
        // PORTED_RVA: 0x5783090
        public async void UpdateAppsflyerAdditionalData(AppsFlyerAdditionalData data)
        {
            AppsFlyerInitializer.UpdateAppsFlyerAdditionalData(await FillDefaultAppsFlyerAdditionalData(data));
        }

        // PORTED_RVA: 0x57717c4
        // PORTED_RVA: 0x577ef64
        // PORTED_RVA: 0x577f508
        private async IAwaiter<AppsFlyerAdditionalData> FillDefaultAppsFlyerAdditionalData(AppsFlyerAdditionalData data)
        {
            data.DevToDevId = IsDeviceIdCorrect()
                ? _devToDevDeviceId
                : DevToDevIncorrectId.ToString(CultureInfo.InvariantCulture);
            data.UserLevel = GetPlayerCurrentLevel(_manager.Player).ToString();
            data.AppInstanceId = await FirebaseAnalyticsManager.GetAnalyticsInstanceIdAsync();
            data.KefirId = _manager.GameSessionManager.CurrentSession.Identity.KefirId ?? string.Empty;
            (bool hasDeeplink, string deeplink) = _manager.DeepLinkingManager.GetAnalyticsDeeplink(_manager.References);
            if (hasDeeplink)
            {
                _actualDeeplink = deeplink;
            }

            if (!string.IsNullOrEmpty(_actualDeeplink))
            {
                data.DeepLink = _actualDeeplink;
            }

            return data;
        }

        // PORTED_RVA: 0x57718ac
        private void BindHelpshift()
        {
            HelpshiftProvider.SetEventsListener(new LdoeHelpshiftEventsListener(this));
        }

        // PORTED_RVA: 0x5771938
        private void InitTutorialListeners()
        {
            foreach (string flagId in _manager.References.TutorialDescription.TutorFlagIds)
            {
                BoolFlag boolFlag = _manager.Player.BoolFlags[flagId];
                if (!boolFlag.IsActive)
                {
                    TutorAnalyticListener listener = new TutorAnalyticListener(_manager, boolFlag, flagId);
                    listener.Init();
                    _tutorAnalyticListener.Add(listener);
                }
            }
        }

        // PORTED_RVA: 0x5771bec
        private void DisposeTutorialListeners()
        {
            foreach (TutorAnalyticListener listener in _tutorAnalyticListener)
            {
                listener.Dispose();
            }

            _tutorAnalyticListener.Clear();
        }

        // PORTED_RVA: 0x5771d5c
        public void SendBanDialogOpenEvent(string reasonId, int period)
        {
            SendFluentEvent("ban", "show", reasonId, period);
            EnqueueDevToDevEvent("ban", "show", reasonId, period);
        }

        // PORTED_RVA: 0x5771e74
        public void SetUnreadMessagesCount(int count)
        {
            CountMessage = count;
        }

        // PORTED_RVA: 0x5771e7c
        public void ClearMessageCount()
        {
            CountMessage = 0;
        }

        // PORTED_RVA: 0x5771e84
        public void BlogButton()
        {
            SendFluentEvent("fb_group", "click", string.Empty, 1);
            EnqueueDevToDevEvent("fb_group", "click", string.Empty, 1);
        }

        // PORTED_RVA: 0x5771f5c
        public void NewsButton()
        {
            SendFluentEvent("news_group", "click", string.Empty, 1);
            EnqueueDevToDevEvent("news_group", "click", string.Empty, 1);
        }

        // PORTED_RVA: 0x5772034
        public void ShareButton()
        {
            SendFluentEvent("season_4", "photo_share", string.Empty, 1);
            EnqueueDevToDevEvent("season_4", "photo_share", string.Empty, 1);
        }

        // PORTED_RVA: 0x577210c
        public void SendSceneLoadTime(bool isLoadingFromStart, DateTime loadingStartTs, string currentLocationId, string lastVisitedLocationId)
        {
            if (isLoadingFromStart)
            {
                loadingStartTs = GameManager.StartTs;
            }

            int elapsedTime = GetElapsedTime(loadingStartTs);
            string action = isLoadingFromStart
                ? "start"
                : (currentLocationId != null ? "location" : "global_map");
            string label = currentLocationId ?? lastVisitedLocationId ?? "global_map";
            string subLabel = _manager.QualityChanged.Item.Level.ToString(CultureInfo.InvariantCulture);
            SendFluentEvent("loading", action, label, elapsedTime, subLabel);
            EnqueueDevToDevEvent("loading", action, label, elapsedTime, subLabel);
        }

        // PORTED_RVA: 0x57724b4
        public void EnterLocation(string locationId)
        {
            int elapsedTime = GetElapsedTime(_manager.GameSceneManager.StartSwitchLevelTs);
            string movementType = LdoePlayerPrefs.GetString(LastLocationMovementType, "");
            EnqueueDevToDevEvent("location", "enter", locationId, elapsedTime, movementType);
            SendFluentEvent("location", "enter", locationId, elapsedTime, movementType);
            string locationAlias = GetLocationAlias(locationId);
            if (IsFirstEventOccur("enter_location_" + locationAlias))
            {
                SendFluentEvent("first_time_event", "enter_location", locationAlias, 1);
                EnqueueDevToDevEvent("first_time_event", "enter_location", locationAlias, 1);
            }
        }

        // PORTED_RVA: 0x5772828
        public void ExitLocation(string id)
        {
            int elapsedTime = GetElapsedTime(_manager.GameSceneManager.StartSwitchLevelTs);
            EnqueueDevToDevEvent("location", "exit", id, elapsedTime);
        }

        // PORTED_RVA: 0x5772338
        private static int GetElapsedTime(DateTime startTs)
        {
            return (int)(DateTime.Now - startTs).TotalMilliseconds;
        }

        // PORTED_RVA: 0x5772914
        public void SeasonButtonClick()
        {
            if (IsFirstEventOccur("season_button_click"))
            {
                EnqueueDevToDevEvent("first_time_event", "click", "seasons", 1);
            }
        }

        // PORTED_RVA: 0x57729dc
        public void CollectionFinalize(string collectionId)
        {
            SendFluentEvent("collection", "finalize", collectionId, 1);
            EnqueueDevToDevEvent("collection", "finalize", collectionId, 1);
        }

        // PORTED_RVA: 0x5772aa8
        public void BunkerTouchTerminal()
        {
            SendFluentEvent("bunker", "enter_terminal", string.Empty, 1);
            EnqueueDevToDevEvent("bunker", "enter_terminal", string.Empty, 1);
        }

        // PORTED_RVA: 0x5772b80
        // PORTED_RVA: 0x578047c
        // PORTED_RVA: 0x5780a4c
        public async void LocationTrigger(string locationId, string trigger)
        {
            await _initAwaiter;
            if (_manager.References.Analytics.TryGetLocationTriggerAnalyticsData(_manager.Player, locationId, trigger, out (string category, int hardMode) data))
            {
                SendFluentEvent(data.category, "trigger", trigger, data.hardMode);
                EnqueueDevToDevEvent(data.category, "trigger", trigger, data.hardMode);
            }
        }

        // PORTED_RVA: 0x5772c58
        public void BunkerAStart()
        {
            SendFluentEvent("bunker", "start", string.Empty, 1);
            EnqueueDevToDevEvent("bunker", "start", string.Empty, 1);
        }

        // PORTED_RVA: 0x5772d30
        public void ShopCategorySwitched(string label)
        {
            SendFluentEvent("market_2", "switch", label, 1);
            EnqueueDevToDevEvent("market_2", "switch", label, 1);
        }

        // PORTED_RVA: 0x5772dfc
        public void ShopPackEntered(string packId)
        {
            SendFluentEvent("market_2", "pack", packId, 1);
            EnqueueDevToDevEvent("market_2", "pack", packId, 1);
        }

        // PORTED_RVA: 0x5772ec8
        public void ShopBuyButtonClicked(string transactionId, int paymentType)
        {
            SendFluentEvent("market_2", "buy_clicked", transactionId, paymentType);
            EnqueueDevToDevEvent("market_2", "buy_clicked", transactionId, paymentType);
        }

        // PORTED_RVA: 0x5772f98
        public void QuestActivated(string questId)
        {
            if (GetQuestCategory(questId, out string category))
            {
                SendFluentEvent(category, "quest_activated", questId, 1);
                EnqueueDevToDevEvent(category, "quest_activated", questId, 1);
            }
        }

        // PORTED_RVA: 0x5773124
        public void QuestCompleted(string questId)
        {
            if (GetQuestCategory(questId, out string category))
            {
                SendFluentEvent(category, "quest_completed", questId, 1);
                EnqueueDevToDevEvent(category, "quest_completed", questId, 1);
            }
        }

        // PORTED_RVA: 0x57731ec
        public void QuestRestarted(string questId)
        {
            if (GetQuestCategory(questId, out string category))
            {
                SendFluentEvent(category, "quest_restarted", questId, 1);
                EnqueueDevToDevEvent(category, "quest_restarted", questId, 1);
            }
        }

        // PORTED_RVA: 0x57732b4
        public void QuestCanceled(string questId)
        {
            if (GetQuestCategory(questId, out string category))
            {
                SendFluentEvent(category, "quest_canceled", questId, 1);
                EnqueueDevToDevEvent(category, "quest_canceled", questId, 1);
            }
        }

        // PORTED_RVA: 0x577337c
        public void QuestTaskCompleted(string questId, string taskId)
        {
            RecordRegionalSideQuestTaskCompleted(questId, taskId);
            if (GetQuestCategory(questId, out string category))
            {
                SendFluentEvent(category, "task_completed", questId, 1, taskId);
                EnqueueDevToDevEvent(category, "task_completed", questId, 1, taskId);
            }
        }

        // PORTED_RVA: 0x5773444
        private void RecordRegionalSideQuestTaskCompleted(string questId, string taskId)
        {
            if (TryGetQuestAnalyticsCategory(questId, out string category) && category == RegionalSideQuestCategory)
            {
                LdoePlayerPrefs.SetString(LastRegionalSideQuestId, questId);
                LdoePlayerPrefs.SetString(LastRegionalSideQuestTaskId, taskId);
            }
        }

        // PORTED_RVA: 0x57735b4
        public string GetLastRegionalSideQuest()
        {
            return LdoePlayerPrefs.GetString(LastRegionalSideQuestId, "");
        }

        // PORTED_RVA: 0x5773634
        public string GetLastRegionalSideQuestTask()
        {
            return LdoePlayerPrefs.GetString(LastRegionalSideQuestTaskId, "");
        }

        // PORTED_RVA: 0x577352c
        private bool TryGetQuestAnalyticsCategory(string questId, out string category)
        {
            if (_manager.References.QuestCatalog.TryGetAnalyticsCategory(questId, out category))
            {
                return true;
            }

            return _manager.References.Analytics.TryGetQuestAnalyticsCategory(questId, out category);
        }

        // PORTED_RVA: 0x5773060
        private bool GetQuestCategory(string questId, out string category)
        {
            if (!TryGetQuestAnalyticsCategory(questId, out category))
            {
                category = QuestsNoneCategory;
            }

            return !_manager.References.Analytics.IgnoredCategories.Contains(category);
        }

        // PORTED_RVA: 0x57723f8
        public void CustomTrack(bool sendToDb, bool sendToD2D, string category, string action, string label, int value = 1, string subLabel = "", IDictionary<string, object> additionalFields = null)
        {
            if (sendToDb)
            {
                SendFluentEvent(category, action, label, value, subLabel, additionalFields);
            }

            if (sendToD2D)
            {
                EnqueueDevToDevEvent(category, action, label, value, subLabel, additionalFields);
            }
        }

        // PORTED_RVA: 0x5773768
        public void SendWorkbench(string category, string action, string id, int cost)
        {
            SendFluentEvent(category, action, id, cost);
            EnqueueDevToDevEvent(category, action, id, cost);
        }

        // PORTED_RVA: 0x5773818
        public void HeroLevelUp(int currentLevel, string locationId)
        {
            string locationAlias = GetLocationAlias(locationId);
            SendFluentEvent("hero", "level_up", locationAlias, currentLevel);
            EnqueueDevToDevEvent("hero", "level_up", locationAlias, currentLevel);
            DTDAnalytics.LevelUp(currentLevel);
            Dictionary<string, string> eventValues = new Dictionary<string, string>
            {
                { "level", currentLevel.ToString() }
            };
            SendAppsflyerEvent("hero_level_up", eventValues);
            FirebaseAnalyticsManager.LogLvlUpEvent(currentLevel);
            CustomHeroLvlUp(currentLevel);
        }

        // PORTED_RVA: 0x5773a90
        private void CustomHeroLvlUp(int currentLevel)
        {
            if (_manager.References.AppsFlyerRules.IsHeroLevelDesired(currentLevel))
            {
                string eventId = string.Format("level_up_{0}", currentLevel);
                Dictionary<string, string> eventValues = new Dictionary<string, string>
                {
                    { "level", currentLevel.ToString() }
                };
                SendAppsflyerEvent(eventId, eventValues);
            }
        }

        // PORTED_RVA: 0x57739fc
        public void SendAppsflyerEvent(string eventId, Dictionary<string, string> eventValues = null)
        {
            AppsFlyer.sendEvent(eventId, eventValues);
            if (Options.IsDebug)
            {
                CustomLog(eventId);
            }
        }

        // PORTED_RVA: 0x5773bd8
        public void HeroChangeLocation(string globalMapLocationId, int cost, string moveType)
        {
            string locationAlias = GetLocationAlias(globalMapLocationId);
            EnqueueDevToDevEvent("hero", "change_location", locationAlias, cost, moveType);
            SendFluentEvent("hero", "change_location", locationAlias, cost, moveType);
            LdoePlayerPrefs.SetString(LastLocationMovementType, moveType);
        }

        // PORTED_RVA: 0x5773d44
        public void HeroSpeedUp(string globalMapLocationId, int energyCost)
        {
            SendFluentEvent("hero", "speedup", globalMapLocationId, energyCost);
            EnqueueDevToDevEvent("hero", "speedup", globalMapLocationId, energyCost);
        }

        // PORTED_RVA: 0x5773e14
        public void ActionRefill(string idRefill, int cost)
        {
            Dictionary<string, string> eventValues = new Dictionary<string, string>
            {
                { idRefill, cost.ToString() }
            };
            SendAppsflyerEvent("in_game_payment", eventValues);
            SendFluentEvent("auto", "refill", idRefill, cost);
            EnqueueDevToDevEvent("auto", "refill", idRefill, cost);
        }

        // PORTED_RVA: 0x5773f7c
        public void SendActionAds(string placement, string type, string sublabel = "", int analyticsValue = 1, string analyticsLabel = "")
        {
            string label = string.IsNullOrEmpty(analyticsLabel) ? placement : analyticsLabel;
            SendFluentEvent("ads", type, label, analyticsValue, sublabel);
            EnqueueDevToDevEvent("ads", type, label, analyticsValue, sublabel);
        }

        // PORTED_RVA: 0x577404c
        public void HealerCame()
        {
            SendFluentEvent("ads", "healer", "coming", 1);
            EnqueueDevToDevEvent("ads", "healer", "coming", 1);
        }

        // PORTED_RVA: 0x5774128
        public void HealerAdsStart(string healerBuffName)
        {
            SendFluentEvent("ads", "healer", "start", 1, healerBuffName);
            EnqueueDevToDevEvent("ads", "healer", "start", 1, healerBuffName);
        }

        // PORTED_RVA: 0x57741f4
        public void SendPoliceStationWaveTrigger(string waveNumber)
        {
            SendFluentEvent("police_station", "wave_trigger", "wave_" + waveNumber, 1);
            EnqueueDevToDevEvent("police_station", "wave_trigger", "wave_" + waveNumber, 1);
        }

        // PORTED_RVA: 0x57742f4
        public void TransactionBuy(Product product, string orderId, string shopAction)
        {
            if (product == null)
            {
                return;
            }

            DTDAnalytics.RealCurrencyPayment(orderId, (float)product.metadata.localizedPrice, shopAction, product.metadata.isoCurrencyCode);
        }

        // PORTED_RVA: 0x57743a8
        private void SendFluentEvent(string category, string action, string label, int value, long ts, string subLabel = "", IDictionary<string, object> additionalFields = null)
        {
            _manager.StartCoroutine(WaitSendFluentEvent(category, action, label, value, ts, subLabel, additionalFields));
        }

        // PORTED_RVA: 0x5771e2c
        private void SendFluentEvent(string category, string action, string label, int value, string subLabel = "", IDictionary<string, object> additionalFields = null)
        {
            SendFluentEvent(category, action, label, value, 0L, subLabel, additionalFields);
        }

        // PORTED_RVA: 0x57743d8
        // PORTED_RVA: 0x57744d8
        // PORTED_RVA: 0x5783384
        // PORTED_RVA: 0x5783388
        // PORTED_RVA: 0x5783f50
        // PORTED_RVA: 0x5783f58
        // PORTED_RVA: 0x5783f90
        private IEnumerator WaitSendFluentEvent(string category, string action, string label, int value, long ts, string subLabel, IDictionary<string, object> additionalFields = null)
        {
            yield return _fluentParametersInitWaiter;
            while (!_fluentSendWaiter.IsCompleted)
            {
                yield return null;
            }

            Dictionary<string, object> dict = CollectionPool<Dictionary<string, object>, KeyValuePair<string, object>>.Get();
            dict.Add("date", (long)_manager.TsNow.Now);
            dict.Add("platform", Platform.CurrentName);
            dict.Add("custom_id", _manager.GameSessionManager.UidSocket);
            dict.Add("name", _manager.Player.Name ?? "empty_name");
            dict.Add("d2d_id", _devToDevDeviceId);
            dict.Add("appsflyer_id", AppsFlyerInitializer.AppsFlyerInstance.getAppsFlyerId());
            dict.Add("category", category);
            dict.Add("action", action);
            dict.Add("label", label);
            dict.Add("value", value);
            dict.Add("sublabel", subLabel);
            dict.Add("level", _manager.Player.Resources.Get<ExperienceResource>("experience").CurrentLevelIndex + 1);
            dict.Add("vip", _manager.Player.VipModel.GetVipStringValue());
            if (additionalFields != null)
            {
                foreach (KeyValuePair<string, object> pair in additionalFields)
                {
                    dict[pair.Key] = pair.Value;
                }
            }

            if (ts > 0)
            {
                dict.Add("server_time", ts);
            }

            _fluentSendWaiter = _fluentSender.Send(dict, true);
            yield return _fluentSendWaiter.WaitByRoutine();
            CollectionPool<Dictionary<string, object>, KeyValuePair<string, object>>.Release(dict);
        }

        // PORTED_RVA: 0x5774500
        private bool CheckForFluentParametersInited()
        {
            return _fluentSender != null
                && !string.IsNullOrEmpty(_manager.GameSessionManager.UidSocket)
                && AppsFlyerInitializer.AppsFlyerInstance != null
                && !string.IsNullOrEmpty(_devToDevDeviceId);
        }

        // PORTED_RVA: 0x5774640
        public void BattleStatisticEvent(int dataPing, float packetLoss, long interpolationTime, int forcedCluster, string cluster)
        {
            string id = _manager == null || _manager.GameSessionManager.UidSocket == null
                ? ""
                : _manager.GameSessionManager.UidSocket;
            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "category", "net_stats_2" },
                { "ping", dataPing },
                { "packet_loss", packetLoss },
                { "it", interpolationTime },
                { "cluster", cluster },
                { "forced", forcedCluster },
                { "id", id }
            };
            Dictionary<string, string> postParams = new Dictionary<string, string>
            {
                { "json", JSON.ToJSON(payload) }
            };
            if (_manager != null)
            {
                _manager.RequestManager.SendPostRequest(0f, _performanceUrl, "", postParams, null, null, false);
            }
        }

        // PORTED_RVA: 0x577133c
        public void DisconnectEvent()
        {
            string id = _manager == null || _manager.GameSessionManager.UidSocket == null
                ? ""
                : _manager.GameSessionManager.UidSocket;
            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "category", "disconnect" },
                { "id", id }
            };
            Dictionary<string, string> postParams = new Dictionary<string, string>
            {
                { "json", JSON.ToJSON(payload) }
            };
            if (_manager != null)
            {
                _manager.RequestManager.SendPostRequest(0f, _performanceUrl, "", postParams, null, null, false);
            }
        }

        // PORTED_RVA: 0x5771e50
        public void EnqueueDevToDevEvent(string category, string action, string label, int value, string subLabel = "", IDictionary<string, object> additionalFields = null)
        {
            EnqueueDevToDevEvent(category, action, label, value, 0L, subLabel, additionalFields);
        }

        // PORTED_RVA: 0x5774aec
        private void EnqueueDevToDevEvent(string category, string action, string label, int value, long ts, string subLabel = "", IDictionary<string, object> additionalFields = null)
        {
            SendDevToDevEvent(category, action, label, value, ts, subLabel, additionalFields ?? global::Extensions.EmptyRaw.Default);
        }

        // PORTED_RVA: 0x5774bd0
        // PORTED_RVA: 0x5781ec0
        // PORTED_RVA: 0x578240c
        private async void SendDevToDevEvent(string category, string action, string label, int value, long ts, string subLabel = "", IDictionary<string, object> additionalFields = null)
        {
            additionalFields ??= global::Extensions.EmptyRaw.Default;
            await _initAwaiter;
            string level = (_manager.Player.Resources.Get<IExperienceResource>("experience").CurrentLevelIndex + 1).ToString();
            string vipStringValue = _manager.Player.VipModel.GetVipStringValue();
            FillTestTestAnalyticTracks(category, action, label, value, subLabel, additionalFields, level, vipStringValue);
            DTDCustomEventParameters customEventParams = BuildDevToDevParams(action, label, value, ts, subLabel, additionalFields, vipStringValue);
            SendDTDCustomEvent(category, customEventParams);
        }

        // PORTED_RVA: 0x5774d0c
        private void SendDTDCustomEvent(string category, DTDCustomEventParameters customEventParams)
        {
            // DISABLED_SCOPE: DevToDev remote analytics SDK skipped in standalone offline macOS build
        }

        // PORTED_RVA: 0x5774d1c
        public void SendPlayerInventory()
        {
            string[] inventoryForSend = _manager.Player.InventoryDB.GetJSONStrings(10);
            _manager.StartCoroutine(PagedSendPlayerInventory(inventoryForSend));
        }

        // PORTED_RVA: 0x5774dfc
        // PORTED_RVA: 0x5774e84
        // PORTED_RVA: 0x5781ca0
        // PORTED_RVA: 0x5781ca4
        // PORTED_RVA: 0x5781e78
        // PORTED_RVA: 0x5781e80
        // PORTED_RVA: 0x5781eb8
        private IEnumerator PagedSendPlayerInventory(string[] inventoryForSend)
        {
            foreach (string inventory in inventoryForSend)
            {
                Dictionary<string, object> fields = new Dictionary<string, object>
                {
                    { "inventories", inventory }
                };
                SendFluentEvent("inventories", string.Empty, string.Empty, 1, string.Empty, fields);
                yield return new WaitForSeconds(1f);
            }
        }

        // PORTED_RVA: 0x5774eac
        public void SendInitEvents()
        {
            foreach (InitAnalyticsDescription description in _manager.References.InitAnalytics.Values)
            {
                if (!description.SendManual)
                {
                    SendInitEventAsync(description);
                }
            }
        }

        // PORTED_RVA: 0x5775020
        // PORTED_RVA: 0x577e8ac
        // PORTED_RVA: 0x577ea30
        // PORTED_RVA: 0x577ea38
        // PORTED_RVA: 0x5782418
        // PORTED_RVA: 0x5782d4c
        public async void SendInitEventAsync(InitAnalyticsDescription analyticsDescription)
        {
            if (!analyticsDescription.SendToFluent && !analyticsDescription.SendToDevToDev)
            {
                return;
            }

            (string id, object value)[] results = await analyticsDescription.EventParameters
                .Select(initParameter => initParameter.Value.GetAsync(_manager))
                .WhenAll();

            Dictionary<string, object> fields = results.ToDictionary(
                parameterResult => parameterResult.id,
                parameterResult => parameterResult.value);

            foreach (IInitAnalyticsMultipleParametersDescription multipleParameter in analyticsDescription.MultipleParameters)
            {
                multipleParameter.AppendFields(_manager, fields);
            }

            if (analyticsDescription.SendToDevToDev)
            {
                SendDevToDevEvent(analyticsDescription.Category, string.Empty, string.Empty, 1, 0L, string.Empty, fields);
            }

            if (analyticsDescription.SendToFluent)
            {
                SendFluentEvent(analyticsDescription.Category, string.Empty, string.Empty, 1, 0L, string.Empty, fields);
            }
        }

        // PORTED_RVA: 0x57750e0
        public void SendRaidStart(LocationModel location)
        {
            RaidStartAnalyticsDescription raidStart = _manager.References.Analytics.RaidStart;
            if (RaidStartAnalyticsTrack.IsSupportedLocation(raidStart, location.Description.Id))
            {
                Dictionary<string, object> fields = RaidStartAnalyticsTrack.BuildFields(raidStart, location);
                if (fields != null)
                {
                    CustomTrack(
                        raidStart.SendToFluent,
                        raidStart.SendToDevToDev,
                        raidStart.Category,
                        string.Empty,
                        string.Empty,
                        1,
                        string.Empty,
                        fields);
                }
            }
        }

        // PORTED_RVA: 0x57763bc
        public DTDCustomEventParameters BuildDevToDevParams(string action, string label, int value, long ts, string subLabel, IDictionary<string, object> additionalFields, string vipStringValue)
        {
            DTDCustomEventParameters customEventParams = new DTDCustomEventParameters();
            customEventParams.Add("action", action);
            customEventParams.Add("label", label);
            customEventParams.Add("value", (long)value);
            customEventParams.Add("sub_label", subLabel);
            if (ts > 0)
            {
                customEventParams.Add("server_time", ts);
            }

            customEventParams.Add("lvl", (long)(_manager.Player.Resources.Get<IExperienceResource>("experience").CurrentLevelIndex + 1));
            customEventParams.Add("vip", vipStringValue);
            if (additionalFields.Count > 0)
            {
                foreach (KeyValuePair<string, object> pair in additionalFields)
                {
                    AddCustomEventParams(customEventParams, pair.Key, pair.Value);
                }
            }

            return customEventParams;
        }

        // PORTED_RVA: 0x57769cc
        private static void AddCustomEventParams(DTDCustomEventParameters customEventParams, string key, object value)
        {
            switch (value)
            {
                case string stringValue:
                    customEventParams.Add(key, stringValue);
                    break;
                case int intValue:
                    customEventParams.Add(key, (long)intValue);
                    break;
                case long longValue:
                    customEventParams.Add(key, longValue);
                    break;
                case float floatValue:
                    customEventParams.Add(key, (double)floatValue);
                    break;
                case double doubleValue:
                    customEventParams.Add(key, doubleValue);
                    break;
                case bool boolValue:
                    customEventParams.Add(key, boolValue);
                    break;
                default:
                    if (value != null)
                    {
                        customEventParams.Add(key, value.ToString());
                    }
                    break;
            }
        }

        // PORTED_RVA: 0x5776b10
        [Conditional("LDOE_DEVELOP")]
        private void FillTestTestAnalyticTracks(string category, string action, string label, int value, string subLabel, IDictionary<string, object> additionalFields, string level, string vipStringValue)
        {
        }

        // PORTED_RVA: 0x5776b14
        public void SendSegment(string campaign, string adgroup, string source)
        {
            Dictionary<DTDReferralProperty, string> referrer = new Dictionary<DTDReferralProperty, string>
            {
                { DTDReferralProperty.Source, source },
                { DTDReferralProperty.Campaign, campaign },
                { DTDReferralProperty.Content, adgroup }
            };
            DTDAnalytics.Referrer(referrer);
        }

        // PORTED_RVA: 0x5776bf4
        public void SendPayingConversionEvent()
        {
            Dictionary<string, string> eventValues = new Dictionary<string, string>
            {
                { "amount", "1" }
            };
            SendAppsflyerEvent("paying_conversion", eventValues);
        }

        // PORTED_RVA: 0x5776ccc
        public void SendSpecialOfferEvent(string transactionId)
        {
            SendFluentEvent("special_offer", "give", transactionId, 1);
            EnqueueDevToDevEvent("special_offer", "give", transactionId, 1);
        }

        // PORTED_RVA: 0x5776d98
        public void SendTraderBuy(string itemId, int itemAmount, string recipeId)
        {
            EnqueueDevToDevEvent("trader", "trader_exchange", itemId, itemAmount, recipeId);
            SendFluentEvent("trader", "trader_exchange", itemId, itemAmount, recipeId);
        }

        // PORTED_RVA: 0x5776e58
        public void SendJanitorTrader(string category, string action, string itemId, int itemAmount, string recipeId)
        {
            EnqueueDevToDevEvent(category, action, itemId, itemAmount, recipeId);
            SendFluentEvent(category, action, itemId, itemAmount, recipeId);
        }

        // PORTED_RVA: 0x5776ed0
        public void SendStartPvp()
        {
            EnqueueDevToDevEvent("pvp", "start", "", 1);
        }

        // PORTED_RVA: 0x5776f6c
        public void SendPvpRaid(double amount)
        {
            EnqueueDevToDevEvent("pvp", "raid", "", (int)Math.Round(amount));
        }

        // PORTED_RVA: 0x57770b4
        public static void TrackClientError(string messageName, string message)
        {
        }

        // PORTED_RVA: 0x57770b8
        public void SendRateUsStars(int count)
        {
            EnqueueDevToDevEvent("rating", "stars", "", count);
            SendFluentEvent("rating", "stars", "", count);
        }

        // PORTED_RVA: 0x5777184
        public void SendRateDiscord(int count, string discordLabel)
        {
            EnqueueDevToDevEvent("rating", "stars", discordLabel, count);
        }

        // PORTED_RVA: 0x5777230
        public void SendRateUsQuestions(int count)
        {
            EnqueueDevToDevEvent("rating", "questions", "", count);
            SendFluentEvent("rating", "questions", "", count);
        }

        // PORTED_RVA: 0x57772fc
        public void OpenGoToWindow(string locationId)
        {
            if (!string.IsNullOrEmpty(locationId) && IsFirstEventOccur("first_time_click_" + locationId))
            {
                SendFluentEvent("first_time_event", "click", locationId, 1);
                EnqueueDevToDevEvent("first_time_event", "click", locationId, 1);
            }
        }

        // PORTED_RVA: 0x5777400
        public void OpenCraftDialogWindow()
        {
            if (IsFirstEventOccur("blueprints_dialog_show"))
            {
                SendFluentEvent("first_time_event", "click", "blueprints", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "blueprints", 1);
            }
        }

        // PORTED_RVA: 0x57774f4
        public void InventaryButtonClick()
        {
            if (IsFirstEventOccur("inventory_dialog_show"))
            {
                SendFluentEvent("first_time_event", "click", "inventory", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "inventory", 1);
            }
        }

        // PORTED_RVA: 0x57775e8
        public void OpenBuildingWindow()
        {
            if (IsFirstEventOccur("building_dialog_show"))
            {
                SendFluentEvent("first_time_event", "click", "building", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "building", 1);
            }
        }

        // PORTED_RVA: 0x57776dc
        public void OpenShopDialogWindow()
        {
            if (IsFirstEventOccur("shop_dialog_show"))
            {
                SendFluentEvent("first_time_event", "click", "shop", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "shop", 1);
            }
        }

        // PORTED_RVA: 0x57777d0
        public void OpenPerksDialogWindow()
        {
            if (IsFirstEventOccur("perks_dialog_show"))
            {
                SendFluentEvent("first_time_event", "click", "perks", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "perks", 1);
            }
        }

        // PORTED_RVA: 0x57778c4
        public void OpenCustomizationDialogWindow()
        {
            if (IsFirstEventOccur("changename/customization"))
            {
                SendFluentEvent("first_time_event", "click", "changename/customization", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "changename/customization", 1);
            }
        }

        // PORTED_RVA: 0x57779a4
        public void BuildNewBaseButtonClick()
        {
            if (IsFirstEventOccur("build_new_base_click"))
            {
                SendFluentEvent("first_time_event", "click", "build_new_base", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "build_new_base", 1);
            }
        }

        // PORTED_RVA: 0x5777a98
        public void AmbushButtonClick()
        {
            if (IsFirstEventOccur("ambush_click"))
            {
                SendFluentEvent("first_time_event", "click", "ambush", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "ambush", 1);
            }
        }

        // PORTED_RVA: 0x5777b8c
        public void BuildingBuildFoundation(StructureView structureView, PaymentResult paymentResult)
        {
            if (IsFirstEventOccur("build_foundation"))
            {
                SendFluentEvent("first_time_event", "click", "build", 1, "floor");
                EnqueueDevToDevEvent("first_time_event", "click", "build", 1, "floor");
            }

            SendBuildEvent(structureView, paymentResult.Source);
        }

        // PORTED_RVA: 0x5777f78
        public void BuildingBuildWall(StructureView structureView, PaymentResult paymentResult)
        {
            if (IsFirstEventOccur("build_foundation"))
            {
                SendFluentEvent("first_time_event", "click", "build", 1, "wall");
                EnqueueDevToDevEvent("first_time_event", "click", "build", 1, "wall");
            }

            SendBuildEvent(structureView, paymentResult.Source);
        }

        // PORTED_RVA: 0x57780b4
        public void BuildingPlaceFurniture(StructureView structureView)
        {
            if (IsFirstEventOccur("place_furniture"))
            {
                SendFluentEvent("first_time_event", "click", "place_furniture", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "place_furniture", 1);
            }

            SendBuildEvent(structureView);
        }

        // PORTED_RVA: 0x57781ac
        public void BuildingBuildWallDecor(StructureView structureView)
        {
            SendBuildEvent(structureView);
        }

        // PORTED_RVA: 0x57781b4
        public void BuildingBuildPipe(StructureView structureView)
        {
            SendBuildEvent(structureView);
        }

        // PORTED_RVA: 0x5777cc8
        private void SendBuildEvent(StructureView structureView, PaymentSource paymentSource = PaymentSource.None)
        {
            if (structureView.SendCustomBuildAnalytics)
            {
                structureView.CustomBuildAnalyticsReward.Award(_manager.Player, _manager.EntityContext.Arguments);
                return;
            }

            string category = _manager.LocationsManager.Current?.BuilderModel.Description.AnalyticsCategoryForBuild ?? "builder";
            string action = structureView.StructureType == StructureType.Foundation || structureView.StructureType == StructureType.Wall
                ? "build"
                : "place_furniture";
            string subLabel = paymentSource switch
            {
                PaymentSource.Stacks => "craft",
                PaymentSource.BuildingItem => "inventory",
                _ => string.Empty
            };
            SendFluentEvent(category, action, structureView.Id, 1, subLabel);
            EnqueueDevToDevEvent(category, action, structureView.Id, 1, subLabel);
        }

        // PORTED_RVA: 0x57781bc
        public void BuildingUpdradeBuilding(string oldBuildingName, string newBuildingId)
        {
            if (IsFirstEventOccur("upgrade_building _" + oldBuildingName))
            {
                SendFluentEvent("first_time_event", "click", "upgrade_building", 1, oldBuildingName);
                EnqueueDevToDevEvent("first_time_event", "click", "upgrade_building", 1, oldBuildingName);
            }

            SendUpgradeEvent(newBuildingId);
        }

        // PORTED_RVA: 0x57782c4
        private void SendUpgradeEvent(string newBuildingId)
        {
            string category = _manager.LocationsManager.Current?.BuilderModel.Description.AnalyticsCategoryForUpgrade ?? "furniture_upgrade";
            SendFluentEvent(category, "upgrade_build", newBuildingId, 1);
            EnqueueDevToDevEvent(category, "upgrade_build", newBuildingId, 1);
        }

        // PORTED_RVA: 0x5778438
        public void PickUpBuilding(string buildingId)
        {
            SendFluentEvent("builder", "remove_building", buildingId, 1);
            EnqueueDevToDevEvent("builder", "remove_building", buildingId, 1);
        }

        // PORTED_RVA: 0x5778510
        public void DestroyBuilding(string buildingId, bool isDestroyedByEnemy)
        {
            LocationModel current = _manager.LocationsManager.Current;
            if (current == null)
            {
                return;
            }

            BuilderDescription description = current.BuilderModel.Description;
            if (description != null && description.SendDestroyBuildingAnalytics)
            {
                string subLabel = isDestroyedByEnemy ? "destroyed" : "player";
                SendFluentEvent(description.AnalyticsCategoryForBuild, "destroy", buildingId, 1, subLabel);
                EnqueueDevToDevEvent(description.AnalyticsCategoryForBuild, "destroy", buildingId, 1, subLabel);
            }
        }

        // PORTED_RVA: 0x577868c
        public void SiegeBuilding(string buildingId, string toolId, LocationModel location)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "sublabel_2", buildingId },
                { "sublabel_3", location.LifecycleId }
            };
            SendFluentEvent(location.Description.DefaultSiegeMode, "use_tools", toolId, 1, location.Id, fields);
            EnqueueDevToDevEvent(location.Description.DefaultSiegeMode, "use_tools", toolId, 1, location.Id, fields);
        }

        // PORTED_RVA: 0x57787f8
        public void LearnBlueprint(string blueprintName)
        {
            if (IsFirstEventOccur("learn_blueprint_" + blueprintName))
            {
                SendFluentEvent("first_time_event", "learn", "blueprint", 1, blueprintName);
                EnqueueDevToDevEvent("first_time_event", "learn", "blueprint", 1, blueprintName);
            }
        }

        // PORTED_RVA: 0x57788ec
        public void CraftCreateItem(string blueprintName)
        {
            if (IsFirstEventOccur("craft_blueprint_" + blueprintName))
            {
                SendFluentEvent("first_time_event", "craft", "blueprint", 1, blueprintName);
                EnqueueDevToDevEvent("first_time_event", "craft", "blueprint", 1, blueprintName);
            }

            SendFluentEvent("craft", "craft", "blueprint", 1, blueprintName);
            EnqueueDevToDevEvent("craft", "craft", "blueprint", 1, blueprintName);
        }

        // PORTED_RVA: 0x5778a28
        public void PlayerDeath(string location, string causeOfDeath, string deathSourceAvatarId = "")
        {
            string locationAlias = GetLocationAlias(location);
            if (IsFirstEventOccur("player_death"))
            {
                SendFluentEvent("first_time_event", "death", locationAlias, 1, causeOfDeath);
                EnqueueDevToDevEvent("first_time_event", "death", locationAlias, 1, causeOfDeath);
            }

            string pointOfInterest = GetIdPointOfInterest();
            Dictionary<string, object> d2dFields = new Dictionary<string, object>
            {
                { "sublabel_2", deathSourceAvatarId ?? "" }
            };
            Dictionary<string, object> fluentFields = new Dictionary<string, object>(d2dFields);
            fluentFields.Add("value_1", Math.Round(_manager.Player.Character.Position.x, 2).ToString(CultureInfo.InvariantCulture));
            fluentFields.Add("value_2", Math.Round(_manager.Player.Character.Position.z, 2).ToString(CultureInfo.InvariantCulture));
            int newbieBuffLevel = _manager.Player.NewPlayerBuff.LevelAtLastDeath;
            SendFluentEvent("hero_death", causeOfDeath, locationAlias, newbieBuffLevel, pointOfInterest, fluentFields);
            EnqueueDevToDevEvent("hero_death", causeOfDeath, locationAlias, newbieBuffLevel, pointOfInterest, d2dFields);
        }

        // PORTED_RVA: 0x5778ff4
        public void NewbieArmorBuffLevelChanged(int level, bool gainedLevel)
        {
            string locationId = _manager.LocationsManager.Current?.Id ?? "";
            string locationAlias = GetLocationAlias(locationId);
            string action = gainedLevel ? "level_get" : "level_loose";
            CustomTrack(true, true, "newbie_armor_buff", action, locationAlias, level);
        }

        // PORTED_RVA: 0x5778e48
        private string GetIdPointOfInterest()
        {
            if (_manager.GameSceneManager.CurrentScene.SceneController is BattleController battleController)
            {
                ICollection<string> intersected = battleController.LocationController.PointsOfInterestsController.AlreadyIntersectedPointsOfInterests;
                if (intersected.Count > 0)
                {
                    return intersected.First();
                }

                if (battleController.LocationController.LocationModel.ActiveMajorMinorPointsOfInterests.Count > 0)
                {
                    return NullPointOfInterestId;
                }
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x57790f4
        public string GetPointOfInterestId(LocationObjectModel locationObject)
        {
            if (locationObject == null)
            {
                return string.Empty;
            }

            if (!string.IsNullOrEmpty(locationObject.PointOfInterestId))
            {
                return locationObject.PointOfInterestId;
            }

            if (_manager.GameSceneManager.CurrentScene.SceneController is BattleController battleController)
            {
                MajorMinorPointOfInterestDescription description = battleController.LocationController.PointsOfInterestsController.GetPointOfInterestId(locationObject.Position);
                if (description != null && description.Id != null)
                {
                    return description.Id;
                }
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x57791f4
        public void HomePointerClick()
        {
            if (IsFirstEventOccur("home_location_click"))
            {
                SendFluentEvent("first_time_event", "click", "home_location", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "home_location", 1);
            }
        }

        // PORTED_RVA: 0x57792e8
        public void CurrentLocationClick()
        {
            if (IsFirstEventOccur("current_location_click"))
            {
                SendFluentEvent("first_time_event", "click", "current_location", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "current_location", 1);
            }
        }

        // PORTED_RVA: 0x57793dc
        public void PerkClick(string perkId, string locationId)
        {
            SendFluentEvent("perk_use", perkId, locationId, 1);
            EnqueueDevToDevEvent("perk_use", perkId, locationId, 1);
        }

        // PORTED_RVA: 0x5779498
        public void VipWheelSpin(string subLabel, int value)
        {
            SendFluentEvent("vip", "wheel_of_fortune", "spin", value, subLabel);
            EnqueueDevToDevEvent("vip", "wheel_of_fortune", "spin", value, subLabel);
        }

        // PORTED_RVA: 0x5779568
        public void CustomizationUse(string gender)
        {
            SendFluentEvent("first_time_event", "click", "customization", 1, gender);
            EnqueueDevToDevEvent("first_time_event", "click", "customization", 1, gender);
        }

        // PORTED_RVA: 0x5779634
        public void RaderQuestsComplite()
        {
            SendFluentEvent("pvp", "quests_complete", "", 1);
            EnqueueDevToDevEvent("pvp", "quests_complete", "", 1);
        }

        // PORTED_RVA: 0x57796f4
        public void ChatClick()
        {
            if (IsFirstEventOccur("chat_click"))
            {
                SendFluentEvent("first_time_event", "click", "chat", 1);
                EnqueueDevToDevEvent("first_time_event", "click", "chat", 1);
            }
        }

        // PORTED_RVA: 0x5772768
        private bool IsFirstEventOccur(string key)
        {
            string prefKey = "analytics_" + key;
            bool hasKey = LdoePlayerPrefs.HasKey(prefKey);
            if (!hasKey)
            {
                LdoePlayerPrefs.SetInt(prefKey, 1);
            }

            return !hasKey;
        }

        // PORTED_RVA: 0x57726d4
        private string GetLocationAlias(string locationId)
        {
            return _manager.References.Analytics.GlobalMapLocationAliases.TryGetValue(locationId, out string alias)
                ? alias
                : locationId;
        }

        // PORTED_RVA: 0x57797e8
        public void AddDevToDevSender(string category, string action, string label, int amount, float rate)
        {
            string key = string.Format("{0}_{1}_{2}", category, action, label);
            if (!_devToDevSenders.TryGetValue(key, out DevToDevSender sender))
            {
                sender = new DevToDevSender(_manager, this, category, action, label, amount, rate);
                _devToDevSenders.Add(key, sender);
            }

            sender.Send();
        }

        // PORTED_RVA: 0x5779944
        private static bool IsExternalPaymentMessage(string message)
        {
            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                return false;
            }

            if (Platform.CurrentLdoePlatform == LdoePlatform.Mobile && Platform.CurrentAndroid == Platform.Android.RuStore)
            {
                return false;
            }

            return message.Equals("kefir_transaction");
        }

        // PORTED_RVA: 0x5779a08
        public void SendRequestTrack(string message, string action)
        {
            if (_ignoreRequests.Contains(message) || IsExternalPaymentMessage(message))
            {
                return;
            }

            Dictionary<string, object> trackParams = _technicalTracksSender.BuildTrackParams(message, action, string.Empty);
            _technicalTracksSender.SendTrack("request", trackParams);
        }

        // PORTED_RVA: 0x5779bdc
        public void SendRequestTrackResult(string message, string action, string result)
        {
            if (_ignoreRequests.Contains(message) || IsExternalPaymentMessage(message))
            {
                return;
            }

            Dictionary<string, object> trackParams = _technicalTracksSender.BuildTrackParams(message, action, result);
            _technicalTracksSender.SendTrack("request", trackParams);
        }

        // PORTED_RVA: 0x5779da0
        public void SendHttpTrack(string message, string action)
        {
            Dictionary<string, object> trackParams = _technicalTracksSender.BuildTrackParams(action, message, string.Empty);
            _technicalTracksSender.SendTrack("http", trackParams);
        }

        // PORTED_RVA: 0x5779f04
        public void SendHttpTrackResult(string message, string action, string result)
        {
            Dictionary<string, object> trackParams = _technicalTracksSender.BuildTrackParams(message, action, result);
            _technicalTracksSender.SendTrack("http", trackParams);
        }

        // PORTED_RVA: 0x577a058
        public void SendTechnicalTrack(string category, string action, string label, double value = 1d, string subLabel = "")
        {
            Dictionary<string, object> trackParams = _technicalTracksSender.BuildTrackParams(action, label);
            _technicalTracksSender.SendTrack(category, trackParams);
        }

        // PORTED_RVA: 0x577a1ac
        public void SendTrack(string prefix, string message, string action)
        {
            EnqueueDevToDevEvent(prefix, message, action, 1);
        }

        // PORTED_RVA: 0x577a234
        public void SendTrackResult(string prefix, string message, string action, string result)
        {
            EnqueueDevToDevEvent(prefix, message, action, 1, result);
        }

        // PORTED_RVA: 0x577a25c
        public void SendMultiplayerBattleEnter(string idBattle)
        {
            SendFluentEvent("multiplayer", "coming", idBattle, 1);
            EnqueueDevToDevEvent("multiplayer", "coming", idBattle, 1);
        }

        // PORTED_RVA: 0x577a334
        public void WeaponModeleCollectionComplite(string collectionId)
        {
            EnqueueDevToDevEvent("recipes", "finish", collectionId, 1);
        }

        // PORTED_RVA: 0x577a3dc
        public void SendWindowClick(string category)
        {
            EnqueueDevToDevEvent(category, "click_window", string.Empty, 0);
        }

        // PORTED_RVA: 0x577a478
        public void SendApplicationPause(int time)
        {
            EnqueueDevToDevEvent("app", "pause", "", time);
        }

        // PORTED_RVA: 0x577a520
        public void SendCloseConnection(string reason, int time)
        {
            EnqueueDevToDevEvent("app", "restart", reason, time);
        }

        // PORTED_RVA: 0x577a5cc
        public void SendServerCommandError(string type, string locationId)
        {
            SendTechnicalTrack("server_command", type, locationId);
        }

        // PORTED_RVA: 0x577a638
        public void SpendGoldEvent(long ts, string currency, string reason, string itemId, int amount, string rewardAmount = "")
        {
            SendFluentEvent(currency, reason, itemId, amount, ts, rewardAmount);
            EnqueueDevToDevEvent(currency, reason, itemId, amount, ts, rewardAmount);
        }

        // PORTED_RVA: 0x577a6c0
        public void SendChallengeComplete(int playerPlace, int playerPoints, string challengeId, string variantId)
        {
            string label = challengeId + "#" + variantId;
            EnqueueDevToDevEvent("season_8", "challenge", label, playerPoints, playerPlace.ToString());
        }

        // PORTED_RVA: 0x577a7a0
        public void AmazonPrimeGetReward(string offerId)
        {
            EnqueueDevToDevEvent("amazon_prime", "get", offerId, 1);
        }

        // PORTED_RVA: 0x577a848
        public void RfmSegmentChanged(string segmentId, double r, double f, double m, double firstLaunchTs)
        {
            double diff = _manager.TsNow.Now - firstLaunchTs;
            int days = diff > 0.0 ? (int)(diff / 86400.0) : 0;
            EnqueueDevToDevEvent("rfm", "segment", segmentId, 1, string.Format("{0:0.00}_{1:0.00}_{2:0.00}_{3}", r, f, m, days));
            SendFluentEvent("rfm", "segment", segmentId, 1, string.Format("{0:0.00}_{1:0.00}_{2:0.00}_{3}", r, f, m, days));
        }

        // PORTED_RVA: 0x577acb0
        public void Set60Fps(string highFpsState, int deviceLevel)
        {
            SendFluentEvent("fps", highFpsState, "60fps", deviceLevel);
            EnqueueDevToDevEvent("fps", highFpsState, "60fps", deviceLevel);
        }

        // PORTED_RVA: 0x577ad80
        public void WorkbenchResultTooked(string category, string action, string workBenchId, string resultResourceId, int amount)
        {
            SendFluentEvent(category, action, workBenchId, amount, resultResourceId);
            EnqueueDevToDevEvent(category, action, workBenchId, amount, resultResourceId);
        }

        // PORTED_RVA: 0x577adfc
        public void SendMidSeasonPremiumBoughtTrack(int premiumType, Dictionary<string, int> data)
        {
            _midSeasonAnalyticsSender.ProcessPremium(premiumType.ToString(), data);
        }

        // PORTED_RVA: 0x577ae44
        public void CustomBattlerAnalytics(string action, string label, string sublabel, int value, IDictionary<string, object> battlerSlots)
        {
            SendAnalyticsWithAdditionalFields("battler", action, label, sublabel, value, battlerSlots);
        }

        // PORTED_RVA: 0x577af4c
        public void CustomRemoveSyncStackAnalytics(string stackId, int removeAmount, string sourceSection, string sourceId)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "section", sourceSection }
            };
            if (!string.IsNullOrEmpty(sourceId))
            {
                fields.Add("source", sourceId);
            }

            SendAnalyticsWithAdditionalFields("new_base_sync", "inventory_stack", "removed", stackId, removeAmount, fields);
        }

        // PORTED_RVA: 0x577aecc
        public void SendAnalyticsWithAdditionalFields(string category, string action, string label, string sublabel, int value, IDictionary<string, object> additionalFields)
        {
            SendFluentEvent(category, action, label, value, sublabel, additionalFields);
            EnqueueDevToDevEvent(category, action, label, value, sublabel, additionalFields);
        }

        // PORTED_RVA: 0x577b0b8
        public void SendImpressionSuccessEvent(ImpressionAnalyticsEventData impressionData)
        {
            SendImpressionEventToAppsflyer(impressionData);
            FirebaseAnalyticsManager.SendImpressionEvent(impressionData);
        }

        // PORTED_RVA: 0x577b13c
        private static void SendImpressionEventToAppsflyer(ImpressionAnalyticsEventData impressionData)
        {
            Dictionary<string, string> additionalParameters = new Dictionary<string, string>
            {
                { "placement", impressionData.Placement }
            };
            AFAdRevenueData adRevenueData = new AFAdRevenueData(
                impressionData.AdNetwork,
                impressionData.NetworkType,
                impressionData.RevenueCurrency,
                impressionData.Revenue);
            AppsFlyer.logAdRevenue(adRevenueData, additionalParameters);
        }

        // PORTED_RVA: 0x577b278
        public void SendSkinsUse(string category, string skinId, string rarity)
        {
            SendFluentEvent("skins_use", category, skinId, 1, rarity);
            EnqueueDevToDevEvent("skins_use", category, skinId, 1, rarity);
        }

        // PORTED_RVA: 0x577b328
        public void SendTrophyRoadChapterComplete(string chapterId)
        {
            if (_manager.References.AppsFlyerRules.IsTrophyRoadChapterIdDesired(chapterId))
            {
                SendAppsflyerEvent(chapterId + "_complete");
            }
        }

        // PORTED_RVA: 0x577b3c0
        public void SendTrophyRoadQuestComplete(string questId)
        {
            if (_manager.References.AppsFlyerRules.IsTrophyRoadQuestIdValid(questId))
            {
                SendAppsflyerEvent(questId + "_complete");
            }
        }

        // PORTED_RVA: 0x577b458
        public void SendTrophyRoadTaskComplete(string questId, string taskId)
        {
            if (_manager.References.AppsFlyerRules.IsTrophyRoadQuestTaskIdsValid(questId, taskId))
            {
                SendAppsflyerEvent(questId + "_complete");
            }
        }

        // PORTED_RVA: 0x577b504
        public void SendTrophyRoadClaimReward(string questId, bool isFree)
        {
            CustomTrack(true, true, "trophy_road", "claim", questId, isFree ? 0 : 1);
        }

        // PORTED_RVA: 0x577b5b8
        public void SendTrophyRoadWindowOpen(string windowId)
        {
            SendFluentEvent("trophy_road", "window_open", windowId, 1);
            EnqueueDevToDevEvent("trophy_road", "window_open", windowId, 1);
        }

        // PORTED_RVA: 0x577b690
        public void SendNewBaseClaimReward(string questId, bool isFree)
        {
            CustomTrack(true, true, "new_base_tr", "claim", questId, isFree ? 0 : 1);
        }

        // PORTED_RVA: 0x577b744
        public void SendNewBaseWindowOpen(string windowId)
        {
            SendFluentEvent("new_base_tr", "window_open", windowId, 1);
            EnqueueDevToDevEvent("new_base_tr", "window_open", windowId, 1);
        }

        // PORTED_RVA: 0x577b81c
        public void SendBossSystemEncounterComplete(string category, bool viaAutoPassing, string questId, string locationId, double? additionalResourceAmount = null, int defaultValue = 1)
        {
            int value = (int)(additionalResourceAmount ?? defaultValue);
            string action = viaAutoPassing ? "encounter_auto_complete" : "encounter_complete";
            CustomTrack(true, true, category, action, questId, value, locationId);
        }

        // PORTED_RVA: 0x577b920
        public void SendBossSystemBossAccessUnlock(string category, string questId, string locationId, EncountersStageModel.BossAccessUnlockMethod method)
        {
            int value = method switch
            {
                EncountersStageModel.BossAccessUnlockMethod.CompleteEncounter => 0,
                EncountersStageModel.BossAccessUnlockMethod.Force => 1,
                _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
            };
            SendFluentEvent(category, "boss_open", questId, value, locationId);
            EnqueueDevToDevEvent(category, "boss_open", questId, value, locationId);
        }

        // PORTED_RVA: 0x577ba48
        public void SendBossSystemBossKill(string category, string questId, string locationId, double? additionalResourceAmount = null, int defaultValue = 1)
        {
            int value = (int)(additionalResourceAmount ?? defaultValue);
            CustomTrack(true, true, category, "boss_encounter_complete", questId, value, locationId);
        }

        // PORTED_RVA: 0x577bb2c
        // PORTED_RVA: 0x5780a58
        // PORTED_RVA: 0x5780fe8
        public async void MarkReloadProgress()
        {
            if (await _initAwaiter)
            {
                DTDAnalytics.SetUserId(_manager.GameSessionManager.UidSocket);
                DTDUserCard.Set("name", _manager.Player.Name);
                DTDAnalytics.SetCurrentLevel(GetPlayerCurrentLevel(_manager.Player));
                AppsFlyer.setCustomerUserId(_manager.GameSessionManager.UidSocket);
                SendFluentEvent("progress", "recovery", string.Empty, 1);
                EnqueueDevToDevEvent("progress", "recovery", string.Empty, 1);
            }
        }

        // PORTED_RVA: 0x577bbd4
        public void SendUseEquipWardrobe(IDurabilityInventoryStack movedStack, string action)
        {
            int durabilityPercent = (int)(movedStack.Durability * 100f / movedStack.GetMaximumDurability());
            string id = movedStack.Id;
            SendFluentEvent("builder", "use_equip_wardrobe", action, durabilityPercent, id);
            EnqueueDevToDevEvent("builder", "use_equip_wardrobe", action, durabilityPercent, id);
        }

        // PORTED_RVA: 0x577be14
        public void SendUseWeaponWardrobe(IDurabilityInventoryStack movedStack, string action)
        {
            int durabilityPercent = (int)(movedStack.Durability * 100f / movedStack.GetMaximumDurability());
            string id = movedStack.Id;
            SendFluentEvent("builder", "use_weapon_wardrobe", action, durabilityPercent, id);
            EnqueueDevToDevEvent("builder", "use_weapon_wardrobe", action, durabilityPercent, id);
        }

        // PORTED_RVA: 0x577c054
        public void SendGasolineUseOnRide(string transportId, string locationId, int fuelPrice)
        {
            SendFluentEvent("gasoline", transportId, locationId, fuelPrice);
            EnqueueDevToDevEvent("gasoline", transportId, locationId, fuelPrice);
        }

        // PORTED_RVA: 0x577c11c
        public void SendGasolineUseOnFurniture(string furnitureId, int fuelPrice)
        {
            SendFluentEvent("gasoline", "furniture", furnitureId, fuelPrice);
            EnqueueDevToDevEvent("gasoline", "furniture", furnitureId, fuelPrice);
        }

        // PORTED_RVA: 0x577c1f8
        public void SendGasolineUseOnCraft(string recipeId, int fuelPrice)
        {
            SendFluentEvent("gasoline", "craft", recipeId, fuelPrice);
            EnqueueDevToDevEvent("gasoline", "craft", recipeId, fuelPrice);
        }

        // PORTED_RVA: 0x577c2d4
        public void SendGasolineUseOnCollection(string collectionId, int fuelPrice)
        {
            SendFluentEvent("gasoline", "collection", collectionId, fuelPrice);
            EnqueueDevToDevEvent("gasoline", "collection", collectionId, fuelPrice);
        }

        // PORTED_RVA: 0x577c3b0
        public void SendGasolineUseOnMechanic(int fuelPrice)
        {
            SendFluentEvent("gasoline", "mechanic", "", fuelPrice);
            EnqueueDevToDevEvent("gasoline", "mechanic", "", fuelPrice);
        }

        // PORTED_RVA: 0x577c488
        public void SendGasBottleUseOnFurniture(string furnitureId, string fuelId, int fuelPrice)
        {
            SendFluentEvent("gas_bottle_use", "furniture", furnitureId, fuelPrice, fuelId);
            EnqueueDevToDevEvent("gas_bottle_use", "furniture", furnitureId, fuelPrice, fuelId);
        }

        // PORTED_RVA: 0x577c550
        public void SendWeatherZombieReroll(string contractId)
        {
            SendFluentEvent("weather_zombie", "contracts", "reroll", 1, contractId);
            EnqueueDevToDevEvent("weather_zombie", "contracts", "reroll", 1, contractId);
        }

        // PORTED_RVA: 0x577c628
        public void SendWeatherZombieAddTry(string contractId)
        {
            SendFluentEvent("weather_zombie", "contracts", "add_try", 1, contractId);
            EnqueueDevToDevEvent("weather_zombie", "contracts", "add_try", 1, contractId);
        }

        // PORTED_RVA: 0x577c700
        public void SendWeatherZombieClaimReward(string contractId, bool hasPremium, bool hasCorrectWeapon)
        {
            int value = hasPremium
                ? (hasCorrectWeapon ? 3 : 2)
                : (hasCorrectWeapon ? 1 : 0);
            SendFluentEvent("weather_zombie", "contracts", "claim_reward", value, contractId);
            EnqueueDevToDevEvent("weather_zombie", "contracts", "claim_reward", value, contractId);
        }

        // PORTED_RVA: 0x577c7fc
        public void SendWeatherZombieOpenChestReward(string label, string itemId, int itemAmount)
        {
            SendFluentEvent("weather_zombie", "reward", label, itemAmount, itemId);
            EnqueueDevToDevEvent("weather_zombie", "reward", label, itemAmount, itemId);
        }

        // PORTED_RVA: 0x577c8c4
        public void SendWeatherZombieWindowOpen(string windowId)
        {
            SendFluentEvent("weather_zombie", "window_open", windowId, 1);
            EnqueueDevToDevEvent("weather_zombie", "window_open", windowId, 1);
        }

        // PORTED_RVA: 0x577c99c
        public void SendTutorialPageOpen(string analyticsCategory, string analyticsAction, int page, string windowId)
        {
            SendFluentEvent(analyticsCategory, analyticsAction, "tutorial_dialog", page, windowId);
            EnqueueDevToDevEvent(analyticsCategory, analyticsAction, "tutorial_dialog", page, windowId);
        }

        // PORTED_RVA: 0x577ca50
        public void SendExtractorsTrack(string label, string extractorId, string interestPointId, int value, int extractorLevel, string locationId, string category)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "sublabel_2", extractorId ?? string.Empty },
                { "sublabel_3", interestPointId ?? string.Empty },
                { "value_2", extractorLevel }
            };
            CustomTrack(true, true, category, "extractors", label ?? string.Empty, value, locationId ?? string.Empty, fields);
        }

        // PORTED_RVA: 0x577cc30
        public void SendSwampRegionExtractorsFailTrack(string locationId, string extractorId, string interestPointId, int progressPercent)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "sublabel_2", extractorId ?? string.Empty },
                { "sublabel_3", interestPointId ?? string.Empty }
            };
            CustomTrack(true, true, "swamp_region", "extractors", "fail_work", progressPercent, locationId ?? string.Empty, fields);
        }

        // PORTED_RVA: 0x577cde4
        public void SendLocationObjectPlacementTrack(string category, string action, string objectId, string locationId, string interestPointId)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "sublabel_2", interestPointId ?? string.Empty }
            };
            CustomTrack(true, true, category, action ?? string.Empty, objectId ?? string.Empty, 1, locationId ?? string.Empty, fields);
        }

        // PORTED_RVA: 0x577cf5c
        public void SendAtvTrack(string action, string label, int value, string locationId, int atvLevel)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "value_2", atvLevel }
            };
            CustomTrack(true, true, "atv", action ?? string.Empty, label ?? string.Empty, value, locationId ?? string.Empty, fields);
        }

        // PORTED_RVA: 0x577d0d0
        public void SendManualTargetTrack(string action, CharacterModel target)
        {
            string locationId = _manager.LocationsManager.Current?.Id ?? string.Empty;
            string avatarId = target.AvatarDescription.Id;
            SendFluentEvent("target", action, locationId, 1, avatarId);
            EnqueueDevToDevEvent("target", action, locationId, 1, avatarId);
        }

        // PORTED_RVA: 0x577d1bc
        public void SendCatWorkbenchInput(string fishStackId, int catExperience, int points, Dictionary<string, object> additionalFields = null)
        {
            string subLabel = points.ToString(CultureInfo.InvariantCulture);
            SendFluentEvent("cat_workbench", "input", fishStackId, catExperience, subLabel, additionalFields);
            EnqueueDevToDevEvent("cat_workbench", "input", fishStackId, catExperience, subLabel, additionalFields);
        }

        // PORTED_RVA: 0x577d2c8
        public void SendCatWorkbenchStart(int points, int catExperience, Dictionary<string, object> additionalFields = null)
        {
            string subLabel = points.ToString(CultureInfo.InvariantCulture);
            SendFluentEvent("cat_workbench", "start", "", catExperience, subLabel, additionalFields);
            EnqueueDevToDevEvent("cat_workbench", "start", "", catExperience, subLabel, additionalFields);
        }

        // PORTED_RVA: 0x577d3e8
        public void SendCatWorkbenchTake(string itemId, int itemCount, int catExperience, Dictionary<string, object> additionalFields = null)
        {
            string subLabel = itemCount.ToString();
            SendFluentEvent("cat_workbench", "take", itemId, catExperience, subLabel, additionalFields);
            EnqueueDevToDevEvent("cat_workbench", "take", itemId, catExperience, subLabel, additionalFields);
        }

        // PORTED_RVA: 0x577d4c4
        public void SendKittenFeed(string itemId, string catBreed, int durationReduce, int catExperience, int sexId)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "sublabel_1", durationReduce },
                { "value_2", sexId }
            };
            SendFluentEvent("cat_workbench", "feed", itemId, catExperience, catBreed, fields);
            EnqueueDevToDevEvent("cat_workbench", "feed", itemId, catExperience, catBreed, fields);
        }

        // PORTED_RVA: 0x577d674
        public void SendGetKittenBox(string catBoxId, string source, int count)
        {
            SendFluentEvent("cat_workbench", "get", catBoxId, count, source);
            EnqueueDevToDevEvent("cat_workbench", "get", catBoxId, count, source);
        }

        // PORTED_RVA: 0x577d73c
        public void SendOpenKittenBox(string catBoxId, string catBreed, int catExperience, int sexId)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "value_2", sexId }
            };
            SendFluentEvent("cat_workbench", "open", catBoxId, catExperience, catBreed, fields);
            EnqueueDevToDevEvent("cat_workbench", "open", catBoxId, catExperience, catBreed, fields);
        }

        // PORTED_RVA: 0x577d8a8
        public void SendKittenGrow(string catBreed, int catExperience, Dictionary<string, object> additionalFields)
        {
            SendFluentEvent("cat_workbench", "grow", catBreed, catExperience, "", additionalFields);
            EnqueueDevToDevEvent("cat_workbench", "grow", catBreed, catExperience, "", additionalFields);
        }

        // PORTED_RVA: 0x577d990
        public void SendParentsCross(string catBreed, int catExperienceMom, Dictionary<string, object> additionalFields)
        {
            SendFluentEvent("cat_workbench", "cross_parents", catBreed, catExperienceMom, "", additionalFields);
        }

        // PORTED_RVA: 0x577da48
        public void SendKittenCross(string catBreed, int catExperience, Dictionary<string, object> additionalFields)
        {
            SendFluentEvent("cat_workbench", "cross", catBreed, catExperience, "", additionalFields);
            EnqueueDevToDevEvent("cat_workbench", "cross", catBreed, catExperience, "", additionalFields);
        }

        // PORTED_RVA: 0x577db30
        public void SendRemoveCat(string catBreed, int catExperience, Dictionary<string, object> additionalFields)
        {
            SendFluentEvent("cat_workbench", "free", catBreed, catExperience, "", additionalFields);
            EnqueueDevToDevEvent("cat_workbench", "free", catBreed, catExperience, "", additionalFields);
        }

        // PORTED_RVA: 0x577dc18
        public void SendCauldronStart(int rewardLevel)
        {
            SendFluentEvent("patrick_26_furniture", "start", "", rewardLevel);
            EnqueueDevToDevEvent("patrick_26_furniture", "start", "", rewardLevel);
        }

        // PORTED_RVA: 0x577dcf0
        public void SendCauldronInput(string stackId, int stackAmount, int addedPoints)
        {
            string subLabel = addedPoints.ToString(CultureInfo.InvariantCulture);
            SendFluentEvent("patrick_26_furniture", "input", stackId, stackAmount, subLabel);
            EnqueueDevToDevEvent("patrick_26_furniture", "input", stackId, stackAmount, subLabel);
        }

        // PORTED_RVA: 0x577ddf8
        public void SendRevival(string action, string locationId, int value = 1)
        {
            string label = string.IsNullOrEmpty(locationId) ? "" : GetLocationAlias(locationId);
            SendFluentEvent("revival", action, label, value);
            EnqueueDevToDevEvent("revival", action, label, value);
        }

        // PORTED_RVA: 0x577deec
        public void RobodogItemOnDeath(string location, string itemId, int amount)
        {
            if (!string.IsNullOrEmpty(location))
            {
                string locationAlias = GetLocationAlias(location);
                SendFluentEvent("robo_dog", "resource_input_on_hero_death", itemId, amount, locationAlias);
                EnqueueDevToDevEvent("robo_dog", "resource_input_on_hero_death", itemId, amount, locationAlias);
            }
        }

        // PORTED_RVA: 0x577dfcc
        public void RobodogEnergyAccumulatorUsed(string location, int remainingEnergy, int maxEnergy)
        {
            if (!string.IsNullOrEmpty(location))
            {
                string locationAlias = GetLocationAlias(location);
                Dictionary<string, object> fields = new Dictionary<string, object>
                {
                    { "value_2", maxEnergy }
                };
                SendFluentEvent("robo_dog", "use_accumulator", locationAlias, remainingEnergy, string.Empty, fields);
                EnqueueDevToDevEvent("robo_dog", "use_accumulator", locationAlias, remainingEnergy, string.Empty, fields);
            }
        }

        // PORTED_RVA: 0x577e158
        public void RobodogDisabled(string location)
        {
            if (!string.IsNullOrEmpty(location))
            {
                string locationAlias = GetLocationAlias(location);
                SendFluentEvent("robo_dog", "robo_dog_off", locationAlias, 1);
                EnqueueDevToDevEvent("robo_dog", "robo_dog_off", locationAlias, 1);
            }
        }

        // PORTED_RVA: 0x577e23c
        public void RobodogTakeWithYou()
        {
            SendFluentEvent("robo_dog", "take", string.Empty, 1);
            EnqueueDevToDevEvent("robo_dog", "take", string.Empty, 1);
        }

        // PORTED_RVA: 0x577e314
        public void RobodogEquipModule(string moduleId, string location)
        {
            if (!string.IsNullOrEmpty(location))
            {
                string locationAlias = GetLocationAlias(location);
                SendFluentEvent("robo_dog", "use_rd_equip", moduleId, 1, locationAlias);
                EnqueueDevToDevEvent("robo_dog", "use_rd_equip", moduleId, 1, locationAlias);
            }
        }

        // PORTED_RVA: 0x577e3e8
        public void RobodogUnequipModule(string moduleId, int value, string location)
        {
            if (!string.IsNullOrEmpty(location))
            {
                string locationAlias = GetLocationAlias(location);
                SendFluentEvent("robo_dog", "take_off_rd_equip", moduleId, value, locationAlias);
                EnqueueDevToDevEvent("robo_dog", "take_off_rd_equip", moduleId, value, locationAlias);
            }
        }

        // PORTED_RVA: 0x577e4c8
        [Conditional("LDOE_LOGS")]
        private static void CustomLog(string text, LogChannel channel = LogChannel.CONSOLE)
        {
        }

        // PORTED_RVA: 0x577e4cc
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasWritten = false;
            if (LocationsAnalyticsAggregatorModel.HasValue)
            {
                writer.WriteKeyValue("locations_analytics", LocationsAnalyticsAggregatorModel);
                hasWritten = true;
            }

            if (_radioDefenceRunStats != null && _radioDefenceRunStats.IsActive)
            {
                if (hasWritten)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue("radio_defence_run", _radioDefenceRunStats);
                hasWritten = true;
            }

            if (_locationCompleteStats != null && _locationCompleteStats.IsActive)
            {
                if (hasWritten)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue("location_complete_run", _locationCompleteStats);
            }

            writer.WriteDictionaryEnd();
        }
    }
}
