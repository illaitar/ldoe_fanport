// PORTED_CLASS: Models.Entities.UserEntity
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Ecs.Strategy.Custom;
using Framework.Legacy.Ecs.String;
using Framework.Legacy.Resource.Limited;
using Framework.Legacy.Resource.Static;
using Models.CoinRevives;
using Models.Collection;
using Models.Entities.Debug;
using Models.Entities.Gifts;
using Models.Entities.PartyRoom;
using Models.Entities.Tournaments;
using Models.HealCounter;
using Models.Model.Analytics;
using Models.Model.Appearance;
using Models.Model.AppearanceDescription;
using Models.Model.Autopass.AutopassRewards;
using Models.Model.Bans;
using Models.Model.BattleBike;
using Models.Model.BattleDescription;
using Models.Model.BattleDestinationInfo;
using Models.Model.BattlePass;
using Models.Model.BattlePermissions;
using Models.Model.Battler.BattlerData;
using Models.Model.BoolModel;
using Models.Model.Buffs;
using Models.Model.BuilderShop;
using Models.Model.BuilderShopDescription;
using Models.Model.Business;
using Models.Model.Byte;
using Models.Model.CharacterDescription;
using Models.Model.ClanCreate;
using Models.Model.ClanDelete;
using Models.Model.ClanDescription;
using Models.Model.ClanInfo;
using Models.Model.Contracts.Contract;
using Models.Model.Contracts.Contracts;
using Models.Model.CraftRecipeBook;
using Models.Model.CraftRecipesPoolsGroup;
using Models.Model.CumulativePackDescription;
using Models.Model.CumulativePacks;
using Models.Model.DailyGift;
using Models.Model.DailyShop;
using Models.Model.DeathReason;
using Models.Model.DescribedLong;
using Models.Model.DormitoryRent;
using Models.Model.Drone;
using Models.Model.Friends;
using Models.Model.Furniture;
using Models.Model.FurnitureDescription;
using Models.Model.Gacha;
using Models.Model.HybridStorageModel;
using Models.Model.Inbox;
using Models.Model.InboxMigration;
using Models.Model.InboxTransferItems;
using Models.Model.Int;
using Models.Model.Inventories;
using Models.Model.Inventory;
using Models.Model.InventoryItem;
using Models.Model.ItemsCollection;
using Models.Model.Long;
using Models.Model.MapPoint;
using Models.Model.MapTransport;
using Models.Model.Marks;
using Models.Model.Mercenaries;
using Models.Model.PrimitiveBuilder;
using Models.Model.PrimitiveBuilder.PrimitiveWorkbenches;
using Models.Model.PurchaseIntents;
using Models.Model.PvpRewardsLine;
using Models.Model.QuickRatingGroup;
using Models.Model.QuickRatingTier;
using Models.Model.RentalPlanDescription;
using Models.Model.RentedOutStorage;
using Models.Model.RentedStorage;
using Models.Model.RequestedClan;
using Models.Model.RewardsBox;
using Models.Model.SelectedSkin;
using Models.Model.SkinGroup;
using Models.Model.SlotWorkbench;
using Models.Model.SlotWorkbenchEntities;
using Models.Model.SlotWorkbenchesLimits;
using Models.Model.SlumDescription;
using Models.Model.SlumTask;
using Models.Model.StallSkins;
using Models.Model.StringDualDictionary;
using Models.Model.Subscription;
using Models.Model.Tag;
using Models.Model.Transaction;
using Models.Model.TrophyRoad;
using Models.Model.UnlockedSkins;
using Models.Model.ValueModel;
using Models.Model.WorkbenchSlot;

namespace Models.Entities
{
    public class UserEntity : Entity<IEntityDescription>, IUserEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private static readonly IStrategy _hybridStorageStrategy;
        private readonly BoolModel SettingTagNoCooldown;
        private readonly ILong Ts;
        private readonly ILong Version;
        private readonly ILong MigrationVersion;
        private readonly ILong LastFriendsIndex;
        private readonly IStringDualDictionary FriendsIndexes;
        private readonly IBoolModel IndexReceived;
        private readonly ILong RegisterTagTs;
        private readonly IInventories Inventories;
        private readonly IBoolModel ClanRequestStarted;
        private readonly IClanCreate ClanCreate;
        private readonly IClanDelete ClanDelete;
        private readonly IBoolModel DeathMark;
        private readonly ISelectedModel<IBattleDescription> PreviousBattle;
        private readonly IBoolModel IsSync;
        private readonly IModels<IGacha> Gachas;
        private readonly IInboxTransferItems InboxTransfer;
        private readonly ILong InboxVersion;
        private readonly ILong CumulativePackPointsExternalDiff;
        private readonly IBuffs PersonalBuffs;
        private readonly ILong PersonalBuffsVersion;
        private readonly IBuffs ClanBuffs;
        private readonly ILong ClanBuffsVersion;
        private readonly ILong FreeInboxItemsTs;
        private readonly IModels<IDescribedLong> Longs;
        private readonly IItemsCollections ItemsCollections;
        private readonly ILong BlobTs;
        private readonly IWorkbenchSlotsComponent WorkbenchSlotsComponent;
        private readonly IInboxMigration BattleInboxMigration;
        private readonly IInboxMigration InboxMigration;
        private readonly IByte PreviousBattleType;
        private readonly IValueModel PlayerBattleData;
        private readonly IBoolModel IsPlayerBattleDataInUser;
        private readonly IString PlayerBattleDataDestination;
        private readonly ICraftRecipesPoolsGroup CraftRecipePools;
        private readonly IModels<IRentedStorage> RentedStorages;
        private readonly IInt CurrentBattleSlot;
        private readonly IInt CurrentBattleSlotVersion;
        private readonly IHealCounter HealCounter;
        private readonly IInt BattleQuickRatingScore;
        private readonly IInt BattleQuickRatingScoreDiff;
        private readonly ILong SilverHelpTs;
        private readonly ILong PreviousHomeTs;
        private readonly IBattleBike BattleBike;
        private readonly IFurniture BattleFurniture;
        private readonly IBattleDestinationInfo ApartmentBattle;
        private readonly IInt ApartmentOccupancy;
        private readonly IByte CurrentApartmentBattlePlayerType;
        private readonly ILong LastRentedOutTs;
        private readonly IBoolModel IsDormitoryWasAccessed;
        private readonly IBoolModel IsClanWasAccessed;
        private readonly IInt PvpRewardsLinePoints;
        private readonly IInt PvpRewardsLinePointsDiff;
        private readonly ILong ChatMuteTs;
        private readonly PurchaseIntents PurchaseIntents;
        private readonly ICompletedClanTournaments CompletedClanTournaments;
        private readonly IAdminCompletedClanTournamentsRequests AdminCompleteClanTournamentsRequests;
        private readonly OutgoingGifts OutgoingGifts;
        private readonly IInt MaxLocationComplexity;
        private readonly MetaInfo MetaInfo;

