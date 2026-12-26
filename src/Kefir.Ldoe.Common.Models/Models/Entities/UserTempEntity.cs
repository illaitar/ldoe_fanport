// PORTED_CLASS: Models.Entities.UserTempEntity
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.References;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Ecs.String;
using Framework.Legacy.Resource.Expiring;
using Models.Entities.PartyRoom;
using Models.Model;
using Models.Model.ActiveBuffs;
using Models.Model.BattleDescription;
using Models.Model.BoolModel;
using Models.Model.Byte;
using Models.Model.ClanInvites;
using Models.Model.ClanRank;
using Models.Model.ClanRequests;
using Models.Model.CurrentDailyShop;
using Models.Model.DailyShop;
using Models.Model.Friend;
using Models.Model.FriendRequests;
using Models.Model.HybridStorageModel;
using Models.Model.Int;
using Models.Model.Long;
using Models.Model.MapPoint;
using Models.Model.QuickRating;
using Models.Model.Ratings;
using Models.Model.Short;
using Models.Model.SquadChecksModel;
using Models.Model.SquadLocationDescription;
using Models.Model.SquadReadyCheckFailReason;
using Models.Model.SquadReadyCheckInvite;
using Models.Model.StringSetModel;
using Models.Model.Tag;
using Models.PartyRoom;
using Models.Versioned;

namespace Models.Entities
{
    public class UserTempEntity : Entity<IEntityDescription>, IUserTempEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly VersionedRequestsVersion VersionedRequestsVersion;
        private readonly ISelectedModel<IMapPointDescription> PreviousMapPoint;
        private readonly IBoolModel ClanRequesting;
        private readonly IBoolModel ClanConnected;
        private readonly ILong ClanChatTs;
        private readonly IResource ClanSearch;
        private readonly IResource ClanRequest;
        private readonly IResource ClanInvite;
        private readonly IResource ClanApprove;
        private readonly ILong ClanCreateTs;
        private readonly ISelectedModel<IClanRankDescription> ClanRank;
        private readonly IActiveBuffs ActiveBuffs;
        private readonly IShort WalkSpeedModifier;
        private readonly IShort MedkitModifier;
        private readonly IShort MaxHealthModifier;
        private readonly IShort FoodHealModifier;
        private readonly IByte MapMovementBlock;
        private readonly ITags SquadMembers;
        private readonly ExpiringResource SquadRequestsLimit;
        private readonly ILong SquadBattleTimeout;
        private readonly IString SquadCluster;
        private readonly ISquadReadyCheckFailReasonModel SquadFailReason;
        private readonly IString SquadSessionKey;
        private readonly ILong DormitoryChat;
        private readonly ILong BlobVersion;
        private readonly ILong SilverTemp;
        private readonly IByte SearchBattleType;
        private readonly IInt SearchBattleSlot;
        private readonly IInt SearchBattleSlotVersion;
        private readonly IBoolModel QuickRatingGroupConnected;
        private readonly ILong QuickRatingGroupChatTs;
        private readonly ILong ApartmentVisitCooldownTs;
        private readonly ILong PartyChatTs;
        private readonly TournamentMemberCollection TournamentsCollection;
        private readonly SingleUserStuff SingleUserStuff;

        // PORTED_RVA: 0x8c4107c
        public IBoolModel Requesting { get; }

        // PORTED_RVA: 0x8c41084
        public IBoolModel Connected { get; }

        // PORTED_RVA: 0x8c4108c
        public ISelectedModel<IBattleDescription> SearchBattle { get; }

        // PORTED_RVA: 0x8c41094
        public IModels<IString> Strings { get; }

        // PORTED_RVA: 0x8c4109c
        public IStringSetModel FriendsOnline { get; }

        // PORTED_RVA: 0x8c410a4
        public IFriendRequests FriendsSentRequests { get; }

        // PORTED_RVA: 0x8c410ac
        public IFriendRequests FriendsReceivedRequests { get; }

        // PORTED_RVA: 0x8c410b4
        public IBoolModel FriendsOnlineRefreshed { get; }

