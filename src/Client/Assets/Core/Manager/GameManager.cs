using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Any.Tween;
using Assets.Core.Ecs.Engine;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.InputModule;
using Location.GeneratorController;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.PlatformDependencySystems.Gallery;
using Assets.Core.Game.Shop.Constructor;
using Assets.Core.Game.UI.ScreenScale;
using Assets.Core.Manager.AppsFlyerWrappers;
using Assets.Core.Manager.BtlConnectManager;
using Assets.Core.Manager.ConnectionInitializers;
using Assets.Core.Manager.ConnectionInitializers.ConfigLoaders;
using Assets.Core.Manager.GameLoader.GameLoadSteps;
using Assets.Core.Manager.GpgsAchievements;
using Assets.Core.Manager.GpgsGameStats;
using Assets.Core.Manager.GroupingApi;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Manager.Notifications;
using Assets.Core.Manager.Payments;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Producers;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Assets.Core.Sync.Controllers;
using Assets.Core.Sync.Utils;
using Assets.Core.UI.Common.RenderTextures;
using Client.Auth.Analytics;
using Client.Auth.KefirId;
using Client.Auth.Payments;
using Client.Auth.Session;
using Client.Auth.Storage;
using Client.Auth.Storage.UidAuth;
using Client.Manager.GameLoader.GameLoadSteps;
using Client.Models.References;
using Core.Manager.GameLoader.GameLoadSteps;
using Core.Sync.ViewDescriptions;
using Extensions;
using Framework.Core.Either;
using Framework.Legacy.Core.Value;
using Kefir.Blackboard;
using LdoeClient.Models;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using Utils;
using GameLoaderType = Assets.Core.Manager.GameLoader.GameLoader;
using GameLoopType = Assets.Core.Manager.GameLoop.GameLoop;
using PlatformInfo = Assets.Core.Any.Platform;