        // PORTED_RVA: 0x8c3d74c
        public IModels<ITransactions> Transactions { get; }

        // PORTED_RVA: 0x8c3d754
        public IModels<ITransactions> UnusedTransactions { get; }

        // PORTED_RVA: 0x8c3d75c
        public ITagModel Tag { get; }

        // PORTED_RVA: 0x8c3d764
        public IModels<IString> Strings { get; }

        // PORTED_RVA: 0x8c3d76c
        public IFriends Friends { get; }

        // PORTED_RVA: 0x8c3d774
        public IBoolModel SettingTag { get; }

        // PORTED_RVA: 0x8c3d77c
        public ILong TagTs { get; }

        // PORTED_RVA: 0x8c3d784
        public IResource Health { get; }

        // PORTED_RVA: 0x8c3d78c
        public IClanInfo ClanInfo { get; }

        // PORTED_RVA: 0x8c3d794
        public IRequestedClan RequestedClan { get; }

        // PORTED_RVA: 0x8c3d79c
        public ILong ClanEnterTs { get; }

        // PORTED_RVA: 0x8c3d7a4
        public IInt ClanExitCountWithoutPenalty { get; }

        // PORTED_RVA: 0x8c3d7ac
        public IDeathReason DeathReason { get; }

        // PORTED_RVA: 0x8c3d7b4
        public IString KillerName { get; }

        // PORTED_RVA: 0x8c3d7bc
        public ILong ExpBonus { get; }

        // PORTED_RVA: 0x8c3d7c4
        public ISelectedModel<IBattleDescription> CurrentBattle { get; }

        // PORTED_RVA: 0x8c3d7cc
        public ILong Index { get; }

        // PORTED_RVA: 0x8c3d7d4
        public ILong Port { get; }

        // PORTED_RVA: 0x8c3d7dc
        public IResource Hunger { get; }

        // PORTED_RVA: 0x8c3d7e4
        public IResource Thirst { get; }

        // PORTED_RVA: 0x8c3d7ec
        public IResource UrineLevel { get; }

        // PORTED_RVA: 0x8c3d7f4
        public IResource DirtyLevel { get; }

        // PORTED_RVA: 0x8c3d7fc
        public ISelectedModel<IMapPointDescription> CurrentPoint { get; }

        // PORTED_RVA: 0x8c3d804
        public ISelectedModel<IMapPointDescription> TargetPoint { get; }

        // PORTED_RVA: 0x8c3d80c
        public ISelectedModel<IMapTransportDescription> Transport { get; }

        // PORTED_RVA: 0x8c3d814
        public ILong MapStartTs { get; }

        // PORTED_RVA: 0x8c3d81c
        public ILong MapEndTs { get; }

        // PORTED_RVA: 0x8c3d824
        public IModels<IResource> Resources { get; }

        // PORTED_RVA: 0x8c3d82c
        public IInbox Inbox { get; }

        // PORTED_RVA: 0x8c3d834
        public ILong CumulativePackPointsDiff { get; }

        // PORTED_RVA: 0x8c3d83c
        public ICumulativePacks CumulativePacks { get; }

        // PORTED_RVA: 0x8c3d844
        public IString Dormitory { get; }

        // PORTED_RVA: 0x8c3d84c
        public IAutopassRewards AutopassRewards { get; }

        // PORTED_RVA: 0x8c3d854
        public IDormitoryRent DormitoryRent { get; }

        // PORTED_RVA: 0x8c3d85c
        public IBoolModel IsSlums { get; }

        // PORTED_RVA: 0x8c3d864
        public IModels<IMapPoint> MapPoints { get; }

        // PORTED_RVA: 0x8c3d86c
        public ISlumTask SlumTask { get; }

        // PORTED_RVA: 0x8c3d874
        public IAppearance Appearance { get; }

        // PORTED_RVA: 0x8c3d87c
        public IModels<ISelectedSkin> Skins { get; }

        // PORTED_RVA: 0x8c3d884
        public IModels<IUnlockedSkins> UnlockedSkins { get; }

        // PORTED_RVA: 0x8c3d88c
        public IWorkbenchSlots WorkbenchSlots { get; }

        // PORTED_RVA: 0x8c3d894
        public ILong SlotWorkbenchEntitiesIndex { get; }

        // PORTED_RVA: 0x8c3d89c
        public ISlotWorkbenchEntities SlotWorkbenchEntities { get; }

        // PORTED_RVA: 0x8c3d8a4
        public ISlotWorkbenchesLimits SlotWorkbenchesLimits { get; }

        // PORTED_RVA: 0x8c3d8ac
        public IInt TransactionSum { get; }

        // PORTED_RVA: 0x8c3d8b4
        public ILong MetroTs { get; }

        // PORTED_RVA: 0x8c3d8bc
        public IByte CurrentBattleType { get; }

        // PORTED_RVA: 0x8c3d8c4
        public ILong DormitoryRentFailedTs { get; }

        // PORTED_RVA: 0x8c3d8cc
        public ICraftRecipeBook CraftRecipeBook { get; }

        // PORTED_RVA: 0x8c3d8d4
        public ILong QuickRatingCooldownTs { get; }

        // PORTED_RVA: 0x8c3d8dc
        public IBoolModel IsQuickRatingAvailable { get; }

        // PORTED_RVA: 0x8c3d8e4
        public IQuickRatingGroup QuickRatingGroup { get; }

        // PORTED_RVA: 0x8c3d8ec
        public IBusiness Business { get; }

