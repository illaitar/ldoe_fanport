// PORTED_CLASS: Assets.Core.Models.Users.Player
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.ConfirmedAction;
using Assets.Core.Ecs.Engine;
using Assets.Core.Ecs.System;
using Assets.Core.Ecs.UpdatedItems;
using Assets.Core.Game.Dialogs.ActsDialog.Core;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models;
using Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Batlle;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Cats;
using Assets.Core.Models.Challenges;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Coop;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Healer;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.NewMercenaries;
using Assets.Core.Models.NewMercenaries.Battler;
using Assets.Core.Models.PcSettings;
using Assets.Core.Models.Pets;
using Assets.Core.Models.PlayerCollections;
using Assets.Core.Models.PlayerDrone;
using Assets.Core.Models.PlayerInventories;
using Assets.Core.Models.Property;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Ratings;
using Assets.Core.Models.RegionalEncounters;
using Assets.Core.Models.Research;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.ResourceBindings;
using Assets.Core.Models.Rfm;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Shop.Model;
using Assets.Core.Models.Shop.ShopCumulativeBox;
using Assets.Core.Models.Shop.ShopGacha;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Subscriptions;
using Assets.Core.Models.Sync;
using Assets.Core.Models.Sync.BattlePass;
using Assets.Core.Models.Sync.Mailbox;
using Assets.Core.Models.Sync.Notifications;
using Assets.Core.Models.Sync.Settings;
using Assets.Core.Models.Trader;
using Assets.Core.Models.Transport;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users.FrozenRewards;
using Assets.Core.Models.Users.LocalTimers;
using Assets.Core.Models.Users.TempModels;
using Assets.Core.Models.Users.VIP;
using Assets.Core.Models.Versions;
using Assets.Core.Models.WeaponModules;
using Assets.Core.Models.ZombieContracts.ZombieCatchingContracts;
using Assets.Core.Models.ZombieContracts.ZombieExplorationContracts;
using Client.Models;
using Client.Models.Common;
using Client.Models.References;
using Client.Models.Sync.SpentSyncResources;
using Client.Models.Users.EventModel;
using Extensions;
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Value;
using LdoeClient.Models;
using Models.Model.Tag;
using UnityEngine;
using Utils;

namespace Assets.Core.Models.Users
{
    public class Player : Entity.Entity, IPlayer, IEntity, IModel, ISerializableObject, IIdentified, IEffectsOwner
    {
        private const string DefaultName = "Player";

        // PORTED_RVA: 0x5f91ea4
        // PORTED_RVA: 0x5f91f40
        public event Action OnCharacterUpdated;

        // PORTED_RVA: 0x5f91fdc
        // PORTED_RVA: 0x5f92078
        public event FollowNotifyHandler ShowNotification;

        // PORTED_RVA: 0x5f92114
        // PORTED_RVA: 0x5f921c4
        public event Action<string> OnSetPlayerName;

        // PORTED_RVA: 0x5f92274
        public double TimeNow => _tsNow.Now;

        // PORTED_RVA: 0x5f92314
        // PORTED_RVA: 0x5f9231c
        public string ServerName { get; private set; }

        // PORTED_RVA: 0x5f92324
        // PORTED_RVA: 0x5f9232c
        public CharacterModel LastDeadCharacter { get; private set; }

        // PORTED_RVA: 0x5f92334
        // PORTED_RVA: 0x5f9233c
        public CharacterModel Character { get; private set; }

        // PORTED_RVA: 0x5f92344
        // PORTED_RVA: 0x5f9234c
        public TransportModels Transport { get; private set; }

        // PORTED_RVA: 0x5f92354
        // PORTED_RVA: 0x5f9235c
        public PlayerCollectionModels Collections { get; private set; }

        // PORTED_RVA: 0x5f92364
        // PORTED_RVA: 0x5f9236c
        public IResourceCollection Resources { get; private set; }

        // PORTED_RVA: 0x5f92374
        // PORTED_RVA: 0x5f9237c
        public Researches Researches { get; private set; }

        // PORTED_RVA: 0x5f92384
        // PORTED_RVA: 0x5f9238c
        public GlobalMapMovement GlobalMapMovement { get; private set; }

        // PORTED_RVA: 0x5f92394
        // PORTED_RVA: 0x5f9239c
        public IPlayerBuilderModel PlayerBuilderModel { get; private set; }

        // PORTED_RVA: 0x5f923a4
        // PORTED_RVA: 0x5f923ac
        public PlayerTraderModels PlayerTraderModels { get; private set; }

        // PORTED_RVA: 0x5f923b4
        // PORTED_RVA: 0x5f923bc
        public ClientBattlerMissionModels BattlerBattlerMissionModels { get; private set; }

        // PORTED_RVA: 0x5f923c4
        // PORTED_RVA: 0x5f923cc
        public IShopInbox ShopInbox { get; private set; }

        // PORTED_RVA: 0x5f923d4
        // PORTED_RVA: 0x5f923dc
        public ShopModel ShopModel { get; private set; }

        // PORTED_RVA: 0x5f923e4
        // PORTED_RVA: 0x5f923ec
        public IPlayerHealerModel PlayerHealerModel { get; private set; }

        // PORTED_RVA: 0x5f923f4
        // PORTED_RVA: 0x5f923fc
        public ShopDotaGachas ShopDotaGachas { get; private set; }

        // PORTED_RVA: 0x5f92404
        // PORTED_RVA: 0x5f9240c
        public ShopCumulativeBoxes ShopCumulativeBoxes { get; private set; }

        // PORTED_RVA: 0x5f92414
        // PORTED_RVA: 0x5f9241c
        public PlayerInventoriesModel PlayerInventories { get; private set; }

        // PORTED_RVA: 0x5f92424
        // PORTED_RVA: 0x5f9242c
        public PlayerWorkbenchesModel PlayerWorkbenches { get; private set; }

        // PORTED_RVA: 0x5f92434
        public string Name
        {
            get
            {
                IUserModel userModel = Context.SyncModels.UserModel;
                if (userModel != null && !string.IsNullOrEmpty(userModel.TagName))
                {
                    return userModel.TagName;
                }
                return _name.Value;
            }
        }

        // PORTED_RVA: 0x5f92710
        // PORTED_RVA: 0x5f92718
        public string Uid { get; private set; }

        // PORTED_RVA: 0x5f92720
        // PORTED_RVA: 0x5f92728
        public int DevToDevHashCode { get; private set; } = -1;

        // PORTED_RVA: 0x5f92730
        public bool IsDevToDevHashCodeStored => DevToDevHashCode != -1;

        // PORTED_RVA: 0x5f92740
        // PORTED_RVA: 0x5f92748
        public string Auth { get; private set; }

        // PORTED_RVA: 0x5f92750
        // PORTED_RVA: 0x5f92758
        public IValue SocketAuth { get; private set; }