        // PORTED_RVA: 0x8c410bc
        public ILong FriendsRefreshOnlineTs { get; }

        // PORTED_RVA: 0x8c410c4
        public IStringSetModel FriendsAvailableApartments { get; }

        // PORTED_RVA: 0x8c410cc
        public ILong ChatTs { get; }

        // PORTED_RVA: 0x8c410d4
        public IBoolModel ClanCreating { get; }

        // PORTED_RVA: 0x8c410dc
        public IBoolModel ClanDeleting { get; }

        // PORTED_RVA: 0x8c410e4
        public IClanInvites ClanInvites { get; }

        // PORTED_RVA: 0x8c410ec
        public IResource ClansList { get; }

        // PORTED_RVA: 0x8c410f4
        public ILong MaxHealth { get; }

        // PORTED_RVA: 0x8c410fc
        public ISelectedModel<ISquadLocationDescription> SquadLocation { get; }

        // PORTED_RVA: 0x8c41104
        public ILong SquadReadyCheckTimeout { get; }

        // PORTED_RVA: 0x8c4110c
        public ISquadChecksModel SquadChecks { get; }

        // PORTED_RVA: 0x8c41114
        public ISquadReadyCheckInviteModel SquadReadyCheckInvite { get; }

        // PORTED_RVA: 0x8c4111c
        public IBoolModel DormitoryConnected { get; }

        // PORTED_RVA: 0x8c41124
        public IByte BattleForceLeaveReason { get; }

        // PORTED_RVA: 0x8c4112c
        public IQuickRating QuickRating { get; }

        // PORTED_RVA: 0x8c41134
        public ICurrentDailyShop CurrentDailyShop { get; }

        // PORTED_RVA: 0x8c4113c
        public IInt DailyGiftSeed { get; }

        // PORTED_RVA: 0x8c41144
        public IInt Popularity { get; }

        // PORTED_RVA: 0x8c4114c
        public IInt ApartmentVisitors { get; }

        // PORTED_RVA: 0x8c41154
        public ILong ApartmentPermissionsCooldownTs { get; }

        // PORTED_RVA: 0x8c4115c
        public IBoolModel ApartmentGradeInProgress { get; }

        // PORTED_RVA: 0x8c41164
        public UserTempPendingInviteModel IncomingPendingInvite { get; }

        // PORTED_RVA: 0x8c4116c
        public UserTempPendingInviteModel IncomingPendingBattleInvite { get; }

        // PORTED_RVA: 0x8c41174
        public HybridStorageModel HybridStorageModel { get; }

        // PORTED_RVA: 0x8c4117c
        public PartyMembersModel PartyMembers { get; }

        // PORTED_RVA: 0x8c41184
        public IString CurrentEquipmentSet { get; }

        // PORTED_RVA: 0x8c4118c
        public ILong ServerStartedAt { get; }