        // PORTED_RVA: 0x8c3d8f4
        public IStallSkins StallSkins { get; }

        // PORTED_RVA: 0x8c3d8fc
        public IBattlePass BattlePass { get; }

        // PORTED_RVA: 0x8c3d904
        public IContracts Contracts { get; }

        // PORTED_RVA: 0x8c3d90c
        public ISelectedModel<IQuickRatingTierDescription> QuickRatingTier { get; }

        // PORTED_RVA: 0x8c3d914
        public IModels<IRewardsBox> RewardsBoxes { get; }

        // PORTED_RVA: 0x8c3d91c
        public ILong DailyShopPeriod { get; }

        // PORTED_RVA: 0x8c3d924
        public IDailyShop DailyShop { get; }

        // PORTED_RVA: 0x8c3d92c
        public IDailyGift DailyGift { get; }

        // PORTED_RVA: 0x8c3d934
        public IFurniture Furniture { get; }

        // PORTED_RVA: 0x8c3d93c
        public IBuilderShop BuilderShop { get; }

        // PORTED_RVA: 0x8c3d944
        public IModels<IUnlockedSkins> RoomSkins { get; }

        // PORTED_RVA: 0x8c3d94c
        public IBattlePermissions ApartmentPermissions { get; }

        // PORTED_RVA: 0x8c3d954
        public IInt ApartmentGradeIndex { get; }

        // PORTED_RVA: 0x8c3d95c
        public IInt ApartmentLikes { get; }

        // PORTED_RVA: 0x8c3d964
        public IModels<IRentedOutStorage> RentedOutStorages { get; }

        // PORTED_RVA: 0x8c3d96c
        public IInt RentedStoragesIncome { get; }

        // PORTED_RVA: 0x8c3d974
        public IPvpRewardsLine PvpRewardsLine { get; }

        // PORTED_RVA: 0x8c3d97c
        public ITagModel ApartmentOwnerTag { get; }

        // PORTED_RVA: 0x8c3d984
        public HybridStorageModel HybridStorageModel { get; }

        // PORTED_RVA: 0x8c3d98c
        public PrimitiveBuilderModel PrimitiveBuilderModel { get; }

        // PORTED_RVA: 0x8c3d994
        public IMercenaries Mercenaries { get; }

        // PORTED_RVA: 0x8c3d99c
        public IBattlerModel BattlerModel { get; }

        // PORTED_RVA: 0x8c3d9a4
        public PrimitiveWorkbenchCollection PrimitiveWorkbenchCollection { get; }

        // PORTED_RVA: 0x8c3d9ac
        public Drone Drone { get; }

        // PORTED_RVA: 0x8c3d9b4
        public Marks Marks { get; }

        // PORTED_RVA: 0x8c3d9bc
        public BansModel Bans { get; }

        // PORTED_RVA: 0x8c3d9c4
        public ITrophyRoad TrophyRoad { get; }

        // PORTED_RVA: 0x8c3d9cc
        public AnalyticsResourceHistoryContainer AnalyticsResourceHistoryContainer { get; }

        // PORTED_RVA: 0x8c3d9d4
        public IInt PurchaseIntentsIndex { get; }

        // PORTED_RVA: 0x8c3d9dc
        public ISubscriptions Subscriptions { get; }

        // PORTED_RVA: 0x8c3d9e4
        public UserParty Party { get; }

        // PORTED_RVA: 0x8c3d9ec
        public IncomingGifts IncomingGifts { get; }

        // PORTED_RVA: 0x8c3d9f4
        public CoinRevivesInfo CoinRevivesInfo { get; }

        // PORTED_RVA: 0x8c3d9fc
        public ILong MaxSyncVersion { get; }

        // PORTED_RVA: 0x8c3da04
        static UserEntity()
        {
            _hybridStorageStrategy = new DefinitionsStrategy(
                new Dictionary<Definition, IStrategy>
                {
                    {
                        Definition.Client,
                        new ExceptStrategy(new string[]
                        {
                            "outgoing_gifts",
                            "versioned_requests_version",
                            "setting_tag_no_cd"
                        })
                    }
                },
                AllKeysStrategy.Instance);
        }