        // PORTED_RVA: 0x5f92760
        // PORTED_RVA: 0x5f92768
        public string IdUser { get; private set; }

        // PORTED_RVA: 0x5f92770
        // PORTED_RVA: 0x5f92778
        public double FirstLaunchTs { get; private set; }

        // PORTED_RVA: 0x5f92780
        // PORTED_RVA: 0x5f92788
        public bool IsNHats { get; private set; }

        // PORTED_RVA: 0x5f92790
        // PORTED_RVA: 0x5f92798
        public bool IsClampMigration { get; private set; }

        private long _clampCoins;

        // PORTED_RVA: 0x5f927a0
        // PORTED_RVA: 0x5f927a8
        public int TransactionsCount { get; private set; }

        // PORTED_RVA: 0x5f927b0
        // PORTED_RVA: 0x5f927b8
        public int DropsCount { get; private set; }

        // PORTED_RVA: 0x5f927c0
        // PORTED_RVA: 0x5f927c8
        public bool FirstSession { get; private set; }

        // PORTED_RVA: 0x5f927d0
        // PORTED_RVA: 0x5f927d8
        public DoubleProperty LastSaveTs { get; private set; }

        // PORTED_RVA: 0x5f927e8
        // PORTED_RVA: 0x5f927f0
        public double LastTransactionTs { get; private set; }

        // PORTED_RVA: 0x5f927f8
        // PORTED_RVA: 0x5f92800
        public double LastDropTs { get; private set; }

        // PORTED_RVA: 0x5f92808
        // PORTED_RVA: 0x5f92810
        public RandomModels RandomModels { get; private set; }

        // PORTED_RVA: 0x5f92820
        // PORTED_RVA: 0x5f92828
        public IntDataItems CacheIntDataItems { get; private set; }

        // PORTED_RVA: 0x5f92838
        // PORTED_RVA: 0x5f92840
        public IntDataItems IntDataItems { get; private set; }

        // PORTED_RVA: 0x5f92850
        // PORTED_RVA: 0x5f92858
        public VersionsModel Versions { get; private set; }

        // PORTED_RVA: 0x5f92868
        // PORTED_RVA: 0x5f92870
        public global::Assets.Core.Models.PlayerPerks.PlayerPerks Perks { get; private set; }

        // PORTED_RVA: 0x5f92880
        // PORTED_RVA: 0x5f92888
        public global::Assets.Core.Models.PlayerPerks.PlayerPerkSlots PerkSlots { get; private set; }

        // PORTED_RVA: 0x5f92898
        // PORTED_RVA: 0x5f928a0
        public global::Assets.Core.Models.BoolFlags.BoolFlags BoolFlags { get; private set; }

        // PORTED_RVA: 0x5f928b0
        // PORTED_RVA: 0x5f928b8
        public global::Assets.Core.Models.Gifts.Gifts Gifts { get; private set; }

        // PORTED_RVA: 0x5f928c8
        // PORTED_RVA: 0x5f928d0
        public global::Assets.Core.Models.Gifts.SeenGiftsHistory SeenGiftsHistory { get; private set; }

        // PORTED_RVA: 0x5f928e0
        // PORTED_RVA: 0x5f928e8
        public bool IsNeedRevive { get; private set; }

        // PORTED_RVA: 0x5f928f0
        public ITsNow TsNow => _tsNow;

        // PORTED_RVA: 0x5f928f8
        // PORTED_RVA: 0x5f92900
        public PlayerBattleModel PlayerBattleModel { get; private set; }

        // PORTED_RVA: 0x5f92910
        // PORTED_RVA: 0x5f92918
        public WeaponModPresetsModel WeaponModPresets { get; private set; }

        // PORTED_RVA: 0x5f92928
        public Mercenaries NewMercenaries { get; }

        // PORTED_RVA: 0x5f92930
        public BattlerModelController BattlerModelController { get; }

        // PORTED_RVA: 0x5f92938
        // PORTED_RVA: 0x5f92940
        public PlayerDroneModel Drone { get; private set; }

        // PORTED_RVA: 0x5f92950
        // PORTED_RVA: 0x5f92958
        public ITrophyRoadModel TrophyRoad { get; private set; }

        // PORTED_RVA: 0x5f92968
        // PORTED_RVA: 0x5f92970
        public DogsModel DogsModel { get; private set; }

        // PORTED_RVA: 0x5f92980
        // PORTED_RVA: 0x5f92988
        public RobodogModel RobodogModel { get; private set; }

        // PORTED_RVA: 0x5f92998
        // PORTED_RVA: 0x5f929a0
        public CatsModel CatsModel { get; private set; }

        // PORTED_RVA: 0x5f929b0
        // PORTED_RVA: 0x5f929b8
        public CompanionsModel CompanionsModel { get; private set; }

        // PORTED_RVA: 0x5f929c8
        // PORTED_RVA: 0x5f929d0
        public CompanionService Companions { get; private set; }

        // PORTED_RVA: 0x5f929e0
        // PORTED_RVA: 0x5f929e8
        public SubscriptionsModel SubscriptionsModel { get; private set; }

        // PORTED_RVA: 0x5f929f8
        // PORTED_RVA: 0x5f92a00
        public ISyncMailboxModel SyncMailboxModel { get; private set; }

        // PORTED_RVA: 0x5f92a10
        // PORTED_RVA: 0x5f92a18
        public ISyncEventLettersModel SyncEventLettersModel { get; private set; }

        // PORTED_RVA: 0x5f92a28
        // PORTED_RVA: 0x5f92a30
        public BlackListModel BlackList { get; private set; }

        // PORTED_RVA: 0x5f92a40
        // PORTED_RVA: 0x5f92a48
        public ISyncNewContractsModel SyncNewContractsModel { get; private set; }

        // PORTED_RVA: 0x5f92a58
        // PORTED_RVA: 0x5f92a60
        public IBusinessMinimapIconSaveModel BusinessMinimapIconSaveModel { get; private set; }

        // PORTED_RVA: 0x5f92a70
        // PORTED_RVA: 0x5f92a78
        public ISyncCurrencyHighlightModel SyncCurrencyHighlightModel { get; private set; }

        // PORTED_RVA: 0x5f92a88
        // PORTED_RVA: 0x5f92a90
        public IServerCommandModel ServerCommandModel { get; private set; }

        // PORTED_RVA: 0x5f92aa0
        // PORTED_RVA: 0x5f92aa8
        public SingleRatings SingleRatings { get; private set; }

        // PORTED_RVA: 0x5f92ab8
        // PORTED_RVA: 0x5f92ac0
        public SingleChallenges SingleChallenges { get; private set; }

        // PORTED_RVA: 0x5f92ad0
        // PORTED_RVA: 0x5f92ad8
        public SingleRewardsBattlePassModel RewardsBattlePassModel { get; private set; }