namespace Assets.Core.Manager
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [SerializeField]
        private ClientOptions _options;

        [Space]
        public TMP_Settings TMP_Settings;
        public IntPrivate Version;

        [Space]
        public GameSceneManager GameSceneManager;
        public SoundManager SoundManager;
        public ObjectsCacheManager CacheManager;
        public LoadingScreensManager LoadingScreensManager;
        public ModalDialogsManager ModalDialogsManager;
        public DialogsManager DialogsManager;
        public DayNightTimeManager DayNightTimeManager;
        public AppsFlyerTrackerCallbacks AppsFlyerTrackerCallbacks;
        public AppsFlyerPurchaseValidationCallbacks AppsFlyerPurchaseValidationCallbacks;
        public IosNativeCallbacks IosNativeCallbacks;

        [Space]
        public OutputController OutputController;
        public UIScreenResolutionScaler ScreenResolutionScaler;
        public InputController InputController;

        [Space]
        public ViewDescriptions ViewDescriptions;

        [SerializeField]
        private SplashScreenSettings _splashScreenSettings;
        private string _loadedSplashScreenImageId;
        private int _splashScreenLoadSequence;

        public ConnectionStatistics ConnectionStatistics;
        public ApplicationPauseResolver PauseResolver;

        private readonly CultureInfoInitializer _cultureInfoInitializer = new CultureInfoInitializer();
        private GameLoaderType _gameLoader;
        private GameLoopType _gameLoop;
        private bool _inited;
        private bool _splashScreenShown;
        private bool _awakeCompleted;
        private bool _quitRequested;
        private readonly AndroidScreenOrientationController _screenOrientationController = new AndroidScreenOrientationController();

        public NetworkLogsManager NetworkLogsManager { get; set; }
        public GraphicsQualityController GraphicsQualityController { get; } = new GraphicsQualityController();
        public Selection<GraphicsQuality> QualityChanged => GraphicsQualityController.QualityChanged;

        [field: SerializeField]
        public LoadingCameraController LoadingScreenController { get; private set; }

        public PaymentsManagerSupervisor PaymentsManagerSupervisor { get; private set; }
        public bool IsSceneInited => GameSceneManager.CurrentScene != null && GameSceneManager.CurrentScene.IsInited;
        public bool IsSceneLoaded => GameSceneManager.CurrentScene != null && GameSceneManager.CurrentScene.IsShown;
        public bool IsSyncScene
        {
            get
            {
                string id = GameSceneManager.CurrentScene?.View.Id;
                return id == "sync" || id == "sync_home";
            }
        }
        public bool IsSyncSceneLoaded => IsSceneLoaded && IsSyncScene;

        public GameManagerModelView ModelView { get; private set; }
        public IGameSessionManager GameSessionManager { get; } = new GameSessionManager();
        public IKefirIdService KefirIdService { get; set; }
        public AccountPeek AccountPeek { get; set; }
        public IOpsTokenProvider OpsTokenProvider { get; set; }
        public AuthSessionTracker AuthSessionTracker { get; private set; }
        public RequestManager RequestManager { get; } = new RequestManager();
        public AdsManager AdsManager { get; private set; }
        public CryptoManager CryptoManager { get; } = new CryptoManager();
        public PlayersManager PlayersManager { get; } = new PlayersManager();
        public AnalyticsManager AnalyticsManager { get; private set; }
        public LocationsManager LocationsManager { get; } = new LocationsManager();
        public TransactionManager TransactionManager { get; } = new TransactionManager();
        public DeepLinkingManager DeepLinkingManager { get; private set; }
        public LoadManager LoadManager { get; } = new LoadManager();
        public RenderTexturePool RenderTexturePool { get; } = new RenderTexturePool();
        public SaveValidateController SaveValidateController { get; private set; }
        public IServerCommandModelController ServerCommandModelController { get; } = new ServerCommandModelController();
        public LocalCommandController LocalCommandModelController { get; private set; }
        public IShopInboxSyncItemsController ShopInboxSyncItemsController { get; } = new ShopInboxSyncItemsController();
        public GameEventsManager GameEventsManager { get; private set; }
        public GpgsAchievementsManager GpgsAchievementsManager { get; private set; }
        public GpgsGameStatsManager GpgsGameStatsManager { get; private set; }
        public ITimers TimersSystem { get; private set; }
        public BanController BanController { get; private set; }
        public KefirIdSignInRewardProvider KefirIdSignInRewardProvider { get; private set; }
        public ProducerService ProducerService { get; } = new ProducerService();

        public Player Player => PlayersManager.Self;
        public EntityContext EntityContext => Context.EntityContext;
        public IEngine Engine => Context.Engine;
        public ITsNow TsNow => Context.TsNow;
        public References References => Context.References;
        public IDictionary<string, object> BaseRawData => Context.BaseRawData;
        public string RaidLocationsUrl => Context.ConnectionInfo.RaidLocationsUrl;
        public float WaitSaveTime => Context.ConnectionInfo.WaitSaveTime;
        public ISyncCheckerModel SyncChecker { get; private set; }
        public INotificationsManager NotificationsManager => Context.NotificationsManager;
        public SyncGameManager SyncGameManager => Context.SyncGameManager;
        public bool IsAlphaVersion => Context.ConnectionInfo.IsAlphaVersion;
        public bool EnableNewsButton => Context.ConnectionInfo.EnableNewsButton;
        public ConnectionInfo ConnectionInfo => Context.ConnectionInfo;
        public string BundleVersionCode { get; private set; }
        public string ApplicationVersion => Application.version;
        public string CurrentLoadStepId => _gameLoader.CurrentLoadStepId;
        public List<string> StartUrls { get; private set; }
        public string Platform { get; private set; }
        public string VersionSync { get; private set; }
        public bool LoadCompleted { get; private set; }
        public ISyncContext SyncContext { get; private set; }
        public InventoryViewModel InventoryViewModel { get; } = new InventoryViewModel();
        public GameManagerContext Context { get; private set; }
        public NetworkContext NetworkContext { get; } = new NetworkContext();
        public static DateTime StartTs { get; set; } = DateTime.Now;
        public LdoeGoogleGroupingApi LdoeGoogleGroupingApi { get; private set; }
        public bool IsQuitting { get; private set; }

        public GameManager()
        {
        }

        public void Awake()
        {
            _screenOrientationController.Refresh(true);
            MainThreadSynchronizer.Init();
            InputController?.Dispose();
            Blackboard.TypeMismatchSink = message => Debug.LogError("[Blackboard] " + message);
            TouchController.Reset();
            GeneratorController.StaticReset();
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskExceptionReceived;
            TweeAnimationManager.Init();
            KMBakerCacheUtility.ClearAll();
            DialogsController.ClearStaticCache();

            Version = new IntPrivate(409);
            VersionSync = "22";
            SyncChecker = new SyncCheckerModel(VersionSync);
            Context = new GameManagerContext(SyncChecker, GameSessionManager);

            LoadingScreensManager.MountScreens();
            LoadSplashScreen();

            Platform = PlatformInfo.CurrentName;
            Options.SetOptions(_options, LoadLaunchSettings());

            _gameLoader = new GameLoaderType(this);
            _cultureInfoInitializer.Init();
            SetStartUrls();

            TimersSystem = new TimersSystem(Context);
            RenderTexturePool.Activate();
            ModelView = new GameManagerModelView(this);
            PaymentsManagerSupervisor = new PaymentsManagerSupervisor(this);
            AdsManager = new AdsManager(this);
            AnalyticsManager = new AnalyticsManager(this);
            DeepLinkingManager = new DeepLinkingManager(AppsFlyerTrackerCallbacks);
            SaveValidateController = new SaveValidateController(this);
            GameEventsManager = CreateGameEventsManager(ModelView);
            GpgsAchievementsManager = new GpgsAchievementsManager();
            GpgsGameStatsManager = new GpgsGameStatsManager();
            BanController = new BanController(this);
            KefirIdSignInRewardProvider = new KefirIdSignInRewardProvider(this);
            LocalCommandModelController = new LocalCommandController(this);

            Context.ConnectionParams = new ConnectionParams(2);
            SyncContext = new SyncContext(this);
            _gameLoader.Completed += OnGameLoadComplete;
            _gameLoop = new GameLoopType(this, Context);
            Context.MaintainanceDetector = new MaintainanceDetector(this, Context, new MaintenanceAllowedDeviceIds());

            IntPrivate.Set();
            DoublePrivate.Set();
            StringPrivate.Set();

            Input.multiTouchEnabled = true;
            SetVerticalSynchronization();
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            GraphicsQualityController.Initialize();
            SetupLoggers();
            InputController.Init(this);

            ConnectionStatistics = new ConnectionStatistics(AnalyticsManager);
            PauseResolver = new ApplicationPauseResolver(this);
            LdoeGoogleGroupingApi = new LdoeGoogleGroupingApi(this);

            Context.UidAuthAnalytics = PlatformInfo.CurrentLdoePlatform == LdoePlatform.UITest
                ? (IUidAuthAnalytics)EmptyUidAuthAnalytics.Instance
                : new FluentUidAuthAnalytics(AnalyticsManager);
            Context.AuthAnalytics = PlatformInfo.CurrentLdoePlatform == LdoePlatform.UITest
                ? (IAuthAnalytics)EmptyAuthAnalytics.Instance
                : new FluentAuthAnalytics(AnalyticsManager, Context.AppClientInfo);
            AuthSessionTracker = new AuthSessionTracker(GameSessionManager, Context.AuthAnalytics);

            FillAndroidBundleVersionCode();
            DontDestroyOnLoad(gameObject);
            Instance = this;
            _inited = true;
            CharacterPreviewUtility.SetManager(this);
            _awakeCompleted = true;
        }

        private async void Start()
        {
            await AsyncExtensions.WaitForConditionAsync(() => _awakeCompleted);
            await AsyncExtensions.WaitForFrames(1);
            await CrashlyticsManager.WarmUp();
            await AsyncExtensions.WaitForFrames(1);
            Context.KeyStore = await KeyStoreBuilder.BuildKeyStoreWrapper(Context.UidAuthAnalytics);
            StartTs = DateTime.Now;
            StartCoroutine(StartGame());
        }

        private IEnumerator StartGame()
        {
            Application.logMessageReceived += UnityMessageReceived;
            Application.lowMemory += OnLowMemory;
            GameSceneManager.OnSceneLoaded += OnSceneLoaded;
            LoadingScreensManager.DefaultScreen.SetVersionAtVeryStart(BundleVersionCode);
            LoadingScreensManager.DefaultScreen.SetLoadingInfoActive(false);
            yield return new WaitForEndOfFrame();

            CrashlyticsManager.SetSystemLog("start_game");
            _gameLoader.AddLoadStep(new GetDeviceIdStep(this, Context, Context.KeyStore));
            _gameLoader.AddLoadStep(new GameLoadStartAnalyticsStep(this, Context));
            _gameLoader.AddLoadStep(new LockCryptoManagerStep(this, Context));
            _gameLoader.AddLoadStep(new FreezeSingleRequests(this, Context));
            _gameLoader.AddLoadStep(new FirebaseCheckDependenciesStep(this, Context));
            _gameLoader.AddLoadStep(new AssetsLoadStep(this, Context));
            _gameLoader.AddLoadStep(new StartInitialStep(this, Context));
            if (Application.isEditor)
            {
                _gameLoader.AddLoadStep(new ExternalOfflineServerStep(this, Context));
            }

            _gameLoader.AddLoadStep(new CheckInternetConnectionStep(this, Context));
            _gameLoader.AddLoadStep(new ConnectionInitializerStep(this, Context));
            _gameLoader.AddLoadStep(new CreateNetworkStep(this, Context, NetworkContext));
            _gameLoader.AddLoadStep(new HostConnectionStep(this, Context, NetworkContext));
            _gameLoader.AddLoadStep(new LoadReferencesStep(this, Context));
            _gameLoader.AddLoadStep(new ApplyLocalizationPatchStep(this, Context));
            _gameLoader.AddLoadStep(new InitConnectionLostDialogStep(this, Context));
            _gameLoader.AddLoadStep(new AuthMockAutostartStep(this, Context));
            _gameLoader.AddLoadStep(new CryptoInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new ResetProgressStep(this, Context, Context.KeyStore));
            _gameLoader.AddLoadStep(new AuthInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new HelpshiftInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new LoadPlayerStep(this, Context));
            _gameLoader.AddLoadStep(new WaitSyncPlayerInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new InterruptOutdatedClientGameLoadStep(this, Context));
            _gameLoader.AddLoadStep(new CheckSyncReferenceVersionStep(this, Context, ModalDialogsManager));
            _gameLoader.AddLoadStep(new InitNotificationsStep(this, Context));
            _gameLoader.AddLoadStep(new EngineInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new KefirIdSignInRewardStep(this, Context));
            _gameLoader.AddLoadStep(new PaymentsInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new PromoTransactionsObserverStep(this, Context));
            _gameLoader.AddLoadStep(new SetAnalyticsUserIdStep(this, Context));
            _gameLoader.AddLoadStep(new IDFAStep(this, Context));
            _gameLoader.AddLoadStep(new AppsFlyerInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new SB2420TexasStep(this, Context));
            _gameLoader.AddLoadStep(new GpgsSilentSignInStep(this, Context));
            _gameLoader.AddLoadStep(new HuaweiSilentMigrationStep(this, Context));
            _gameLoader.AddLoadStep(new GoogleGroupingApiStep(this, Context, false));
            _gameLoader.AddLoadStep(new AwardCoinsInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new UseTransactionsInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new SetStartTargetFrameRate(this, Context));
            _gameLoader.AddLoadStep(new InterruptBannedGameLoadStep(this, Context, BanController));
            _gameLoader.AddLoadStep(new PatchNoteResolveStep(this, Context));
            _gameLoader.AddLoadStep(new StartSceneInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new StartMaintenanceDetectStep(this, Context));
            _gameLoader.AddLoadStep(new DeepLinkingInitializationStep(this, Context, AppsFlyerTrackerCallbacks));
            _gameLoader.AddLoadStep(new SyncControllersLoadStep(this, Context));
            _gameLoader.AddLoadStep(new UnfreezeSingleRequests(this, Context));
            _gameLoader.AddLoadStep(new InitSaveValidatorStep(this, Context));
            _gameLoader.AddLoadStep(new GameMechanicsInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new SyncSynchronizationStep(this, Context));
            _gameLoader.AddLoadStep(new UnlockCryptoManagerStep(this, Context));
            _gameLoader.AddLoadStep(new RequestTournamentRewardsStep(this, Context));
            _gameLoader.AddLoadStep(new GameLoadEndAnalyticsStep(this, Context));
            _gameLoader.Load("start_game");

            yield return new WaitUntil(() => !_gameLoader.Loading);
            Options.PrintGameOptions();
        }

        private void OnSceneLoaded()
        {
            DeepLinkingManager.InvokeAllDeepLinks();
            PlayersManager.Self.BattlerModelController.Activate();
        }

        private static void OnLowMemory()
        {
        }

        private void OnGameLoadComplete()
        {
            SetLoadCompleted(true);
            ProducerService.OnGameReady();
        }

        public void ReportLoadingScreenHidden()
        {
            _gameLoader.ReportLoadingScreenHidden();
        }

        public void InitializeProducerManager()
        {
            ProducerService.Reinitialize(this);
            Context.EntityContext.ProducerManager = ProducerService.Manager;
            Context.EntityContext.ProducerScopes = ProducerService.Scopes;
        }

        private void SetLoadCompleted(bool isCompleted)
        {
            LoadCompleted = isCompleted;
            Context.EntityContext.SetGameLoaded(isCompleted);
        }

        public async void RestartScene()
        {
            LocalCommandModelController?.LocalCommandModel?.ExecuteOnSceneRestart();
            await AsyncExtensions.WaitForConditionAsync(() => !GameSceneManager.IsLoading);
            LoadSplashScreen();
            SetLoadCompleted(false);
            _gameLoader.AddLoadStep(new SB2420TexasStep(this, Context));
            _gameLoader.AddLoadStep(new DisposeBattleStep(this, Context));
            _gameLoader.AddLoadStep(new StartSceneInitializationStep(this, Context));
            CrashlyticsManager.SetCoreActionLog("restart_scene");
            _gameLoader.Load("restart_scene");
        }

        public void WaitRestartScene()
        {
            SetLoadCompleted(false);
            _gameLoader.AddLoadStep(new DisposeBattleStep(this, Context));
            _gameLoader.Load("wait_restart_scene");
        }

        public void Update()
        {
            _screenOrientationController.Update();
            MainThreadSynchronizer.CompleteInMainThread();
            TouchController.Instance.Update();
            _gameLoader.Update();
            if (_inited)
            {
                _gameLoop.Update();
            }
        }

        public void OnApplicationPause(bool pause)
        {
            if (!pause)
            {
                _screenOrientationController.Refresh(true);
                CrashlyticsManager.SetSystemLog("unpause_game");
                _gameLoader.Unpause();
                ModelView.SystemEventsModelView.ApplicationPaused();
            }
            else
            {
                CrashlyticsManager.SetSystemLog("pause_game");
            }

            PauseResolver.Resolve(pause);
            AdsManager?.OnApplicationPause(pause);
            GpgsGameStatsManager?.OnApplicationPause(pause);
            PaymentsManagerSupervisor?.OnApplicationPause(pause);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (focused)
            {
                _screenOrientationController.Refresh(true);
            }
        }

        public void CallApplicationQuit()
        {
            if (_quitRequested)
            {
                return;
            }

            _quitRequested = true;
            CrashlyticsManager.SetCoreActionLog("application_quit_requested");
            OnApplicationPause(true);
            ApplicationQuitCaller.SoftQuit();
        }

        public void OnApplicationQuit()
        {
            IsQuitting = true;
            CrashlyticsManager.SetCoreActionLog("application_quit");
            CryptoManager.DebugSaveIntoFile(Application.dataPath + "/save_auto.json");
            ProducerService.Shutdown();
            InputController?.Dispose();
            RequestManager?.BtlConnection?.Dispose();
            SaveValidateController?.Dispose();
            GpgsAchievementsManager?.Dispose();
            RenderTexturePool.Deactivate();
            GpgsGameStatsManager?.Dispose();
            BanController?.Deactivate();
            LocalCommandModelController?.Deactivate();
            GameSceneManager.OnSceneLoaded -= OnSceneLoaded;
            GameSceneManager.Dispose();
            AppsFlyerInitializer.Dispose();
            MainThreadSynchronizer.CompleteInMainThread();
            Application.lowMemory -= OnLowMemory;
            Application.logMessageReceived -= UnityMessageReceived;
            TaskScheduler.UnobservedTaskException -= OnUnobservedTaskExceptionReceived;
        }

        public Arguments GetNewArgs()
        {
            Arguments args = new Arguments();
            args.AddEntity("player", PlayersManager.Self);
            args.AddEntity("location", LocationsManager.Current);
            return args;
        }

        private void UnityMessageReceived(string condition, string stacktrace, LogType type)
        {
            if (Application.isEditor)
            {
                return;
            }

            if (type == LogType.Exception)
            {
                CrashlyticsManager.LogFirstException(new FirstCustomException(condition, stacktrace));
                return;
            }

            if (Debug.unityLogger.logEnabled)
            {
                CrashlyticsManager.SetSystemLog(condition);
            }
        }

        public async Task ReloadSessionAs(string jwt)
        {
            CrashlyticsManager.LogCustom("[switch] Session reload as Kefir ID account started");
            PrepareSessionReload();
            await GameSceneManager.UnloadScene();
            AuthSessionTracker.MarkSettingsSwitch();
            await ReenterSession(new SessionIntent.KefirId(jwt));
            CrashlyticsManager.LogCustom("[switch] Session reentered, reloading progress");
            ReloadProgress();
        }

        public async Task ReloadSessionAsNewIdentity()
        {
            PrepareSessionReload();
            await GameSceneManager.UnloadScene();
            AuthSessionTracker.MarkSettingsSwitch();
            await ReenterSession(new SessionIntent.Auto());
            ReloadProgress();
        }

        public async Task ReloadSessionAsLegacyPair(string uid, IValue auth)
        {
            PrepareSessionReload();
            await GameSceneManager.UnloadScene();
            await ReenterSession(new SessionIntent.LegacyPair(uid, auth));
            ReloadProgress();
        }

        public async Task Logout()
        {
            if (GameSessionManager.CurrentSession.Identity.KefirIdLinked)
            {
                Context.AuthAnalytics.TrackLogout(GameSessionManager.CurrentSession.Identity.KefirId);
            }

            await GameSessionManager.Logout();
            PrepareSessionReload();
            await GameSceneManager.UnloadScene();
            AuthSessionTracker.MarkSettingsSwitch();
            await ReenterSession(new SessionIntent.SignIn("sign_in_required"));
            ReloadProgress();
        }

        private async Task ReenterSession(SessionIntent intent)
        {
            IEither<SessionClosure, SessionOpening> result = await GameSessionManager.Restart(intent);
            if (result.IsLeft)
            {
                CrashlyticsManager.LogCustom(
                    "[session] Reenter as " + intent.GetType().Name + " closed reason=" + result.AsLeft.Reason + ", waiting for the next open");
                await GameSessionManager.WaitForOpen();
            }
        }

        public async Task ResetIdentity()
        {
            await GameSessionManager.InvalidateToken();
            await CryptoManager.DeleteSocketAuth();
            await ReloadSessionAsNewIdentity();
        }

        private void PrepareSessionReload()
        {
            LoadingScreensManager.SetDefaultScreen();
            LoadSplashScreen();
            SaveValidateController?.Dispose();
            PlayersManager.Self.BattlerModelController.Deactivate();
        }

        public void ReloadProgress(IDictionary<string, object> node = default)
        {
            SetLoadCompleted(false);
            _gameLoader.AddLoadStep(new SB2420TexasStep(this, Context));
            _gameLoader.AddLoadStep(new GoogleGroupingApiStep(this, Context, true));
            _gameLoader.AddLoadStep(new LockCryptoManagerStep(this, Context));
            _gameLoader.AddLoadStep(new DisposeBattleStep(this, Context));
            _gameLoader.AddLoadStep(new UnfreezeSingleRequests(this, Context));
            _gameLoader.AddLoadStep(new ReloadPlayerStep(this, Context, node));
            _gameLoader.AddLoadStep(new WaitSyncPlayerInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new InterruptOutdatedClientGameLoadStep(this, Context));
            _gameLoader.AddLoadStep(new EngineInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new KefirIdSignInRewardStep(this, Context));
            _gameLoader.AddLoadStep(new SetAnalyticsUserIdStep(this, Context));
            _gameLoader.AddLoadStep(new ReloadProgressAnalyticsStep(this, Context));
            _gameLoader.AddLoadStep(new AwardCoinsInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new UseTransactionsInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new StartSceneInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new InitSaveValidatorStep(this, Context));
            _gameLoader.AddLoadStep(new GameMechanicsInitializationStep(this, Context));
            _gameLoader.AddLoadStep(new SyncSynchronizationStep(this, Context));
            _gameLoader.AddLoadStep(new UnlockCryptoManagerStep(this, Context));
            _gameLoader.AddLoadStep(new RequestTournamentRewardsStep(this, Context));
            CrashlyticsManager.SetCoreActionLog("reload_progress");
            _gameLoader.Load("reload_progress");
        }

        private static LaunchSettings LoadLaunchSettings()
        {
            return new LaunchSettings();
        }

        private void SetupLoggers()
        {
            Debug.unityLogger.logEnabled = false;
            foreach (LogType logType in Enum.GetValues(typeof(LogType)))
            {
                Application.SetStackTraceLogType(logType, StackTraceLogType.None);
            }
        }

        private void InitTestEnvironment()
        {
            Context.ConnectionParams = new ConnectionParams(8);
        }

        private void SetStartUrls()
        {
            StartUrls = new List<string>
            {
                "http://ldoestatic.cachefly.net/static/ldoez_config.json.gz",
                "http://cdn.gcore.ldoe-static.kefirgames.com/static/ldoez_config.json.gz",
                "http://ldoe-static.ams3.cdn.digitaloceanspaces.com/static/ldoez_config.json.gz",
                "http://cfg.cdn.ldoe.kefir.games/static/ldoez_config.json.gz"
            };
        }

        private void SetVerticalSynchronization()
        {
            QualitySettings.vSyncCount = 0;
        }

        private GameEventsManager CreateGameEventsManager(GameManagerModelView modelView)
        {
            GameEventsManager gameEventsManager = new GameEventsManager();
            modelView.GameEventsManager = gameEventsManager;
            return gameEventsManager;
        }

        private void FillIosBundleVersionCode()
        {
            string path = Path.Combine(Application.streamingAssetsPath, "build_info.txt");
            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);
                if (lines.Length > 1)
                {
                    BundleVersionCode = lines[1];
                }
            }

            if (string.IsNullOrEmpty(BundleVersionCode))
            {
                BundleVersionCode = "_";
            }

            BundleVersionCode += string.Format(":{0}", Version.GetValue());
            BundleVersionCode = BundleVersionCode.Replace("\r", string.Empty);
            LoadingScreensManager.DefaultScreen.SetVersionAtVeryStart(BundleVersionCode);
        }

        private async void FillAndroidBundleVersionCode()
        {
            UnityWebRequest request = UnityWebRequest.Get(Path.Combine(Application.streamingAssetsPath, "build_info.txt"));
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();
            await AsyncExtensions.WaitForConditionAsync(() => operation.isDone);

            string[] lines = request.downloadHandler.text.Split('\n');
            if (lines.Length >= 2)
            {
                BundleVersionCode = lines[1];
            }

            if (string.IsNullOrEmpty(BundleVersionCode))
            {
                BundleVersionCode = "_";
            }

            BundleVersionCode += string.Format(":{0}", Version.GetValue());
            BundleVersionCode = BundleVersionCode.Replace("\r", string.Empty);
            LoadingScreensManager.DefaultScreen.SetVersionAtVeryStart(BundleVersionCode);
        }

        public void SetLdoeConfig(List<string> url)
        {
            StartUrls = url;
        }

        public void SetPlatform(string platform)
        {
            Platform = platform;
        }

        public async void LoadSplashScreen()
        {
            int loadSequence = ++_splashScreenLoadSequence;
            LoadingScreensManager.DefaultScreen.SetSplash(null);
            ReleaseSplashScreenResources();

            string imageId = GetFirstOrDefaultAvailableSplashScreen();
            Sprite sprite = await LoadManager.GetSpriteAsync(imageId);
            if (loadSequence == _splashScreenLoadSequence && sprite != null)
            {
                _loadedSplashScreenImageId = imageId;
                LoadingScreensManager.DefaultScreen.SetSplash(sprite);
                if (!_splashScreenShown)
                {
                    LoadingScreenController.Show();
                    _splashScreenShown = true;
                }
            }
        }

        public void UnloadSplashScreen()
        {
            _splashScreenLoadSequence++;
            if (_splashScreenShown)
            {
                LoadingScreenController.Hide();
                _splashScreenShown = false;
            }

            LoadingScreensManager.DefaultScreen.SetSplash(null);
            ReleaseSplashScreenResources();
        }

        private void ReleaseSplashScreenResources()
        {
            if (string.IsNullOrEmpty(_loadedSplashScreenImageId))
            {
                return;
            }

            LoadManager.UnLoadBigImage(_loadedSplashScreenImageId);
            _loadedSplashScreenImageId = null;
        }

        private string GetFirstOrDefaultAvailableSplashScreen()
        {
            double now = Context.TsNow.Now;
            foreach (SplashScreenItem item in _splashScreenSettings.SplashScreens)
            {
                if (item.IsAvailable(now))
                {
                    return item.AddressablesImage;
                }
            }

            return _splashScreenSettings.DefaultSplashScreen;
        }

        private void OnUnobservedTaskExceptionReceived(object sender, UnobservedTaskExceptionEventArgs eventArgs)
        {
            eventArgs.SetObserved();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
            StartTs = DateTime.Now;
            Blackboard.TypeMismatchSink = null;
        }
    }
}