        // PORTED_RVA: 0x8c2ed68
        public UserEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var allKeysStrategy = new AllKeysStrategy();
            var clientResourcesKeys = new List<string>
            {
                "coins",
                "sync_coins",
                "energy",
                "sync_energy",
                "energy_drinks",
                "resources_version",
                "cumulative_packs",
                "cumulative_pack_limit",
                "cumulative_pack_points",
                "auto_tokens",
                "free_water",
                "free_food",
                "silver",
                "gold",
                "metro_0",
                "metro_1",
                "metro_free",
                "quick_rating_limit",
                "sync_auto_tokens",
                "platinum",
                "apartment_0",
                "apartment_1",
                "vip_wheel_spins",
                "vip_points",
                "end_vip_ts",
                "new_base_screws",
                "new_base_antenna",
                "new_base_iron_wire",
                "new_base_asbestos",
                "new_base_spark_plug",
                "mercenary_currency",
                "new_base_pine_beam",
                "new_base_sawdust",
                "new_base_iron_billet",
                "new_base_iron_sheet",
                "new_base_slate",
                "new_base_iron_pipe",
                "new_base_aluminium_cable",
                "new_base_iron_parts",
                "new_base_motor_oil",
                "new_base_hose",
                "new_base_pulley",
                "new_base_resin",
                "new_base_pine_frame",
                "new_base_chipboard",
                "new_base_pine_parts",
                "new_base_oak_beam",
                "new_base_rubble",
                "new_base_copper_billet",
                "new_base_copper_wire",
                "new_base_iron_rod",
                "new_base_iron_frame",
                "new_base_oak_frame",
                "new_base_rotor",
                "new_base_coil",
                "coop_keys",
                "new_base_drone_parts",
                "ad_impressions",
                "blob_version",
                "motel_coop_score_christmas_2025_distributed",
                "motel_refresh_location_limit_christmas_2025_distributed",
                "motel_coop_keys_christmas_2025_distributed",
                "motel_coop_score_chinese_2026_distributed",
                "motel_refresh_location_limit_chinese_2026_distributed",
                "motel_coop_keys_chinese_2026_distributed",
                "motel_coop_score_distributed",
                "motel_refresh_location_limit_distributed",
                "shelter_alpha_coop_score_christmas_2025_distributed",
                "shelter_alpha_refresh_location_limit_christmas_2025_distributed",
                "shelter_alpha_coop_keys_christmas_2025_distributed",
                "shelter_alpha_coop_score_chinese_2026_distributed",
                "shelter_alpha_refresh_location_limit_chinese_2026_distributed",
                "shelter_alpha_coop_keys_chinese_2026_distributed",
                "shelter_alpha_coop_score_distributed",
                "shelter_alpha_refresh_location_limit_distributed",
                "farm_coop_score_christmas_2025_distributed",
                "farm_refresh_location_limit_christmas_2025_distributed",
                "farm_coop_keys_christmas_2025_distributed",
                "farm_coop_score_chinese_2026_distributed",
                "farm_refresh_location_limit_chinese_2026_distributed",
                "farm_coop_keys_chinese_2026_distributed",
                "farm_coop_score_distributed",
                "farm_refresh_location_limit_distributed",
                "factory_coop_score_christmas_2025_distributed",
                "factory_refresh_location_limit_christmas_2025_distributed",
                "factory_coop_keys_christmas_2025_distributed",
                "factory_coop_score_chinese_2026_distributed",
                "factory_refresh_location_limit_chinese_2026_distributed",
                "factory_coop_keys_chinese_2026_distributed",
                "factory_coop_score_distributed",
                "factory_refresh_location_limit_distributed",
                "transport_hub_coop_score_christmas_2025_distributed",
                "transport_hub_refresh_location_limit_christmas_2025_distributed",
                "transport_hub_coop_keys_christmas_2025_distributed",
                "transport_hub_coop_score_chinese_2026_distributed",
                "transport_hub_refresh_location_limit_chinese_2026_distributed",
                "transport_hub_coop_keys_chinese_2026_distributed",
                "transport_hub_coop_score_distributed",
                "transport_hub_refresh_location_limit_distributed",
                "police_department_coop_score_christmas_2025_distributed",
                "police_department_refresh_location_limit_christmas_2025_distributed",
                "police_department_coop_keys_christmas_2025_distributed",
                "police_department_coop_score_chinese_2026_distributed",
                "police_department_refresh_location_limit_chinese_2026_distributed",
                "police_department_coop_keys_chinese_2026_distributed",
                "police_department_coop_score_distributed",
                "police_department_refresh_location_limit_distributed",
                "new_year_2024_factory_coop_score_christmas_2025_distributed",
                "new_year_2024_factory_refresh_location_limit_christmas_2025_distributed",
                "new_year_2024_factory_coop_keys_christmas_2025_distributed",
                "new_year_2024_junkyard_coop_score_christmas_2025_distributed",
                "new_year_2024_junkyard_refresh_location_limit_christmas_2025_distributed",
                "new_year_2024_junkyard_coop_keys_christmas_2025_distributed",
                "halloween_2026_cultist_raid_base_coop_score_limit_distributed",
                "black_friday_2026_black_market_currency",
                "black_friday_2026_vip_points_progress",
                "black_friday_2026_coins_spent_progress",
                "black_friday_2026_auto_tokens_spent_progress",
                "coin_revive_daily_count"
            };
            var minClientVersionExceptKeys = new HashSet<string>
            {
                "black_friday_2026_black_market_currency",
                "black_friday_2026_vip_points_progress",
                "black_friday_2026_coins_spent_progress",
                "black_friday_2026_auto_tokens_spent_progress",
                "coin_revive_daily_count"
            };
            var resourcesStrategies = new Dictionary<string, IStrategy>
            {
                { "all", allKeysStrategy },
                { "database", allKeysStrategy },
                {
                    "client",
                    new CompositeAndStrategy(new IStrategy[]
                    {
                        new KeysStrategy(clientResourcesKeys),
                        new MinClientVersionExceptStrategy(22, minClientVersionExceptKeys)
                    })
                }
            };
            var resourcesStrategy = new DefinitionStrategy(new SimpleDictionaryCollection<IStrategy>(resourcesStrategies));

            var references = context.References;
            var shopActions = references.Get<IShopActionDescription>("shop_actions");
            var strings = references.Get<IStringDescription>("strings");
            var tags = references.Get<ITagDescription>("tags");
            var resources = references.Get<IResourceDescription>("resources");
            var clans = references.Get<IClanDescription>("clans");
            var inboxDescriptions = references.Get<IInboxDescription>("inbox");
            var gachas = references.Get<IGachaDescription>("gachas");
            var cumulativePackDescriptions = references.Get<ICumulativePackDescription>("cumulative_packs");
            var dormitoryRentDescriptions = references.Get<IDormitoryRentDescription>("dormitory_rent");
            var mapPoints = references.Get<IMapPointDescription>("map_points");
            var slums = references.Get<ISlumDescription>("slums");
            var longs = references.Get<ILongDescription>("longs");
            var selfItemsCollections = references.Get<IItemsCollectionDescription>("self_items_collections");
            var dailyShops = references.Get<IDailyShopDescription>("daily_shop");
            var furniture = references.Get<IFurnitureDescription>("furniture");
            var battles = references.Get<IBattleDescription>("battles");
            var mapPointsForSelected = references.Get<IMapPointDescription>("map_points");
            var mapTransports = references.Get<IMapTransportDescription>("map_transports");
            var resourcesForProxy = references.Get<IResourceDescription>("resources");
            var killerStrings = references.Get<IStringDescription>("strings");
            var inventories = references.Get<IInventoryDescription>("inventories");
            var appearanceDescriptions = references.Get<IAppearanceDescription>("appearance");
            var skins = references.Get<ISkinGroupDescription>("skins");
            var workbenchSlots = references.Get<IWorkbenchSlotDescription>("workbench_slots");
            var characters = references.Get<ICharacterDescription>("characters");
            var entities = references.Get<IEntityDescription>("entities");
            var slotWorkbenches = references.Get<ISlotWorkbenchDescription>("slot_workbenches");
            var craftRecipeBooks = references.Get<ICraftRecipeBookDescription>("craft_recipe_book");
            var craftRecipesPoolsGroups = references.Get<ICraftRecipesPoolsGroupDescription>("craft_recipes_pools_groups");
            var rentedStorages = references.Get<IRentedStorageDescription>("rented_storages");
            var inventoryItems = references.Get<IInventoryItemDescription>("inventory_items");
            var quickRatingTiers = references.Get<IQuickRatingTierDescription>("quick_rating_tiers");
            var rewardsBoxes = references.Get<IRewardsBoxDescription>("rewards_boxes");
            var battlePasses = references.Get<IBattlePassDescription>("battle_passes");
            var contracts = references.Get<IContractDescription>("contracts");
            var dailyGifts = references.Get<IDailyGiftDescription>("daily_gifts");
            var builderShops = references.Get<IBuilderShopDescription>("builder_shop");
            var roomSkins = references.Get<ISkinGroupDescription>("room_skins");
            var businesses = references.Get<IBusinessDescription>("businesses");
            var rentalPlans = references.Get<IRentalPlanDescription>("rental_plans");
            var pvpRewardsLines = references.Get<IPvpRewardsLineDescription>("pvp_rewards_lines");