        // PORTED_RVA: 0x5f92ae8
        // PORTED_RVA: 0x5f92af0
        public SideNotificationModel SideNotifications { get; private set; }

        // PORTED_RVA: 0x5f92b00
        // PORTED_RVA: 0x5f92b08
        public SettingsModel Settings { get; private set; }

        // PORTED_RVA: 0x5f92b18
        // PORTED_RVA: 0x5f92b20
        public ZombieCatchingContractsModel ZombieCatchingContracts { get; private set; }

        // PORTED_RVA: 0x5f92b30
        // PORTED_RVA: 0x5f92b38
        public ZombieExplorationContractsModel ZombieExplorationContracts { get; private set; }

        // PORTED_RVA: 0x5f92b48
        // PORTED_RVA: 0x5f92b50
        public PlayerStorageModels PlayerStorages { get; private set; }

        // PORTED_RVA: 0x5f92b60
        // PORTED_RVA: 0x5f92b68
        public BuffProgressModel BuffProgress { get; private set; }

        // PORTED_RVA: 0x5f92b78
        // PORTED_RVA: 0x5f92b80
        public NewPlayerBuffModel NewPlayerBuff { get; private set; }

        // PORTED_RVA: 0x5f92b90
        // PORTED_RVA: 0x5f92b98
        public RewardsWithChoiceModel RewardsWithChoice { get; private set; }

        // PORTED_RVA: 0x5f92ba8
        // PORTED_RVA: 0x5f92bb0
        public StashModel Stash { get; private set; }

        // PORTED_RVA: 0x5f92bc0
        // PORTED_RVA: 0x5f92bc8
        public EventModelStorage EventModelStorage { get; private set; }

        // PORTED_RVA: 0x5f92bd8
        // PORTED_RVA: 0x5f92be0
        public LocalTimersStorage LocalTimersStorage { get; private set; }

        // PORTED_RVA: 0x5f92bf0
        // PORTED_RVA: 0x5f92bf8
        public FrozenRewardsStorage FrozenRewardsStorage { get; private set; }

        // PORTED_RVA: 0x5f92c08
        // PORTED_RVA: 0x5f92c10
        public EventModelSystemProvider EventModelSystemProvider { get; private set; }

        // PORTED_RVA: 0x5f92c20
        // PORTED_RVA: 0x5f92c28
        public RegionalEncountersModelProvider RegionalEncountersModelProvider { get; private set; }

        // PORTED_RVA: 0x5f92c38
        // PORTED_RVA: 0x5f92c40
        public LocationGeneratorMediator LocationGeneratorMediator { get; private set; }

        // PORTED_RVA: 0x5f92c50
        // PORTED_RVA: 0x5f92c58
        public PointOfInterestProvider PointOfInterestProvider { get; private set; }

        // PORTED_RVA: 0x5f92c68
        // PORTED_RVA: 0x5f92c70
        public RfmModel Rfm { get; private set; }

        // PORTED_RVA: 0x5f92c80
        // PORTED_RVA: 0x5f92c88
        public RfmOfferModel RfmOffer { get; private set; }

        // PORTED_RVA: 0x5f92c98
        // PORTED_RVA: 0x5f92ca0
        public VIPModel VipModel { get; private set; }

        // PORTED_RVA: 0x5f92cb0
        public EventCalendarModel EventCalendar { get; }

        // PORTED_RVA: 0x5f92cb8
        // PORTED_RVA: 0x5f92cc0
        public ActsAndBunkersModel ActsAndBunkers { get; private set; }

        // PORTED_RVA: 0x5f92cd0
        // PORTED_RVA: 0x5f92cd8
        public DailyLoginModel DailyLogin { get; private set; }

        // PORTED_RVA: 0x5f92ce8
        // PORTED_RVA: 0x5f92cf0
        public QuestsCollection QuestsCollection { get; set; }

        // PORTED_RVA: 0x5f92d00
        // PORTED_RVA: 0x5f92d08
        public SyncResourcesEventActions SyncResourcesEventActions { get; private set; }

        // PORTED_RVA: 0x5f92d18
        // PORTED_RVA: 0x5f92d20
        public References References { get; private set; }

        // PORTED_RVA: 0x5f92d30
        // PORTED_RVA: 0x5f92d38
        public Dictionary<string, string> OpponentNames { get; private set; }

        // PORTED_RVA: 0x5f92d48
        // PORTED_RVA: 0x5f92d50
        public PcSettingsModels PcSettingsModels { get; private set; }

        // PORTED_RVA: 0x5f92d60
        // PORTED_RVA: 0x5f92d68
        public WorkbenchFreeSkips WorkbenchFreeSkips { get; private set; }

        // PORTED_RVA: 0x5f92d78
        // PORTED_RVA: 0x5f92d80
        public PlayerShops PlayerShops { get; private set; }

        // PORTED_RVA: 0x5f92d90
        // PORTED_RVA: 0x5f92d98
        public ServerResourceHistoryContainer ServerResourceHistoryContainer { get; private set; }

        // PORTED_RVA: 0x5f92da8
        // PORTED_RVA: 0x5f92db0
        public global::Assets.Core.Models.Effects.Effects Effects { get; private set; }

        // PORTED_RVA: 0x5f92dc0
        // PORTED_RVA: 0x5f92dc8
        public RegisterTagRequirementObserverModel RegisterTagObserver { get; private set; }

        private readonly Dictionary<string, bool> _stateTriggers = new Dictionary<string, bool>();
        private readonly ITagDescription _tagDescription;
        private readonly ITsNow _tsNow;
        private readonly bool _initEmptyCharacter;
        private readonly int _rawDataVersion;
        private readonly List<RecoveryResource> _updateRecoveryResource = new List<RecoveryResource>();
        private readonly List<ConsumableResource> _updateConsumableResource = new List<ConsumableResource>();
        private string _applicationVersion;
        private bool _gameLoaded;
        private IDictionary<string, object> _initNode;
        private IPrimitiveProperty<string> _name;
        private ResourceBindingsController _resourceBindingsController;

        // PORTED_RVA: 0x5f92dd8
        // PORTED_RVA: 0x5f92de0
        public CoopController СoopController { get; private set; }

        // PORTED_RVA: 0x5f92df0
        // PORTED_RVA: 0x5f92df8
        public CompletedClanTournamentsModel CompletedClanTournamentsModel { get; private set; }

        // PORTED_RVA: 0x5f92e08
        public TempModelsCollection TempModelsCollection { get; } = new TempModelsCollection();

        // PORTED_RVA: 0x5f92e10
        public IInventoryDB InventoryDB { get; }