        // PORTED_RVA: 0x8c3dc48
        public UserTempEntity(string id, IEntityDescription description, IEntityContext context, IEnumerable<string> tournamentsId) : base(id, description, context)
        {
            AllKeysStrategy allKeysStrategy = new AllKeysStrategy();

            IReferences references = context.References;
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IBattleDescription> battles = references.Get<IBattleDescription>("battles");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IStringDescription> strings = references.Get<IStringDescription>("strings");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IMapPointDescription> mapPoints = references.Get<IMapPointDescription>("map_points");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IFriendDescription> friends = references.Get<IFriendDescription>("friends");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IClanRequestsDescription> clanRequests = references.Get<IClanRequestsDescription>("clan_requests");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IResourceDescription> resources = references.Get<IResourceDescription>("resources");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IClanRankDescription> clanRanks = references.Get<IClanRankDescription>("clan_ranks");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<ISquadLocationDescription> squadLocations = references.Get<ISquadLocationDescription>("squad_locations");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<ITagDescription> tags = references.Get<ITagDescription>("tags");
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IDailyShopDescription> dailyShops = references.Get<IDailyShopDescription>("daily_shop");

            ProxyCollection<IStringDescription> stringsProxy = new ProxyCollection<IStringDescription>(
                strings,
                new List<string>
                {
                    "room",
                    "found_cluster",
                    "found_metro_name",
                    "previous_pvp_room",
                    "saved_pvp_room",
                    "saved_pvp_cluster"
                });

            IFriendDescription friendDescription = friends["0"];
            IClanRequestsDescription clanRequestsDescription = clanRequests["0"];
            IExpiringResourceDescription clansListDescription = resources.Get<IExpiringResourceDescription>("clans_list");
            IExpiringResourceDescription clanSearchDescription = resources.Get<IExpiringResourceDescription>("clan_search");
            IExpiringResourceDescription clanRequestDescription = resources.Get<IExpiringResourceDescription>("clan_request");
            IExpiringResourceDescription clanInviteDescription = resources.Get<IExpiringResourceDescription>("clan_invite");
            IExpiringResourceDescription clanApproveDescription = resources.Get<IExpiringResourceDescription>("clan_approve");
            ITagDescription tagDescription = tags["0"];
            IExpiringResourceDescription squadRequestsLimitDescription = resources.Get<IExpiringResourceDescription>("squad_requests_limit");
            IStringDescription currentClusterDescription = strings["current_cluster"];
            IStringDescription tokenDescription = strings["token"];
            IDailyShopDescription dailyShopDescription = dailyShops["0"];

            Requesting = AddProperty(new BoolModel("requesting", this));
            Connected = AddProperty(new BoolModel("connected", this));
            SearchBattle = AddProperty(new SelectedModel<IBattleDescription>("search_battle", this, battles));
            Strings = AddProperty(new LazyModels<IStringDescription, IString>("str", this, stringsProxy, allKeysStrategy));
            PreviousMapPoint = AddProperty(new SelectedModel<IMapPointDescription>("previous_map_point", this, mapPoints));
            FriendsOnline = AddProperty(new StringSetModel("o", this));
            FriendsSentRequests = AddProperty(new FriendRequests("sr", this, friendDescription));
            FriendsReceivedRequests = AddProperty(new FriendRequests("rr", this, friendDescription));
            FriendsOnlineRefreshed = AddProperty(new BoolModel("or", this));
            FriendsRefreshOnlineTs = AddProperty(new Long("ro_ts", this));
            FriendsAvailableApartments = AddProperty(new StringSetModel("friends_apartments", this));
            ChatTs = AddProperty(new Long("chat_ts", this));
            ClanCreating = AddProperty(new BoolModel("clan_creating", this));
            ClanRequesting = AddProperty(new BoolModel("clan_requesting", this));
            ClanDeleting = AddProperty(new BoolModel("clan_deleting", this));
            ClanConnected = AddProperty(new BoolModel("clan_connected", this));
            ClanInvites = AddProperty(new ClanInvites("clan_invites", this, clanRequestsDescription));
            ClanChatTs = AddProperty(new Long("clan_chat_ts", this));
            ClansList = AddProperty(new ExpiringResource("clans_list", this, clansListDescription));
            ClanSearch = AddProperty(new ExpiringResource("clan_search", this, clanSearchDescription));
            ClanRequest = AddProperty(new ExpiringResource("clan_request", this, clanRequestDescription));
            ClanInvite = AddProperty(new ExpiringResource("clan_invite", this, clanInviteDescription));
            ClanApprove = AddProperty(new ExpiringResource("clan_approve", this, clanApproveDescription));
            ClanCreateTs = AddProperty(new Long("clan_create_ts", this));
            ClanRank = AddProperty(new SelectedModel<IClanRankDescription>("clan_rank", this, clanRanks));
            ActiveBuffs = AddProperty(new ActiveBuffs("active_buffs", this));
            WalkSpeedModifier = AddProperty(new Short("walk_speed_modifier", this));
            MedkitModifier = AddProperty(new Short("medkit_modifier", this));
            MaxHealth = AddProperty(new Long("max_health", this));
            MaxHealthModifier = AddProperty(new Short("max_health_modifier", this));
            FoodHealModifier = AddProperty(new Short("food_heal_modifier", this));
            MapMovementBlock = AddProperty(new Byte("map_movement_block", this));
            SquadLocation = AddProperty(new SelectedModel<ISquadLocationDescription>("squad_location", this, squadLocations));
            SquadMembers = AddProperty(new Tags("squad_members", this, tagDescription));
            SquadRequestsLimit = AddProperty(new ExpiringResource("squad_requests_limit", this, squadRequestsLimitDescription));
            SquadReadyCheckTimeout = AddProperty(new Long("squad_ready_check_timeout", this));
            SquadChecks = AddProperty(new SquadChecksModel("squad_checks", this));
            SquadReadyCheckInvite = AddProperty(new SquadReadyCheckInviteModel("squad_ready_check_invite", this));
            SquadBattleTimeout = AddProperty(new Long("squad_battle_timeout", this));
            SquadCluster = AddProperty(new String("squad_cluster", this, currentClusterDescription));
            SquadFailReason = AddProperty(new SquadReadyCheckFailReasonModel("squad_fail_reason", this));
            SquadSessionKey = AddProperty(new String("squad_session_key", this, tokenDescription));
            DormitoryConnected = AddProperty(new BoolModel("dormitory_connected", this));
            DormitoryChat = AddProperty(new Long("dormitory_chat", this));
            BlobVersion = AddProperty(new Long("blob_version", this));
            SilverTemp = AddProperty(new Long("silver_temp", this));
            SearchBattleType = AddProperty(new Byte("search_battle_type", this));
            SearchBattleSlot = AddProperty(new Int("search_battle_slot", this, 0));
            SearchBattleSlotVersion = AddProperty(new Int("search_battle_slot_version", this, 0));
            BattleForceLeaveReason = AddProperty(new Byte("battle_force_leave_reason", this));
            QuickRating = AddProperty(new QuickRating("qr", this));
            QuickRatingGroupConnected = AddProperty(new BoolModel("qr_group_connected", this));
            QuickRatingGroupChatTs = AddProperty(new Long("qr_group_chat_ts", this));
            CurrentDailyShop = AddProperty(new CurrentDailyShop("current_daily_shop", this, dailyShopDescription.Slots));
            DailyGiftSeed = AddProperty(new Int("daily_gift_seed", this, 0));
            Popularity = AddProperty(new Int("popularity", this, 0));
            ApartmentVisitors = AddProperty(new Int("apartment_visitors", this, 0));
            ApartmentPermissionsCooldownTs = AddProperty(new Long("apartment_permissions_cooldown_ts", this));
            ApartmentVisitCooldownTs = AddProperty(new Long("apartment_visit_cooldown_ts", this));
            ApartmentGradeInProgress = AddProperty(new BoolModel("apartment_grade_in_progress", this));
            HybridStorageModel = AddProperty(new HybridStorageModel("temp_hybrid_storage", this, null, null));
            PartyMembers = HybridStorageModel.AddProperty(new PartyMembersModel(this, new ExceptStrategy(new[] { "d" }))).Item2;
            IncomingPendingInvite = HybridStorageModel.AddProperty(new UserTempPendingInviteModel("incoming_pending_invite", this)).Item2;
            IncomingPendingBattleInvite = HybridStorageModel.AddProperty(new UserTempPendingInviteModel("incoming_pending_battle_invite", this)).Item2;
            CurrentEquipmentSet = HybridStorageModel.AddProperty(new String("current_equipment_set", this, StringDescription.Default)).Item2;
            ServerStartedAt = HybridStorageModel.AddProperty(new Long("server_started_at", this)).Item2;
            PartyChatTs = AddProperty(new Long("party_chat_ts", this));
            TournamentsCollection = AddProperty(new TournamentMemberCollection("tournaments", this, tournamentsId));
            VersionedRequestsVersion = AddProperty(new VersionedRequestsVersion("versioned_requests_version", this));
            SingleUserStuff = AddProperty(new SingleUserStuff());
        }
    }
}