            var stringsProxy = new ProxyCollection<IStringDescription>(strings, new List<string>
            {
                "temp_tag_name",
                "clan",
                "clan_name",
                "current_room",
                "current_cluster",
                "host",
                "token",
                "found_source_role",
                "found_source_destination",
                "current_source_role",
                "current_source_destination",
                "current_metro_name"
            });
            var inventoriesProxy = new ProxyCollection<IInventoryDescription>(inventories, new List<string>
            {
                "backpack",
                "equip",
                "garage_box_0",
                "rented_storage_0",
                "rented_storage_1",
                "bike"
            });
            var resourcesProxy = new ProxyCollection<IResourceDescription>(resourcesForProxy, new List<string>
            {
                "coins",
                "coins_limit",
                "battle_pass_choose_one_premium_coins_limit",
                "battle_pass_plus_choose_one_premium_coins_limit",
                "battle_pass_plus_choose_one_premium_auto_tokens_limit",
                "coins_daily_limit",
                "premium_battle_pass_coins_limit",
                "premium_battle_pass_energy_drinks_limit",
                "halloween_battle_pass_coins_limit",
                "halloween_battle_pass_energy_drinks_limit",
                "odd_coins_limit",
                "even_coins_limit",
                "odd_energy_drinks_limit",
                "even_energy_drinks_limit",
                "even_auto_tokens_limit",
                "energy",
                "sync_energy",
                "energy_ads",
                "energy_drinks",
                "energy_drinks_limit",
                "resources_version",
                "cumulative_packs",
                "cumulative_pack_limit",
                "cumulative_pack_points",
                "auto_tokens",
                "auto_tokens_limit",
                "odd_auto_tokens_limit",
                "free_water",
                "free_food",
                "silver",
                "silver_external_diff",
                "silver_external_returned_diff",
                "gold",
                "gold_external_diff",
                "gold_external_returned_diff",
                "metro_0",
                "metro_1",
                "metro_free",
                "quick_rating_limit",
                "sync_auto_tokens",
                "silver_fix",
                "sync_coins",
                "sync_coins_external_diff",
                "sync_coins_external_returned_diff",
                "contracts_update",
                "contracts_cancel",
                "silver_limit",
                "gold_limit",
                "sync_coins_limit",
                "sync_auto_tokens_limit",
                "platinum",
                "platinum_external_diff",
                "platinum_external_returned_diff",
                "apartment_0",
                "apartment_1",
                "loot_furniture",
                "vip_wheel_spins",
                "vip_points",
                "end_vip_ts",
                "new_base_screws",
                "new_base_antenna",
                "new_base_iron_wire",
                "new_base_asbestos",
                "new_base_spark_plug",
                "mercenary_currency",
                "new_base_pine_beam",
                "new_base_sawdust",
                "new_base_iron_billet",
                "new_base_iron_sheet",
                "new_base_slate",
                "new_base_iron_pipe",
                "new_base_aluminium_cable",
                "new_base_iron_parts",
                "new_base_motor_oil",
                "new_base_hose",
                "new_base_pulley",
                "new_base_resin",
                "new_base_pine_frame",
                "new_base_chipboard",
                "new_base_pine_parts",
                "new_base_oak_beam",
                "new_base_rubble",
                "new_base_copper_billet",
                "new_base_copper_wire",
                "new_base_iron_rod",
                "new_base_iron_frame",
                "new_base_oak_frame",
                "new_base_rotor",
                "new_base_coil",
                "coop_keys",
                "recipe_dock_station_is_crafted",
                "new_base_drone_parts",
                "ad_impressions",
                "blob_version",
                "motel_coop_score_christmas_2025_distributed",
                "motel_refresh_location_limit_christmas_2025_distributed",
                "motel_coop_keys_christmas_2025_distributed",
                "motel_coop_score_chinese_2026_distributed",
                "motel_refresh_location_limit_chinese_2026_distributed",
                "motel_coop_keys_chinese_2026_distributed",
                "motel_coop_score_distributed",
                "motel_refresh_location_limit_distributed",
                "shelter_alpha_coop_score_christmas_2025_distributed",
                "shelter_alpha_refresh_location_limit_christmas_2025_distributed",
                "shelter_alpha_coop_keys_christmas_2025_distributed",
                "shelter_alpha_coop_score_chinese_2026_distributed",
                "shelter_alpha_refresh_location_limit_chinese_2026_distributed",
                "shelter_alpha_coop_keys_chinese_2026_distributed",
                "shelter_alpha_coop_score_distributed",
                "shelter_alpha_refresh_location_limit_distributed",
                "farm_coop_score_christmas_2025_distributed",
                "farm_refresh_location_limit_christmas_2025_distributed",
                "farm_coop_keys_christmas_2025_distributed",
                "farm_coop_score_chinese_2026_distributed",
                "farm_refresh_location_limit_chinese_2026_distributed",
                "farm_coop_keys_chinese_2026_distributed",
                "farm_coop_score_distributed",
                "farm_refresh_location_limit_distributed",
                "factory_coop_score_christmas_2025_distributed",
                "factory_refresh_location_limit_christmas_2025_distributed",
                "factory_coop_keys_christmas_2025_distributed",
                "factory_coop_score_chinese_2026_distributed",
                "factory_refresh_location_limit_chinese_2026_distributed",
                "factory_coop_keys_chinese_2026_distributed",
                "factory_coop_score_distributed",
                "factory_refresh_location_limit_distributed",
                "transport_hub_coop_score_christmas_2025_distributed",
                "transport_hub_refresh_location_limit_christmas_2025_distributed",
                "transport_hub_coop_keys_christmas_2025_distributed",
                "transport_hub_coop_score_chinese_2026_distributed",
                "transport_hub_refresh_location_limit_chinese_2026_distributed",
                "transport_hub_coop_keys_chinese_2026_distributed",
                "transport_hub_coop_score_distributed",
                "transport_hub_refresh_location_limit_distributed",
                "police_department_coop_score_christmas_2025_distributed",
                "police_department_refresh_location_limit_christmas_2025_distributed",
                "police_department_coop_keys_christmas_2025_distributed",
                "police_department_coop_score_chinese_2026_distributed",
                "police_department_refresh_location_limit_chinese_2026_distributed",
                "police_department_coop_keys_chinese_2026_distributed",
                "police_department_coop_score_distributed",
                "police_department_refresh_location_limit_distributed",
                "new_year_2024_factory_coop_score_christmas_2025_distributed",
                "new_year_2024_factory_refresh_location_limit_christmas_2025_distributed",
                "new_year_2024_factory_coop_keys_christmas_2025_distributed",
                "new_year_2024_junkyard_coop_score_christmas_2025_distributed",
                "new_year_2024_junkyard_refresh_location_limit_christmas_2025_distributed",
                "new_year_2024_junkyard_coop_keys_christmas_2025_distributed",
                "halloween_2026_cultist_raid_base_coop_score_limit_distributed",
                "black_friday_2026_black_market_currency",
                "black_friday_2026_vip_points_progress",
                "black_friday_2026_coins_spent_progress",
                "black_friday_2026_auto_tokens_spent_progress",
                "coin_revive_daily_count"
            });
            var skinsProxy = new ProxyCollection<ISkinGroupDescription>(skins, new List<string>
            {
                "backpack",
                "underwear"
            });