        // PORTED_RVA: 0x5f92e18
        public Player(EntityContext context, ITsNow tsNow, IDictionary<string, object> initNode, ITagDescription tagDescription)
            : base("0", context)
        {
            _tsNow = tsNow;
            _initNode = initNode;
            _tagDescription = tagDescription;
            UidComponent.Next = initNode.GetInt("last_uid", 0);
            InventoryDB = context.ConnectionInfo.InventoryAnalyticsEnable
                ? (IInventoryDB)new InventoryDB(tsNow)
                : new EmptyInventoryDB();
            References = Context.References;
            double lastSaveTs = initNode.ContainsKey("last_save_ts")
                ? initNode.GetDouble("last_save_ts")
                : _tsNow.Now;
            LastSaveTs = AddProperty("last_save_ts", new DoubleProperty(lastSaveTs));
            FirstLaunchTs = initNode.GetDouble("first_launch_ts", 0d);
            _rawDataVersion = initNode.GetInt("raw_data_version", 0);
            _initEmptyCharacter = initNode.GetBool("init_empty_character", false);
            Uid = initNode.GetString("socket_uid", string.Empty);
            Auth = initNode.GetString("socket_auth", string.Empty);
            IdUser = initNode.GetString("id_user", Guid.NewGuid().ToString());
            DevToDevHashCode = initNode.GetInt("dev_to_dev_hashcode", -1);
            IUserModel userModel = context.SyncModels.UserModel;
            string initialName = (userModel != null && !string.IsNullOrEmpty(userModel.TagName))
                ? userModel.TagName
                : initNode.GetString("name", DefaultName + UnityEngine.Random.Range(5000, 10000));
            _name = new StringProperty(initialName);
            IsNHats = LdoePlayerPrefs.GetInt("chd_nb", 0) > 0 || initNode.GetBool("need_ban", false);
            ServerName = initNode.GetString("server_name", string.Empty);
            FirstSession = string.IsNullOrEmpty(ServerName);
            EventCalendar = new EventCalendarModel(Context, initNode.TryGetNode("event_calendar"));
            NewMercenaries = new Mercenaries(this);
            Drone = new PlayerDroneModel(this);
            BattlerModelController = new BattlerModelController(this);
            СoopController = new CoopController(this);
            TrophyRoad = new TrophyRoadModel(Context, initNode.TryGetNode("trophy_road"));
            CompletedClanTournamentsModel = new CompletedClanTournamentsModel(this);
            FillNecessaryTempModels();
        }

        // PORTED_RVA: 0x5f939a4
        private void FillNecessaryTempModels()
        {
            TempModelsCollection.Add("PaymentsManagerModel", new PaymentsManagerModel());
        }

        // PORTED_RVA: 0x5f93ac4
        protected Player()
        {
        }

        // PORTED_RVA: 0x5f93c30
        public void Init()
        {
            _name.Changed += OnNameChanged;
            IUserModel userModel = Context.SyncModels.UserModel;
            if (userModel != null)
            {
                userModel.ClientTagModel.TagChanged += OnTagChanged;
            }
            CacheIntDataItems = new IntDataItems(EmptyRaw.Default);
            if (!string.IsNullOrEmpty(Auth))
            {
                EtfDecoder decoder = new EtfDecoder();
                if (decoder.TryDecode(Convert.FromBase64String(Auth), out IValue socketAuth))
                {
                    SocketAuth = socketAuth;
                }
                else
                {
                    SocketAuth = new NullValue();
                }
            }
            else
            {
                SocketAuth = new NullValue();
            }
            Versions = AddProperty("versions", new VersionsModel(References.Versions, _initNode.TryGetNode("versions")));
            Resources = AddProperty("resources", new ResourceCollection(References.ResourceDescriptions.Select(resourceDescription => resourceDescription.Value.BuildResource(this, _initNode.TryGetNode("resources")))));
            BoolFlags = AddProperty("bool_flags", new global::Assets.Core.Models.BoolFlags.BoolFlags(References.BoolFlags["0"], _initNode.GetHashSetString("bool_flags")));
            IDictionary<string, object> characterNode = _initEmptyCharacter
                ? new Dictionary<string, object>()
                : _initNode.TryGetNode("character");
            Character = AddProperty("character", new CharacterModel("-1", References.Avatars["player"], Context, characterNode, true, true));
            Character.RestoreDynamicStats();
            Collections = AddProperty("collections", new PlayerCollectionModels(Context, References.PlayerCollections, _initNode.TryGetNode("collections")));
            Researches = AddProperty("researches", new Researches(References.Researches, _initNode.TryGetNode("researches")));
            RandomModels = AddProperty("randoms", new RandomModels(References.RandomModelsDescription, _initNode.TryGetNode("randoms")));
            Transport = AddProperty("transport", new TransportModels(Context, References.Transport, _initNode.TryGetNode("transport")));
            foreach (TransportModel transport in Transport.GetAllTransport())
            {
                transport.RestoreDynamicResources();
            }
            GlobalMapMovement = AddProperty("global_map", new GlobalMapMovement(this, _initNode.TryGetNode("global_map")));
            PlayerBuilderModel = AddProperty("builder", new PlayerBuilderModel(_initNode.TryGetNode("builder")));
            PlayerTraderModels = AddProperty("traders", new PlayerTraderModels(References, this, _initNode.TryGetNode("traders")));
            ShopInbox = AddProperty("shop_inbox", new ShopInbox(Context, _initNode.TryGetNode("shop_inbox"), References.ShopInboxItemsDescription));
            IDictionary<string, object> shopNode = _initNode.TryGetNode("shop");
            ShopModel = AddProperty("shop", new ShopModel(Context, shopNode));
            PlayerHealerModel = AddProperty("healer", new PlayerHealerModel(References.Healers["0"], RandomModels["healer_random"], _tsNow, _initNode.TryGetNode("healer")));
            PlayerInventories = AddProperty("player_inventories", new PlayerInventoriesModel(this, References, _initNode.TryGetNode("player_inventories")));
            ShopDotaGachas = AddProperty("shop_dota_gachas", new ShopDotaGachas(References.ShopDotaGachasDescriptions, _initNode.TryGetNode("shop_dota_gachas")));
            ShopCumulativeBoxes = AddProperty("shop_cumulative_boxes", new ShopCumulativeBoxes(References.ShopCumulativeBoxDescriptions, _initNode.TryGetNode("shop_cumulative_boxes")));
            Perks = AddProperty("perks", new global::Assets.Core.Models.PlayerPerks.PlayerPerks(this, References.PlayerPerks, _initNode.TryGetNode("perks"), RandomModels[References.PlayerPerks.PerkRandomId]));
            PerkSlots = AddProperty("perk_slots", new global::Assets.Core.Models.PlayerPerks.PlayerPerkSlots(References.PlayerPerkSlots, _initNode.TryGetNode("perk_slots"), _tsNow));
            Gifts = AddProperty("gifts", new global::Assets.Core.Models.Gifts.Gifts(_initNode.GetStringList("gifts")));
            SeenGiftsHistory = AddProperty("seen_gifts_history", new global::Assets.Core.Models.Gifts.SeenGiftsHistory(_initNode.TryGetNode("seen_gifts_history")));
            QuestsCollection = AddProperty("quests_new", new QuestsCollection(References.QuestCatalog, _initNode.TryGetNode("quests_new"), Context));
            WeaponModPresets = AddProperty("weapon_mod_presets", new WeaponModPresetsModel(References, _initNode.TryGetNode("weapon_mod_presets")));
            PlayerBattleModel = AddProperty("player_battle_model", new PlayerBattleModel(Context));
            SyncMailboxModel = AddProperty("sync_location_inbox", new SyncMailboxModel(Context, _initNode.TryGetNode("sync_location_inbox")));
            SyncEventLettersModel = AddProperty("sync_inbox_event_messages", new SyncEventLettersModel(Context, _initNode.TryGetNode("sync_inbox_event_messages")));
            BlackList = AddProperty("sync_black_list", new BlackListModel(_tagDescription, _initNode.GetStringList("sync_black_list")));
            SyncNewContractsModel = new SyncNewContractsModel(_initNode.GetDictionaryStringLong("sync_new_contracts"));
            BusinessMinimapIconSaveModel = AddProperty("sync_business_minimap_icon", new BusinessMinimapIconSaveModel(_initNode.GetStringList("sync_business_minimap_icon")));
            SyncCurrencyHighlightModel = AddProperty("sync_currency_highlight", new SyncCurrencyHighlightModel(_initNode.GetInt("sync_currency_highlight", 0)));
            IsClampMigration = _initNode.GetBool("is_clamp_migration", false);
            _clampCoins = _initNode.GetLong("clamp_coins", 0L);
            ServerCommandModel = AddProperty("server_command", new ServerCommandModel(this, _initNode.TryGetNode("server_command")));
            IntDataItems = new IntDataItems(_initNode.TryGetNode("int_data_items"));
            SingleRatings = AddProperty("single_ratings", new SingleRatings("single_ratings", Context, _initNode.TryGetNode("single_ratings")));
            SingleChallenges = AddProperty("single_challenges", new SingleChallenges("single_challenges", Context, _initNode.TryGetNode("single_challenges")));
            RewardsBattlePassModel = AddProperty("single_battle_pass_rewards", new SingleRewardsBattlePassModel(Resources, Context.SyncModels.BattlePassModel, this));
            BattlerBattlerMissionModels = AddProperty("battler_missions", new ClientBattlerMissionModels(this, Context, _initNode.TryGetNode("battler_missions")));
            Settings = AddProperty("settings", new SettingsModel(BoolFlags));
            SideNotifications = AddProperty("notifications", new SideNotificationModel(Settings.NotificationsSettings, _tsNow, Context.ViewDescriptions.NotificationSettings));
            ZombieCatchingContracts = AddProperty("zombie_catching_contracts", new ZombieCatchingContractsModel("zombie_catching_contracts", Context, _initNode.TryGetNode("zombie_catching_contracts")));
            ZombieExplorationContracts = AddProperty("zombie_exploration_contracts", new ZombieExplorationContractsModel("zombie_exploration_contracts", Context, _initNode.TryGetNode("zombie_exploration_contracts")));
            PlayerStorages = AddProperty("player_storages", new PlayerStorageModels(_initNode.TryGetNode("player_storages")));
            BuffProgress = AddProperty("buff_progress", new BuffProgressModel(_initNode.TryGetNode("buff_progress")));
            RewardsWithChoice = AddProperty("rewards_with_choice", new RewardsWithChoiceModel(this, _initNode.TryGetNode("rewards_with_choice")));
            Stash = AddProperty("stash", new StashModel(_initNode.TryGetNode("stash"), Context));
            LocalTimersStorage = new LocalTimersStorage(Context);
            LocalTimersStorage.Init();
            EventModelStorage = new EventModelStorage(PlayerStorages, this, References.EventModelRules);
            EventModelStorage.Init();
            FrozenRewardsStorage = new FrozenRewardsStorage(PlayerStorages, this, References.FrozenRewards);
            FrozenRewardsStorage.Init();
            EventModelSystemProvider = new EventModelSystemProvider(this, EventModelStorage, References.EventModelRules);
            RegionalEncountersModelProvider = new RegionalEncountersModelProvider(References.EventModelRules, EventModelStorage);
            RegionalEncountersModelProvider.Activate();
            LocationGeneratorMediator = new LocationGeneratorMediator(Context.LoadManager);
            PointOfInterestProvider = new PointOfInterestProvider(Context, LocationGeneratorMediator);
            Rfm = AddProperty("rfm", new RfmModel(Context.References.Rfm, _initNode.TryGetNode("rfm")));
            RfmOffer = AddProperty("rfm_offer", new RfmOfferModel(this, Context.References.RfmOffers, GlobalMapMovement, _initNode.TryGetNode("rfm_offer")));
            SyncResourcesEventActions = new SyncResourcesEventActions(Context.References.SyncResourceEventActions, Context);
            SyncResourcesEventActions.Activate();
            DogsModel = AddProperty("dogs", new DogsModel(Context, _initNode.TryGetNode("dogs")));
            RobodogModel = AddProperty("robodog", new RobodogModel(Context, _initNode.TryGetNode("robodog")));
            CatsModel = AddProperty("cats", new CatsModel(this));
            CompanionsModel = AddProperty("companions", new CompanionsModel(_initNode.TryGetNode("companions")));
            Companions = new CompanionService(Context, CompanionsModel);
            Researches.Init(this);
            if (FirstLaunchTs == 0d)
            {
                FirstLaunchTs = TimeNow;
                if (_initEmptyCharacter)
                {
                    Character.Init(Name, TimeNow, 0, null, this, string.Empty);
                }
                Save();
            }
            OpponentNames = new Dictionary<string, string>();
            IDictionary<string, object> opponentNamesNode = _initNode.TryGetNode("opponent_names");
            if (opponentNamesNode.Count > 0)
            {
                foreach (KeyValuePair<string, object> pair in opponentNamesNode)
                {
                    OpponentNames[pair.Key] = pair.Value.ToString();
                }
            }
            else
            {
                int quarterCount = References.Names.Count / 4;
                OpponentNames["Enemy_Base_01_9"] = References.Names[UnityEngine.Random.Range(0, quarterCount)];
                OpponentNames["Enemy_Base_01_10"] = References.Names[UnityEngine.Random.Range(quarterCount, quarterCount * 2)];
                OpponentNames["Enemy_Base_01_11"] = References.Names[UnityEngine.Random.Range(quarterCount * 2, quarterCount * 3)];
                OpponentNames["Enemy_Base_02_59"] = References.Names[UnityEngine.Random.Range(quarterCount * 3, quarterCount * 4)];
                Save();
            }
            foreach (IResource resource in Resources.Values)
            {
                if (resource is RecoveryResource recoveryResource)
                {
                    _updateRecoveryResource.Add(recoveryResource);
                }
                else if (resource is ConsumableResource consumableResource)
                {
                    _updateConsumableResource.Add(consumableResource);
                }
            }
            RewardsBattlePassModel.AddListeners();
            VipModel = new VIPModel(this);
            ActsAndBunkers = AddProperty("acts_and_bunkers", new ActsAndBunkersModel(Context, _initNode.TryGetNode("acts_and_bunkers")));
            DailyLogin = AddProperty("daily_login", new DailyLoginModel(Context, _initNode.TryGetNode("daily_login")));
            WorkbenchFreeSkips = AddProperty("workbenches_free_skips", new WorkbenchFreeSkips(this, References.Workbenches, _initNode.TryGetNode("workbenches_free_skips")));
            PlayerWorkbenches = AddProperty("player_workbenches", new PlayerWorkbenchesModel(this, References, _initNode.TryGetNode("player_workbenches")));
            PlayerShops = AddProperty("player_shops", new PlayerShops(this, References.PlayerShops, _initNode.TryGetNode("player_shops")));
            ServerResourceHistoryContainer = AddProperty("server_resource_history_container", new ServerResourceHistoryContainer(_initNode.TryGetNode("server_resource_history_container")));
            SubscriptionsModel = AddProperty("subscriptions", new SubscriptionsModel(Context, _initNode.TryGetNode("subscriptions")));
            Effects = AddProperty("effects", new global::Assets.Core.Models.Effects.Effects(this, Context.References.Effects, _initNode.TryGetNode("effects")));
            NewPlayerBuff = AddProperty("new_player_buff", new NewPlayerBuffModel(this, References.NewPlayerBuffDescription, _initNode.TryGetNode("new_player_buff")));
            Effects.Changed += OnEffectsChanged;
            RegisterTagObserver = AddProperty("register_tag_observer", new RegisterTagRequirementObserverModel(this));
            NewMercenaries.Activate();
            Drone.Activate();
            СoopController.Activate();
            WorkbenchFreeSkips.Activate();
            SubscriptionsModel.Activate();
            DailyLogin.Activate();
            Effects.Init();
            RegisterTagObserver.Init();
            CompletedClanTournamentsModel.Init();
            ShopModel.Init(shopNode);
            NewPlayerBuff.Init();
            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                PcSettingsModels = new PcSettingsModels();
                PcSettingsModels.Init();
            }
            _initNode = null;
        }