            var tagDescription = tags["0"];
            var healthDescription = resources.Get<IStaticResourceDescription>("health");
            var clanDescription = clans["0"];
            var hungerDescription = resources.Get<ILimitedResourceDescription>("hunger");
            var thirstDescription = resources.Get<ILimitedResourceDescription>("thirst");
            var urineLevelDescription = resources.Get<ILimitedResourceDescription>("urine_level");
            var dirtyLevelDescription = resources.Get<ILimitedResourceDescription>("dirty_level");
            var inboxDescription = inboxDescriptions["0"];
            var cumulativePackDescription = cumulativePackDescriptions["0"];
            var identifierDescription = strings["identifier"];
            var dormitoryRentDescription = dormitoryRentDescriptions["0"];
            var slumDescription = slums["0"];
            var appearanceDescription = appearanceDescriptions["0"];
            var craftRecipeBookDescription = craftRecipeBooks["0"];
            var craftRecipesPoolsGroupDescription = craftRecipesPoolsGroups["0"];
            var battlePassDescription = battlePasses["0"];
            var dailyShopDescription = dailyShops["0"];
            var dailyGiftDescription = dailyGifts["0"];
            var builderShopDescription = builderShops["0"];
            var businessDescription = businesses["0"];
            var pvpRewardsLineDescription = pvpRewardsLines["0"];
            var tagNameDescription = killerStrings["tag_name"];