        // PORTED_RVA: 0x5f99728
        public void InitAfterGameLoad()
        {
            BattlerModelController.Activate();
        }

        // PORTED_RVA: 0x5f99740
        public void InitParts(IEngine engine)
        {
            QuestsCollection.Init();
            TrophyRoad.Activate();
            SingleChallenges.Init();
            PlayerShops.Activate();
            EventModelSystemProvider.Activate();
            CatsModel.Activate();
            _resourceBindingsController = new ResourceBindingsController(Context);
            _resourceBindingsController.Activate();
            if (SingleChallenges.State != SingleChallengesStates.None)
            {
                ChallengesSystem challengesSystem = new ChallengesSystem();
                challengesSystem.Add(SingleChallenges);
                engine.Add(challengesSystem);
            }
            CommonRateSystem<IUpdated> calendarEventsSystem = new CommonRateSystem<IUpdated>("calendar_events", 10f);
            calendarEventsSystem.Add(EventCalendar);
            engine.Add(calendarEventsSystem);
            CommonRateSystem<IUpdated> playerShopsSystem = new CommonRateSystem<IUpdated>("player_shops", 1f);
            playerShopsSystem.Add(PlayerShops);
            engine.Add(playerShopsSystem);
            CommonRateSystem<IUpdated> subscriptionsSystem = new CommonRateSystem<IUpdated>("subscriptions", 1f);
            subscriptionsSystem.Add(SubscriptionsModel);
            engine.Add(subscriptionsSystem);
            CommonRateSystem<IUpdated> playerMechanicsSystem = new CommonRateSystem<IUpdated>("player_mechanics", 4f);
            playerMechanicsSystem.Add(new UpdatableAction(PlayerMechanicsUpdate));
            engine.Add(playerMechanicsSystem);
            CommonRateSystem<IUpdated> resourceBindingSystem = new CommonRateSystem<IUpdated>("resource_binding", 1f);
            resourceBindingSystem.Add(_resourceBindingsController);
            engine.Add(resourceBindingSystem);
            engine.Add(new CommonRateSystem<IUpdated>("common_rate_system", Application.targetFrameRate));
            GlobalMapMovement.Init();
        }

        // PORTED_RVA: 0x5f99e3c
        public bool CheckStateTrigger(string trigger)
        {
            return _stateTriggers.TryGetValue(trigger, out bool value) && value;
        }

        // PORTED_RVA: 0x5f99eb8
        public void AddStateTrigger(string trigger)
        {
            _stateTriggers[trigger] = true;
        }

        // PORTED_RVA: 0x5f99f14
        public void ClearStateTriggers()
        {
            _stateTriggers.Clear();
        }

        // PORTED_RVA: 0x5f99f64
        public void RemoveStateTrigger(string trigger)
        {
            _stateTriggers.Remove(trigger);
        }

        // PORTED_RVA: 0x5f99fbc
        public void Dispose()
        {
            SyncResourcesEventActions?.Deactivate();
            NewMercenaries.Deactivate();
            Drone.Deactivate();
            BattlerModelController.Deactivate();
            СoopController.Deactivate();
            TrophyRoad.Deactivate();
            WorkbenchFreeSkips.Deactivate();
            PlayerShops.Deactivate();
            EventModelSystemProvider.Deactivate();
            RegionalEncountersModelProvider.Deactivate();
            SubscriptionsModel.Deactivate();
            DailyLogin.Deactivate();
            RewardsBattlePassModel?.RemoveListeners();
            QuestsCollection?.Dispose();
            TempModelsCollection.Dispose();
            RfmOffer.Dispose();
            ShopModel.Dispose();
            _resourceBindingsController.Deactivate();
            RegisterTagObserver.Dispose();
            CompletedClanTournamentsModel.Dispose();
            CatsModel.Deactivate();
            NewPlayerBuff.Dispose();
        }

        // PORTED_RVA: 0x5f9a37c
        public void SetPersonSpecialInfo()
        {
            IsNHats = true;
            Save();
        }

        // PORTED_RVA: 0x5f9a388
        public void SetClamp(long clampCoins)
        {
            _clampCoins = clampCoins;
            IsClampMigration = true;
            Save();
        }

        // PORTED_RVA: 0x5f9a398
        public void SetDrops(int count, double dropsLastDropTs)
        {
            DropsCount = count;
            LastDropTs = dropsLastDropTs;
        }