            Transactions = AddProperty(new LazyModels<IShopActionDescription, ITransactions>("transactions", this, shopActions, allKeysStrategy));
            UnusedTransactions = AddProperty(new LazyModels<IShopActionDescription, ITransactions>("unused_transactions", this, shopActions, allKeysStrategy));
            Ts = AddProperty(new Long("ts", this));
            Version = AddProperty(new Long("version", this));
            MigrationVersion = AddProperty(new Long("migration_version", this));
            Tag = AddProperty(new TagModel("tag", this, tagDescription));
            Strings = AddProperty(new LazyModels<IStringDescription, IString>("str", this, stringsProxy, allKeysStrategy));
            Friends = AddProperty(new Friends("friends", this, tagDescription));
            LastFriendsIndex = AddProperty(new Long("last_index", this));
            FriendsIndexes = AddProperty(new StringDualDictionary("friends_indexes", this));
            SettingTag = AddProperty(new BoolModel("setting_tag", this));
            IndexReceived = AddProperty(new BoolModel("index_received", this));
            RegisterTagTs = AddProperty(new Long("register_tag_ts", this));
            TagTs = AddProperty(new Long("tag_ts", this));
            Inventories = AddProperty(new Inventories("inventories", this, inventoriesProxy, allKeysStrategy));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            ClanInfo = AddProperty(new ClanInfo("clan_info", this, clanDescription));
            ClanRequestStarted = AddProperty(new BoolModel("clan_request_started", this));
            ClanCreate = AddProperty(new ClanCreate("clan_create", this, clanDescription));
            ClanDelete = AddProperty(new ClanDelete("clan_delete", this, clanDescription));
            RequestedClan = AddProperty(new RequestedClan("requested_clan", this));
            ClanEnterTs = AddProperty(new Long("clan_enter_ts", this));
            ClanExitCountWithoutPenalty = AddProperty(new Int("clan_exit_count_without_penalty", this, 3));
            DeathReason = AddProperty(new DeathReason("dr", this));
            DeathMark = AddProperty(new BoolModel("death_mark", this));
            KillerName = AddProperty(new Framework.Legacy.Ecs.String.String("killer_name", this, tagNameDescription));
            ExpBonus = AddProperty(new Long("exp_bonus", this));
            CurrentBattle = AddProperty(new SelectedModel<IBattleDescription>("current_battle", this, battles));
            PreviousBattle = AddProperty(new SelectedModel<IBattleDescription>("previous_battle", this, battles));
            Index = AddProperty(new Long("index", this));
            Port = AddProperty(new Long("port", this));
            Hunger = AddProperty(new LimitedResource("hunger", this, hungerDescription));
            Thirst = AddProperty(new LimitedResource("thirst", this, thirstDescription));
            UrineLevel = AddProperty(new LimitedResource("urine_level", this, urineLevelDescription));
            DirtyLevel = AddProperty(new LimitedResource("dirty_level", this, dirtyLevelDescription));
            CurrentPoint = AddProperty(new SelectedModel<IMapPointDescription>("current_point", this, mapPointsForSelected));
            TargetPoint = AddProperty(new SelectedModel<IMapPointDescription>("target_point", this, mapPointsForSelected));
            Transport = AddProperty(new SelectedModel<IMapTransportDescription>("transport", this, mapTransports));
            MapStartTs = AddProperty(new Long("map_start_ts", this));
            MapEndTs = AddProperty(new Long("map_end_ts", this));
            Resources = AddProperty(new LazyModels<IResourceDescription, IResource>("resources", this, resourcesProxy, resourcesStrategy));
            IsSync = AddProperty(new BoolModel("is_sync", this));
            Inbox = AddProperty(new Inbox("inbox", this, inboxDescription));
            Gachas = AddProperty(new LazyModels<IGachaDescription, IGacha>("gachas", this, gachas, allKeysStrategy));
            InboxTransfer = AddProperty(new InboxTransferItems("inbox_transfer", this));
            InboxVersion = AddProperty(new Long("inbox_version", this));
            CumulativePackPointsDiff = AddProperty(new Long("cumulative_pack_points_diff", this));
            CumulativePackPointsExternalDiff = AddProperty(new Long("cumulative_pack_points_external_diff", this));
            PersonalBuffs = AddProperty(new Buffs("personal_buffs", this));
            PersonalBuffsVersion = AddProperty(new Long("personal_buffs_version", this));
            ClanBuffs = AddProperty(new Buffs("clan_buffs", this));
            ClanBuffsVersion = AddProperty(new Long("clan_buffs_version", this));
            CumulativePacks = AddProperty(new CumulativePacks("cumulative_packs", this, cumulativePackDescription));
            FreeInboxItemsTs = AddProperty(new Long("free_inbox_items_ts", this));
            Dormitory = AddProperty(new Framework.Legacy.Ecs.String.String("dormitory", this, identifierDescription));
            AutopassRewards = AddProperty(new AutopassRewards("autopass_rewards", this));
            DormitoryRent = AddProperty(new DormitoryRent("dormitory_rent", this, dormitoryRentDescription));
            IsSlums = AddProperty(new BoolModel("is_slums", this));
            MapPoints = AddProperty(new LazyModels<IMapPointDescription, IMapPoint>("map_points", this, mapPoints, allKeysStrategy));
            SlumTask = AddProperty(new SlumTask("slum_task", this, slumDescription));
            Longs = AddProperty(new LazyModels<ILongDescription, IDescribedLong>("longs", this, longs, allKeysStrategy));
            ItemsCollections = AddProperty(new ItemsCollections("items_collections", this, selfItemsCollections, allKeysStrategy));
            BlobTs = AddProperty(new Long("blob_ts", this));
            Appearance = AddProperty(new Appearance("appearance", this, appearanceDescription));
            Skins = AddProperty(new LazyModels<ISkinGroupDescription, ISelectedSkin>("skins", this, skinsProxy, allKeysStrategy));
            UnlockedSkins = AddProperty(new LazyModels<ISkinGroupDescription, IUnlockedSkins>("unlocked_skins", this, skins, allKeysStrategy));
            Business = AddProperty(new Business("business", this, businessDescription));

            var slotWorkbenchDescription = entities["slot_workbench"];
            WorkbenchSlots = AddProperty(new WorkbenchSlots("workbench_slots", this, workbenchSlots, allKeysStrategy));
            SlotWorkbenchEntitiesIndex = AddProperty(new Long("slot_workbench_entities_index", this));
            SlotWorkbenchEntities = AddProperty(new SlotWorkbenchEntities("slot_workbench_entities", this, characters, slotWorkbenchDescription));
            SlotWorkbenchesLimits = AddProperty(new SlotWorkbenchesLimits("slot_workbenches_limits", this));
            WorkbenchSlotsComponent = AddProperty(new WorkbenchSlotsComponent("workbench_slots_component", this, WorkbenchSlots, SlotWorkbenchEntitiesIndex, SlotWorkbenchEntities, SlotWorkbenchesLimits, slotWorkbenchDescription, slotWorkbenches, Business));

            BattleInboxMigration = AddProperty(new InboxMigration("battle_inbox_migration", this, inventoryItems));
            InboxMigration = AddProperty(new InboxMigration("inbox_migration", this, inventoryItems));
            DormitoryRentFailedTs = AddProperty(new Long("dormitory_rent_failed_ts", this));
            TransactionSum = AddProperty(new Int("transaction_sum", this));
            CraftRecipeBook = AddProperty(new CraftRecipeBook("craft_recipe_book", this, craftRecipeBookDescription));
            CraftRecipePools = AddProperty(new CraftRecipesPoolsGroup("craft_recipe_pools", this, craftRecipesPoolsGroupDescription));
            RentedStorages = AddProperty(new LazyModels<IRentedStorageDescription, IRentedStorage>("rented_storages", this, rentedStorages, allKeysStrategy));
            MetroTs = AddProperty(new Long("metro_ts", this));
            PreviousBattleType = AddProperty(new Byte("previous_battle_type", this));
            CurrentBattleType = AddProperty(new Byte("current_battle_type", this));
            PlayerBattleData = AddProperty(new ValueModel("player_battle_data", this));
            IsPlayerBattleDataInUser = AddProperty(new BoolModel("is_player_battle_data_in_user", this));
            PlayerBattleDataDestination = AddProperty(new Framework.Legacy.Ecs.String.String("player_battle_data_destination", this, identifierDescription));
            CurrentBattleSlot = AddProperty(new Int("current_battle_slot", this));
            CurrentBattleSlotVersion = AddProperty(new Int("current_battle_slot_version", this));
            HealCounter = AddProperty(new Models.HealCounter.HealCounter("heal_counter", this));
            QuickRatingCooldownTs = AddProperty(new Long("qr_cooldown_ts", this));
            IsQuickRatingAvailable = AddProperty(new BoolModel("is_qr_available", this));
            QuickRatingGroup = AddProperty(new QuickRatingGroup("qr_group", this));
            BattleQuickRatingScore = AddProperty(new Int("battle_qr_score", this));
            BattleQuickRatingScoreDiff = AddProperty(new Int("battle_qr_score_diff", this));
            SilverHelpTs = AddProperty(new Long("silver_help_ts", this));
            PreviousHomeTs = AddProperty(new Long("previous_home_ts", this));
            StallSkins = AddProperty(new StallSkins("stall_skins", this));
            BattlePass = AddProperty(new BattlePass("battle_pass", this, battlePassDescription));
            Contracts = AddProperty(new Contracts("contracts", this, contracts, allKeysStrategy));
            BattleBike = AddProperty(new BattleBike("battle_bike", this));
            QuickRatingTier = AddProperty(new SelectedModel<IQuickRatingTierDescription>("qr_tier", this, quickRatingTiers));
            RewardsBoxes = AddProperty(new LazyModels<IRewardsBoxDescription, IRewardsBox>("rewards_boxes", this, rewardsBoxes, allKeysStrategy));
            DailyShopPeriod = AddProperty(new Long("daily_shop_period", this));
            DailyShop = AddProperty(new global::Models.Model.DailyShop.DailyShop("daily_shop", this, dailyShopDescription.Slots));
            DailyGift = AddProperty(new DailyGift("daily_gift", this, dailyGiftDescription));
            Furniture = AddProperty(new Furniture("furniture", this, furniture));
            BattleFurniture = AddProperty(new Furniture("battle_furniture", this, furniture));
            BuilderShop = AddProperty(new BuilderShop("builder_shop", this, builderShopDescription));
            RoomSkins = AddProperty(new LazyModels<ISkinGroupDescription, IUnlockedSkins>("room_skins", this, roomSkins, allKeysStrategy));
            ApartmentBattle = AddProperty(new BattleDestinationInfo("apartment_battle", this));
            ApartmentPermissions = AddProperty(new BattlePermissions("apartment_permissions", this));
            ApartmentGradeIndex = AddProperty(new Int("apartment_grade", this));
            ApartmentLikes = AddProperty(new Int("apartment_likes", this));
            ApartmentOccupancy = AddProperty(new Int("apartment_occupancy", this));
            CurrentApartmentBattlePlayerType = AddProperty(new Byte("current_apartment_player_type", this));
            RentedOutStorages = AddProperty(new LazyModels<IRentalPlanDescription, IRentedOutStorage>("rented_out_storages", this, rentalPlans, new AllKeysStrategy()));
            RentedStoragesIncome = AddProperty(new Int("rented_storages_income", this));
            LastRentedOutTs = AddProperty(new Long("last_rented_out_ts", this));
            IsDormitoryWasAccessed = AddProperty(new BoolModel("is_dormitory_was_accessed", this));
            IsClanWasAccessed = AddProperty(new BoolModel("is_clan_was_accessed", this));
            PvpRewardsLine = AddProperty(new PvpRewardsLine("pvp_rewards_line", this, pvpRewardsLineDescription));
            PvpRewardsLinePoints = AddProperty(new Int("pvp_rewards_line_points", this));
            PvpRewardsLinePointsDiff = AddProperty(new Int("pvp_rewards_line_points_diff", this));
            ApartmentOwnerTag = AddProperty(new TagModel("apartment_owner_tag", this, tagDescription));
            ChatMuteTs = AddProperty(new Long("chat_mute_ts", this));
            HybridStorageModel = AddProperty(new HybridStorageModel("hybrid_storage", this, null, _hybridStorageStrategy));
            PrimitiveBuilderModel = HybridStorageModel.AddProperty(new PrimitiveBuilderModel(this)).Item2;
            Mercenaries = HybridStorageModel.AddProperty(new Mercenaries(this)).Item2;
            BattlerModel = HybridStorageModel.AddProperty(new BattlerModel(this)).Item2;
            PrimitiveWorkbenchCollection = HybridStorageModel.AddProperty(new PrimitiveWorkbenchCollection(this)).Item2;
            Drone = HybridStorageModel.AddProperty(new Drone(this)).Item2;
            Marks = HybridStorageModel.AddProperty(new Marks("marks", this)).Item2;
            Bans = HybridStorageModel.AddProperty(new BansModel(this)).Item2;
            TrophyRoad = HybridStorageModel.AddProperty(new TrophyRoad(this)).Item2;
            AnalyticsResourceHistoryContainer = AddProperty(new AnalyticsResourceHistoryContainer("resource_history", this));
            PurchaseIntentsIndex = AddProperty(new Int("purchase_intents_index", this));
            PurchaseIntents = AddProperty(new PurchaseIntents(this, PurchaseIntentsIndex));
            Subscriptions = HybridStorageModel.AddProperty(new Subscriptions(this)).Item2;
            Party = HybridStorageModel.AddProperty(new UserParty(this)).Item2;
            CompletedClanTournaments = HybridStorageModel.AddProperty(new CompletedClanTournaments("completed_clan_tournaments", this)).Item2;
            IncomingGifts = HybridStorageModel.AddProperty(new IncomingGifts("incoming_gifts", this)).Item2;
            OutgoingGifts = HybridStorageModel.AddProperty(new OutgoingGifts("outgoing_gifts", this)).Item2;
            MaxLocationComplexity = HybridStorageModel.AddProperty(new Int("max_location_complexity", this)).Item2;
            SettingTagNoCooldown = HybridStorageModel.AddProperty(new BoolModel("setting_tag_no_cd", this)).Item2;
            MetaInfo = HybridStorageModel.AddProperty(new MetaInfo("meta_info", this)).Item2;
            CoinRevivesInfo = HybridStorageModel.AddProperty(new CoinRevivesInfo("coin_revives_info")).Item2;
            AdminCompleteClanTournamentsRequests = HybridStorageModel.AddProperty(new AdminCompleteClanTournamentsRequests(this)).Item2;
            MaxSyncVersion = AddProperty(new Long("max_sync_version", this));
        }
    }
}