        // PORTED_RVA: 0x5f9a3a4
        public void SetTransactions(int count, double lastTs)
        {
            TransactionsCount = count;
            LastTransactionTs = lastTs;
        }

        // PORTED_RVA: 0x5f9a3b0
        private void OnNameChanged(IProperty property)
        {
            Save();
        }

        // PORTED_RVA: 0x5f9a3b4
        public void SetRevive()
        {
            IsNeedRevive = true;
        }

        // PORTED_RVA: 0x5f9a3c0
        public void UnsetRevive()
        {
            IsNeedRevive = false;
        }

        // PORTED_RVA: 0x5f9a3c8
        public void ReviveCharacter()
        {
            IsNeedRevive = false;
            CharacterModel emptyCharacter = GetEmptyCharacterCopy();
            RespawnEffectsTransfer.Transfer(Character, emptyCharacter);
            Character = ChangeCharacter(emptyCharacter);
            foreach (IInventory inventory in GetReviveStash().InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        Character.Inventories.Add(cell.Stack);
                    }
                }
            }
            ClearReviveStash();
            OnCharacterUpdated?.Invoke();
        }

        // PORTED_RVA: 0x5f9b8a0
        public IInventories GetReviveStash()
        {
            return PlayerInventories.Get("revive_stash");
        }

        // PORTED_RVA: 0x5f9b8f4
        public void ClearReviveStash()
        {
            GetReviveStash().ClearCells();
        }

        // PORTED_RVA: 0x5f9b804
        public CharacterModel ChangeCharacter(CharacterModel character)
        {
            Character = SetProperty("character", character);
            NewPlayerBuff.AttachCharacter(character);
            return Character;
        }

        // PORTED_RVA: 0x5f9b9bc
        public CharacterModel SaveLastDeadCharacter()
        {
            LastDeadCharacter = Character;
            return LastDeadCharacter;
        }

        // PORTED_RVA: 0x5f9b9a0
        private void CallCharacterUpdated()
        {
            OnCharacterUpdated?.Invoke();
        }

        // PORTED_RVA: 0x5f9a910
        public CharacterModel GetEmptyCharacterCopy()
        {
            double gender = Character.Stats["gender"].GetAmount();
            double skinColor = Character.Stats["skin_color"].GetAmount();
            double hairColor = Character.Stats["hair_color"].GetAmount();
            double hair = Character.Stats["hair"].GetAmount();
            double beard = Character.Stats["beard"].GetAmount();
            double radiationNew = Character.Stats["radiation_new"].GetAmount();
            CharacterModel character = new CharacterModel("-1", Character.AvatarDescription, Context, EmptyRaw.Default, true, true);
            character.Init(Name, TimeNow, 0, null, this, string.Empty);
            character.Stats["gender"].SetAmount(gender);
            character.Stats["skin_color"].SetAmount(skinColor);
            character.Stats["hair_color"].SetAmount(hairColor);
            character.Stats["hair"].SetAmount(hair);
            character.Stats["beard"].SetAmount(beard);
            character.Stats["radiation_new"].SetAmount(radiationNew);
            foreach (KeyValuePair<string, CharacterSkin> pair in Character.Skins.CurrentSkins)
            {
                character.Skins.SetSkin(pair.Value.Description.Id, false);
            }
            return character;
        }

        // PORTED_RVA: 0x5f9b9e0
        private void PlayerMechanicsUpdate(double deltaTime)
        {
            foreach (ConsumableResource consumable in _updateConsumableResource)
            {
                consumable.Update(TimeNow);
            }
            foreach (RecoveryResource recovery in _updateRecoveryResource)
            {
                recovery.Update();
            }
            Character.ServerUpdate(TimeNow);
            if (!GlobalMapMovement.IsInsideLocation)
            {
                GlobalMapMovement.Update();
            }
            CompletedClanTournamentsModel.Update();
        }

        // PORTED_RVA: 0x5f98bd4
        public void Save()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5f9bb24
        public void SetPlayerName(string name)
        {
            _name.Value = name;
            OnSetPlayerName?.Invoke(name);
        }

        // PORTED_RVA: 0x5f9bbf8
        private void OnEffectsChanged(IEffects effects)
        {
            Save();
        }

        // PORTED_RVA: 0x5f98bd0
        public void SetFirstLaunch()
        {
            Save();
        }

        // PORTED_RVA: 0x5f9bbfc
        public void SetApplicationVersion(string version)
        {
            _applicationVersion = version;
        }

        // PORTED_RVA: 0x5f9bc0c
        public override void Serialize(ISerializeWriter writer)
        {
            GC.GetTotalMemory(false);
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("raw_data_version", _rawDataVersion);
            writer.NextValue();
            writer.WriteKeyValue("last_app_version", _applicationVersion);
            writer.NextValue();
            writer.WriteKeyValue("first_launch_ts", FirstLaunchTs);
            writer.NextValue();
            writer.WriteKeyValue("socket_uid", Uid);
            writer.NextValue();
            writer.WriteKeyValue("socket_auth", Auth);
            writer.NextValue();
            writer.WriteKeyValue("name", Name);
            writer.NextValue();
            writer.WriteKeyValue("character", Character);
            writer.NextValue();
            writer.WriteKeyValue("transport", Transport);
            writer.NextValue();
            writer.WriteKeyValue("collections", Collections);
            writer.NextValue();
            writer.WriteKeyValue("id_user", IdUser);
            writer.NextValue();
            writer.WriteKeyValue("resources", Resources);
            writer.NextValue();
            writer.WriteKeyValue("researches", Researches);
            writer.NextValue();
            writer.WriteKeyValue("global_map", GlobalMapMovement);
            writer.NextValue();
            writer.WriteKeyValue("builder", PlayerBuilderModel);
            writer.NextValue();
            writer.WriteKeyValue("traders", PlayerTraderModels);
            writer.NextValue();
            writer.WriteKeyValue("shop_inbox", ShopInbox);
            writer.NextValue();
            writer.WriteKeyValue("healer", PlayerHealerModel);
            writer.NextValue();
            writer.WriteKeyValue("server_name", ServerName);
            writer.NextValue();
            writer.WriteKeyValue("opponent_names", OpponentNames);
            writer.NextValue();
            writer.WriteKeyValue("last_save_ts", TimeNow);
            writer.NextValue();
            writer.WriteKeyValue("need_ban", IsNHats);
            writer.NextValue();
            writer.WriteKeyValue("is_clamp_migration", IsClampMigration);
            writer.NextValue();
            writer.WriteKeyValue("clamp_coins", _clampCoins);
            writer.NextValue();
            writer.WriteKeyValue("randoms", RandomModels);
            writer.NextValue();
            writer.WriteKeyValue("shop_dota_gachas", ShopDotaGachas);
            writer.NextValue();
            writer.WriteKeyValue("shop_cumulative_boxes", ShopCumulativeBoxes);
            writer.NextValue();
            writer.WriteKeyValue("player_inventories", PlayerInventories);
            writer.NextValue();
            writer.WriteKeyValue("player_workbenches", PlayerWorkbenches);
            writer.NextValue();
            writer.WriteKeyValue("versions", Versions);
            writer.NextValue();
            writer.WriteKeyValue("perks", Perks);
            writer.NextValue();
            writer.WriteKeyValue("perk_slots", PerkSlots);
            writer.NextValue();
            writer.WriteKeyValue("bool_flags", BoolFlags);
            writer.NextValue();
            writer.WriteKeyValue("gifts", Gifts);
            writer.NextValue();
            writer.WriteKeyValue("quests_new", QuestsCollection);
            writer.NextValue();
            writer.WriteKeyValue("weapon_mod_presets", WeaponModPresets);
            writer.NextValue();
            writer.WriteKeyValue("sync_location_inbox", SyncMailboxModel);
            writer.NextValue();
            writer.WriteKeyValue("sync_inbox_event_messages", SyncEventLettersModel);
            writer.NextValue();
            writer.WriteKeyValue("sync_black_list", BlackList);
            writer.NextValue();
            writer.WriteKeyValue("sync_new_contracts", SyncNewContractsModel);
            writer.NextValue();
            writer.WriteKeyValue("sync_business_minimap_icon", BusinessMinimapIconSaveModel);
            writer.NextValue();
            writer.WriteKeyValue("sync_currency_highlight", SyncCurrencyHighlightModel);
            writer.NextValue();
            writer.WriteKeyValue("server_command", ServerCommandModel);
            writer.NextValue();
            writer.WriteKeyValue("last_uid", UidComponent.Next);
            writer.NextValue();
            writer.WriteKeyValue("int_data_items", IntDataItems);
            writer.NextValue();
            writer.WriteKeyValue("single_ratings", SingleRatings);
            writer.NextValue();
            writer.WriteKeyValue("single_challenges", SingleChallenges);
            writer.NextValue();
            writer.WriteKeyValue("zombie_catching_contracts", ZombieCatchingContracts);
            writer.NextValue();
            writer.WriteKeyValue("zombie_exploration_contracts", ZombieExplorationContracts);
            writer.NextValue();
            writer.WriteKeyValue("player_storages", PlayerStorages);
            writer.NextValue();
            writer.WriteKeyValue("buff_progress", BuffProgress);
            writer.NextValue();
            writer.WriteKeyValue("rewards_with_choice", RewardsWithChoice);
            writer.NextValue();
            writer.WriteKeyValue("stash", Stash);
            writer.NextValue();
            writer.WriteKeyValue("rfm", Rfm);
            writer.NextValue();
            writer.WriteKeyValue("rfm_offer", RfmOffer);
            writer.NextValue();
            writer.WriteKeyValue("event_calendar", EventCalendar);
            writer.NextValue();
            writer.WriteKeyValue("acts_and_bunkers", ActsAndBunkers);
            writer.NextValue();
            writer.WriteKeyValue("battler_missions", BattlerBattlerMissionModels);
            writer.NextValue();
            writer.WriteKeyValue("daily_login", DailyLogin);
            writer.NextValue();
            writer.WriteKeyValue("trophy_road", TrophyRoad);
            writer.NextValue();
            writer.WriteKeyValue("workbenches_free_skips", WorkbenchFreeSkips);
            writer.NextValue();
            writer.WriteKeyValue("player_shops", PlayerShops);
            writer.NextValue();
            writer.WriteKeyValue("server_resource_history_container", ServerResourceHistoryContainer);
            writer.NextValue();
            writer.WriteKeyValue("dev_to_dev_hashcode", DevToDevHashCode);
            writer.NextValue();
            writer.WriteKeyValue("dogs", DogsModel);
            writer.NextValue();
            writer.WriteKeyValue("robodog", RobodogModel);
            writer.NextValue();
            writer.WriteKeyValue("companions", CompanionsModel);
            writer.NextValue();
            writer.WriteKeyValue("subscriptions", SubscriptionsModel);
            writer.NextValue();
            writer.WriteKeyValue("effects", Effects);
            if (ShopModel.HasValue)
            {
                writer.NextValue();
                writer.WriteKeyValue("shop", ShopModel);
            }
            writer.NextValue();
            if (NewPlayerBuff.HasValue)
            {
                writer.WriteKeyValue("new_player_buff", NewPlayerBuff);
                writer.NextValue();
            }
            writer.WriteKeyValue("seen_gifts_history", SeenGiftsHistory);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5f9fa74
        public void SetAuthSocket(string socketUid, IValue socketAuth)
        {
            Uid = socketUid;
            SocketAuth = socketAuth;
            Auth = Convert.ToBase64String(new EtfEncoder().Encode(SocketAuth));
            Save();
        }

        // PORTED_RVA: 0x5f9fb60
        public void SetServerId(string itemServerName)
        {
            ServerName = itemServerName;
            Save();
        }

        // PORTED_RVA: 0x5f9fb74
        public void RegularReward()
        {
            IActionDescription midnightReward = References.Actions["midnight_reward"];
            if (midnightReward.Check(this))
            {
                midnightReward.Make(this);
            }
            IActionDescription dailyReward = References.Actions["daily_reward"];
            if (dailyReward.Check(this))
            {
                dailyReward.Make(this);
            }
            IActionDescription seasonQuestsActivator = References.Actions["season_quests_activator"];
            if (seasonQuestsActivator.Check(this))
            {
                seasonQuestsActivator.Make(this);
            }
            foreach (string actionRewardId in References.ContentViews["sale_rewards"].ParamsNode.GetStringList("action_rewards"))
            {
                IActionDescription actionReward = References.Actions[actionRewardId];
                if (actionReward.Check(this))
                {
                    actionReward.Make(this);
                }
            }
            if (_gameLoaded)
            {
                return;
            }
            _gameLoaded = true;
            References.Rewards["load_single_game_reward"].Reward.Award(this);
        }

        // PORTED_RVA: 0x5fa02a0
        private void OnTagChanged(string oldBattleTag, string newBattleTag)
        {
            SetPlayerName(Context.SyncModels.UserModel.ClientTagModel.Name);
        }

        // PORTED_RVA: 0x5fa0448
        public double GetNowTs()
        {
            return _tsNow.Now;
        }

        // PORTED_RVA: 0x5fa04e8
        public void ShowNotificationMessage(Notify notify, string audio)
        {
            ShowNotification?.Invoke(notify, audio);
        }

        // PORTED_RVA: 0x5fa0528
        public void RfmCheckCategory(GameManager gameManager)
        {
            Rfm.CheckCategory(gameManager);
        }

        // PORTED_RVA: 0x5fa0540
        public void SetDevToDevVersion(int devToDevHashCode)
        {
            DevToDevHashCode = devToDevHashCode;
        }
    }
}
