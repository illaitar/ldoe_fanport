// PORTED_CLASS: LdoeClient.Controllers.SyncModels
using System.Collections.Generic;
using System.Linq;
using Client.Sync.Models;
using Framework.Legacy.Ecs.Engine;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Expiring;
using Framework.Legacy.Resource.Limited;
using LdoeClient.Controllers.Battle.ClientDebugger;
using LdoeClient.Controllers.SyncUnreliableUdpInputGenerator;
using LdoeClient.Controllers.SyncUnreliableUdpInputSender;
using LdoeClient.Controllers.Time;
using LdoeClient.Factories;
using LdoeClient.Models;
using LdoeClient.Models.Apartment;
using LdoeClient.Models.Apartment.Permissions;
using LdoeClient.Models.AutoPass;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.RentingOut;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.BattlePass;
using LdoeClient.Models.Builder;
using LdoeClient.Models.Chat;
using LdoeClient.Models.Chat.ServerModels;
using LdoeClient.Models.Clan;
using LdoeClient.Models.Client;
using LdoeClient.Models.Contracts;
using LdoeClient.Models.Craft;
using LdoeClient.Models.Dormitory;
using LdoeClient.Models.Fields;
using LdoeClient.Models.FreeInventoryItems;
using LdoeClient.Models.Friends;
using LdoeClient.Models.Furniture;
using LdoeClient.Models.GlobalMap;
using LdoeClient.Models.GlobalMap.AutoPass;
using LdoeClient.Models.GlobalMap.Road;
using LdoeClient.Models.Mailbox;
using LdoeClient.Models.Metro;
using LdoeClient.Models.Pvp;
using LdoeClient.Models.Pvp.Rewards;
using LdoeClient.Models.QuickRatings;
using LdoeClient.Models.Ratings;
using LdoeClient.Models.RequestParsers;
using LdoeClient.Models.SingleAdapters;
using LdoeClient.Models.Skins;
using LdoeClient.Models.Squad;
using LdoeClient.Models.Tournaments;
using LdoeClient.Network;
using LdoeClient.Timelines;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.ApartmentDescription;
using Models.Model.BattleDescription;
using Models.Model.CharacterDescription;
using Models.Model.ClanLanguage;
using Models.Model.ClanMembers;
using Models.Model.Contracts.ContractSettings;
using Models.Model.DormitoryDescription;
using Models.Model.FreeInventoryItemDescription;
using Models.Model.Friend;
using Models.Model.FurnitureDescription;
using Models.Model.InventoryItem;
using Models.Model.MapPoint;
using Models.Model.MapTransport;
using Models.Model.MetroDescription;
using Models.Model.PvpSettingsDescription;
using Models.Model.Ratings.Description;
using Models.Model.SquadLocationDescription;
using Models.Model.SquadSettingsDescription;
using Models.Model.Tag;

namespace LdoeClient.Controllers
{
    public class SyncModels : ISyncModels, IController
    {
        private readonly IEntityContext _userEntityContext;
        private readonly IEntityContext _battleEntityContext;
        private readonly ITimeController _timeController;
        private readonly IEntities _userEntities;
        private readonly IBattleEntities _battleEntities;
        private readonly EntityUpdater<IUserEntity> _userUpdater;
        private readonly IUpdater<IEntity> _userFieldsUpdater;
        private readonly IWholeModel _wholeModel;
        private readonly IUserTempModel _userTempModel;
        private readonly IUserModel _userModel;
        private readonly IUserBattleModel _userBattleModel;
        private readonly FindBattleModel _findBattleModel;
        private readonly IBattleSessionModel _battleSessionModel;
        private readonly BattleModel _battleModel;
        private readonly PlayerEntitySetModel _playerEntitySetModel;
        private readonly LeaveBattleModel _leaveBattleModel;
        private readonly IEntitiesModel _entitiesModel;
        private readonly INavGridModel _navGridModel;
        private readonly IFriendsModel _friendsModel;
        private readonly IClanModel _clanModel;
        private readonly IClanExpBonusModel _clanExpBonusModel;
        private readonly IClanMembersModel _clanMembersModel;
        private readonly IClanConnectedModel _clanConnectedModel;
        private readonly IClanRequestsClientModel _clanRequestsClientModel;
        private readonly CachedClansModel _cachedClans;
        private readonly ClanListModel _clanListModel;
        private readonly IChatsModel _chatsModel;
        private readonly IFriendInvitesModel _friendInvites;
        private readonly IClanInvitesModel _clanInvites;
        private readonly IDelayedResponseModel _userDelayedResponseModel;
        private readonly IDelayedResponseModel _battleDelayedResponseModel;
        private readonly ServerRestartTimeModel _restartTimeModel;
        private readonly IBinaryEntitiesLogModel _binaryEntitiesLogModel;
        private readonly IEngine _engine = new Engine();
        private readonly BattleSyncUnreliableUdpInputGenerator _inputGenerator;
        private readonly ISyncUnreliableUdpInputSender _inputSender;
        private readonly IEngineModel _engineModel;
        private readonly ITickModel _tickModel;
        private readonly ITickModel _lastUpdateTickModel;
        private readonly BuilderModel _builderModel;
        private readonly BuilderActionButtons _builderActionButtons;
        private readonly ICameraModel _cameraModel;
        private readonly GlobalMapUpdateModel _globalMapUpdateModel;
        private readonly GlobalMapRoadsModel _globalMapRoads;
        private readonly AutoPassSelectedLocationModel _autoPassSelectedLocationModel;
        private readonly AutoPassRewardModel _autoPassRewardModel;
        private readonly SelectedMapPointModel _selectedMapPointModel;
        private readonly MapTransportsModel _mapTransportsModel;
        private readonly EntityUpdater<IUserTempEntity> _userTempUpdater;
        private readonly IEntityUpdater<IClanEntity> _clanUpdater;
        private readonly IFreeInventoryItemsModel _freeInventoryItems;
        private readonly MailboxModel _mailboxModel;
        private readonly EntityUpdater<IDormitoryEntity> _dormitoryUpdater;
        private readonly DormitoryModel _dormitoryModel;
        private readonly DormitoryMembersModel _dormitoryMembersModel;
        private readonly DormitoryMembersOnlineModel _dormitoryMembersOnlineModel;
        private readonly HomeModel _homeModel;
        private readonly SlumsModel _slumsModel;
        private readonly IMapPointsModel _mapPointsModel;
        private readonly ICurrentMapPointsModel _currentMapPointsModel;
        private readonly SquadModel _squadModel;
        private readonly SquadMembersModel _squadMembersModel;
        private readonly SquadStartCheckModel _squadStartCheckModel;
        private readonly SyncFakeLoadScreenModel _syncFakeLoadScreenModel;
        private readonly ChangeHomeStateReminder _reminder;
        private readonly SquadScreenModel _squadScreenModel;
        private readonly ISquadInvitesModel _squadInvitesModel;
        private readonly DonateNotificationModel _donateNotificationModel;
        private readonly DormitoryNotificationModel _dormitoryNotificationModel;
        private readonly SquadBlockerModel _squadBlockerModel;
        private readonly MetroEntranceModel _metroEntranceModel;
        private readonly MetroTravelModel _metroTravelModel;
        private readonly BroadcastMessageModel _broadcastMessageModel;
        private readonly MetroLocationNameModel _metroLocationNameModel;
        private readonly CreateClanResultModel _createClanResultModel;
        private readonly CraftRecipesModel _craftRecipesModel;
        private readonly QuickRatingStartModel _quickRatingStartModel;
        private readonly EntityUpdater<IQuickRatingGroupEntity> _quickRatingsUpdater;
        private readonly QuickRatingModel _quickRatingModel;
        private ChatWarningsObserver _chatWarningsObserver;
        private readonly BattlePassModel _battlePassModel;
        private readonly ContractsModel _contractsModel;
        private readonly NotificationModel _notificationModel;
        private readonly BuilderValidationModel _builderValidationModel;
        private readonly BuilderSelectorModel _builderSelectorModel;
        private readonly BuilderRoomSelectorModel _builderRoomSelectorModel;
        private readonly RentingOutStorageModel _rentingOutStorageModel;
        private readonly ApartmentPermissionsModels _apartmentPermissions;
        private readonly ApartmentLikesModel _apartmentLikesModel;
        private readonly PopularityModel _popularity;
        private readonly ApartmentVisitorsModel _apartmentVisitorsModel;
        private readonly ApartmentGradeModel _apartmentGrade;
        private readonly ApartmentVisitLimitModel _apartmentVisitLimit;
        private readonly RoomSkinGroupModel _roomSkinGroupModel;
        private readonly FurnitureNotificationModel _furnitureNotificationModel;
        private readonly PvpEnterModel _pvpEnterModel;
        private readonly PvpRewardsModel _pvpRewardsModel;
        private readonly IChangeableChatMessagesModel _partyChatMessagesModel;
        private readonly TournamentMemberCollectionController _tournamentModels;
        private BuilderUiInputModel _builderUiInputModel;
        private SyncBattleModels _syncBattleModels;

        public SyncPlayerScreenValue PlayerScreenValue
        {
            // PORTED_RVA: 0x8a72be0
            get
            {
                int health;
                int hunger;
                int thirst;
                if (_entitiesModel.IsPlayerContainerExist && _entitiesModel.PlayerContainer.Server<IPlayerEntityModel>() != null)
                {
                    PlayerEntityModel player = _entitiesModel.PlayerContainer.Server<PlayerEntityModel>();
                    health = (int)player.HealthModel.Health;
                    hunger = (int)player.HungerField.Value;
                    thirst = (int)player.ThirstField.Value;
                }
                else
                {
                    health = (int)_userModel.HealthModel.Health;
                    hunger = (int)_userModel.HungerField.Value;
                    thirst = (int)_userModel.ThirstField.Value;
                }

                ICharacterDescription battleCharacter = _userEntityContext.References.Get<ICharacterDescription>("characters")["battle_character"];
                LimitedResourceDescription hungerDescription = _userEntityContext.References.Get<IResourceDescription>("resources").Get<LimitedResourceDescription>("hunger");
                LimitedResourceDescription thirstDescription = _userEntityContext.References.Get<IResourceDescription>("resources").Get<LimitedResourceDescription>("thirst");
                if (health <= 0)
                {
                    health = battleCharacter.Health;
                    hunger = (int)hungerDescription.Maximum;
                    thirst = (int)thirstDescription.Maximum;
                }

                return new SyncPlayerScreenValue(health, battleCharacter.Health, hunger, (int)hungerDescription.Maximum, thirst, (int)thirstDescription.Maximum);
            }
        }

        // PORTED_RVA: 0x8a73638
        public ISyncBattleModels SyncBattleModels => _syncBattleModels;

        // PORTED_RVA: 0x8a70d8c
        public ITagDescription TagDescription => _userEntityContext.References.Get<ITagDescription>("tags")["0"];

        // PORTED_RVA: 0x8a71160
        public ISquadSettingsDescription SquadSettingsDescription => _userEntityContext.References.Get<ISquadSettingsDescription>("squad_settings")["0"];

        // PORTED_RVA: 0x8a73640
        public IEntities UserEntities => _userEntities;

        // PORTED_RVA: 0x8a73648
        public IBattleEntities BattleEntities => _battleEntities;

        // PORTED_RVA: 0x8a73650
        public IWholeModel WholeModel => _wholeModel;

        // PORTED_RVA: 0x8a73658
        public IUserTempModel UserTempModel => _userTempModel;

        // PORTED_RVA: 0x8a73660
        public IUserModel UserModel => _userModel;

        // PORTED_RVA: 0x8a73668
        public IUserBattleModel UserBattleModel => _userBattleModel;

        // PORTED_RVA: 0x8a73670
        public IFindBattleModel FindBattleModel => _findBattleModel;

        // PORTED_RVA: 0x8a73678
        public IBattleSessionModel BattleSessionModel => _battleSessionModel;

        // PORTED_RVA: 0x8a73680
        public IFriendsModel FriendsModel => _friendsModel;

        // PORTED_RVA: 0x8a73688
        public IClanModel ClanModel => _clanModel;

        // PORTED_RVA: 0x8a73690
        public IClanMembersModel ClanMembersModel => _clanMembersModel;

        // PORTED_RVA: 0x8a73698
        public IClanConnectedModel ClanConnectedModel => _clanConnectedModel;

        // PORTED_RVA: 0x8a736a0
        public IClanRequestsClientModel ClanRequestsClientModel => _clanRequestsClientModel;

        // PORTED_RVA: 0x8a736a8
        public IEntitiesModel EntitiesModel => _entitiesModel;

        // PORTED_RVA: 0x8a736b0
        public INavGridModel NavGridModel => _navGridModel;

        // PORTED_RVA: 0x8a736b8
        public CachedClansModel CachedClans => _cachedClans;

        // PORTED_RVA: 0x8a736c0
        public ClanListModel ClanListModel => _clanListModel;

        // PORTED_RVA: 0x8a736c8
        public IBattleModel BattleModel => _battleModel;

        // PORTED_RVA: 0x8a736d0
        public ILeaveBattleModel LeaveBattleModel => _leaveBattleModel;

        // PORTED_RVA: 0x8a736d8
        public IDelayedResponseModel UserDelayedResponseModel => _userDelayedResponseModel;

        // PORTED_RVA: 0x8a736e0
        public IDelayedResponseModel BattleDelayedResponseModel => _battleDelayedResponseModel;

        // PORTED_RVA: 0x8a736e8
        public IChatsModel ChatsModel => _chatsModel;

        // PORTED_RVA: 0x8a736f0
        public IServerRestartTimeModel RestartTimeModel => _restartTimeModel;

        // PORTED_RVA: 0x8a736f8
        public IFriendInvitesModel FriendInvitesModel => _friendInvites;

        // PORTED_RVA: 0x8a73700
        public IClanInvitesModel ClanInvitesModel => _clanInvites;

        // PORTED_RVA: 0x8a73708
        public IUpdater<IEntity> UserFieldsUpdater => _userFieldsUpdater;

        // PORTED_RVA: 0x8a73710
        public IEntityUpdater<IUserEntity> UserUpdater => _userUpdater;

        // PORTED_RVA: 0x8a73718
        public BattleSyncUnreliableUdpInputGenerator InputGenerator => _inputGenerator;

        // PORTED_RVA: 0x8a73720
        public ISyncUnreliableUdpInputSender InputSender => _inputSender;

        // PORTED_RVA: 0x8a73728
        public ITickModel TickModel => _tickModel;

        // PORTED_RVA: 0x8a73730
        public ITickModel LastUpdateTickModel => _lastUpdateTickModel;

        // PORTED_RVA: 0x8a73738
        public IBinaryEntitiesLogModel BinaryEntitiesLogModel => _binaryEntitiesLogModel;

        // PORTED_RVA: 0x8a73740
        public BuilderModel BuilderModel => _builderModel;

        // PORTED_RVA: 0x8a73748
        public BuilderActionButtons BuilderActionButtons => _builderActionButtons;

        // PORTED_RVA: 0x8a73750
        public ICameraModel CameraModel => _cameraModel;

        // PORTED_RVA: 0x8a73758
        public IGlobalMapUpdateModel GlobalMapUpdateModel => _globalMapUpdateModel;

        // PORTED_RVA: 0x8a73760
        public IGlobalMapRoadsModel GlobalMapRoadsModel => _globalMapRoads;

        // PORTED_RVA: 0x8a73768
        public MapTransportsModel MapTransportsModel => _mapTransportsModel;

        // PORTED_RVA: 0x8a73770
        public IEntityUpdater<IUserTempEntity> UserTempUpdater => _userTempUpdater;

        // PORTED_RVA: 0x8a73778
        public IEntityUpdater<IClanEntity> ClanUpdater => _clanUpdater;

        // PORTED_RVA: 0x8a73780
        public IFreeInventoryItemsModel FreeInventoryItems => _freeInventoryItems;

        // PORTED_RVA: 0x8a73788
        public IAutoPassSelectedLocationModel AutoPassSelectedLocationModel => _autoPassSelectedLocationModel;

        // PORTED_RVA: 0x8a73790
        public IAutoPassRewardModel AutoPassRewardModel => _autoPassRewardModel;

        // PORTED_RVA: 0x8a73798
        public ISelectedMapPointModel SelectedMapPointModel => _selectedMapPointModel;

        // PORTED_RVA: 0x8a737a0
        public IEntityUpdater<IDormitoryEntity> DormitoryUpdater => _dormitoryUpdater;

        // PORTED_RVA: 0x8a737a8
        public IDormitoryModel DormitoryModel => _dormitoryModel;

        // PORTED_RVA: 0x8a737b0
        public IDormitoryMembersModel DormitoryMembersModel => _dormitoryMembersModel;

        // PORTED_RVA: 0x8a737b8
        public IDormitoryMembersOnlineModel DormitoryMembersOnlineModel => _dormitoryMembersOnlineModel;

        // PORTED_RVA: 0x8a737c0
        public ISlumsModel SlumsModel => _slumsModel;

        // PORTED_RVA: 0x8a737c8
        public IHomeModel HomeModel => _homeModel;

        // PORTED_RVA: 0x8a737d0
        public IMapPointsModel MapPointsModel => _mapPointsModel;

        // PORTED_RVA: 0x8a737d8
        public ICurrentMapPointsModel CurrentMapPointsModel => _currentMapPointsModel;

        // PORTED_RVA: 0x8a737e0
        public ISquadModel SquadModel => _squadModel;

        // PORTED_RVA: 0x8a737e8
        public ISquadMembersModel SquadMembersModel => _squadMembersModel;

        // PORTED_RVA: 0x8a737f0
        public ISquadStartCheckModel SquadStartCheckModel => _squadStartCheckModel;

        // PORTED_RVA: 0x8a737f8
        public ISquadInvitesModel SquadInvitesModel => _squadInvitesModel;

        // PORTED_RVA: 0x8a73800
        public IPutMailboxModel PutMailboxModel => _mailboxModel;

        // PORTED_RVA: 0x8a73808
        public IMailboxModel MailboxModel => _mailboxModel;

        // PORTED_RVA: 0x8a73810
        public IDonateNotificationModel DonateNotificationModel => _donateNotificationModel;

        // PORTED_RVA: 0x8a73818
        public ISyncFakeLoadScreenModel SyncFakeLoadScreenModel => _syncFakeLoadScreenModel;

        // PORTED_RVA: 0x8a73820
        public ChangeHomeStateReminder Reminder => _reminder;

        // PORTED_RVA: 0x8a73828
        public ISquadScreenModel SquadScreenModel => _squadScreenModel;

        // PORTED_RVA: 0x8a73830
        public IDormitoryNotificationModel DormitoryNotificationModel => _dormitoryNotificationModel;

        // PORTED_RVA: 0x8a73838
        public ISquadBlockerModel SquadBlockerModel => _squadBlockerModel;

        // PORTED_RVA: 0x8a73840
        public IMetroEntranceModel MetroEntranceModel => _metroEntranceModel;

        // PORTED_RVA: 0x8a73848
        public IMetroTravelModel MetroTravelModel => _metroTravelModel;

        // PORTED_RVA: 0x8a73850
        public BroadcastMessageModel BroadcastMessageModel => _broadcastMessageModel;

        // PORTED_RVA: 0x8a73858
        public IMetroLocationNameModel MetroLocationNameModel => _metroLocationNameModel;

        // PORTED_RVA: 0x8a73860
        public ICraftRecipesModel CraftRecipesModel => _craftRecipesModel;

        // PORTED_RVA: 0x8a73868
        public ICreateClanResultModel CreateClanResultModel => _createClanResultModel;

        // PORTED_RVA: 0x8a73870
        public IQuickRatingStartModel QuickRatingStartModel => _quickRatingStartModel;

        // PORTED_RVA: 0x8a73878
        public IEntityUpdater<IQuickRatingGroupEntity> QuickRatingsUpdater => _quickRatingsUpdater;

        // PORTED_RVA: 0x8a73880
        public IQuickRatingModel QuickRatingModel => _quickRatingModel;

        // PORTED_RVA: 0x8a73888
        public IBattlePassModel BattlePassModel => _battlePassModel;

        // PORTED_RVA: 0x8a73890
        public IContractsModel ContractsModel => _contractsModel;

        // PORTED_RVA: 0x8a73898
        public INotificationModel NotificationModel => _notificationModel;

        // PORTED_RVA: 0x8a738a0
        public IBuilderValidationModel BuilderValidationModel => _builderValidationModel;

        // PORTED_RVA: 0x8a738a8
        public IBuilderSelectorModel BuilderSelectorModel => _builderSelectorModel;

        // PORTED_RVA: 0x8a738b0
        public IRentingOutStorageModel RentingOutStorageModel => _rentingOutStorageModel;

        // PORTED_RVA: 0x8a738b8
        public IApartmentPermissionsModels ApartmentPermissions => _apartmentPermissions;

        // PORTED_RVA: 0x8a738c0
        public IPopularityModel Popularity => _popularity;

        // PORTED_RVA: 0x8a738c8
        public IApartmentGradeModel ApartmentGrade => _apartmentGrade;

        // PORTED_RVA: 0x8a738d0
        public IApartmentVisitorsModel ApartmentVisitors => _apartmentVisitorsModel;

        // PORTED_RVA: 0x8a738d8
        public IBuilderUiInputModel BuilderUiInputModel => _builderUiInputModel;

        // PORTED_RVA: 0x8a738e0
        public IApartmentLikesModel ApartmentLikesModel => _apartmentLikesModel;

        // PORTED_RVA: 0x8a738e8
        public IApartmentVisitLimitModel ApartmentVisitLimit => _apartmentVisitLimit;

        // PORTED_RVA: 0x8a738f0
        public IRoomSkinGroupModel RoomSkinGroupModel => _roomSkinGroupModel;

        // PORTED_RVA: 0x8a738f8
        public IFurnitureNotificationModel FurnitureNotificationModel => _furnitureNotificationModel;

        // PORTED_RVA: 0x8a73900
        public IPvpEnterModel PvpEnterModel => _pvpEnterModel;

        // PORTED_RVA: 0x8a73908
        public IPvpRewardsModel PvpRewardsModel => _pvpRewardsModel;

        // PORTED_RVA: 0x8a73910
        public IChangeableChatMessagesModel PartyChatMessagesModel => _partyChatMessagesModel;

        // PORTED_RVA: 0x8a73918
        public TournamentMemberCollectionController Tournaments => _tournamentModels;

        // PORTED_RVA: 0x8a73920
        public ISyncCompletedTournamentsModel CompletedTournamentsModel { get; }

        // PORTED_RVA: 0x8a73928
        public SyncBattleKillsMonitorModel SyncBattleKillsMonitorModel { get; }

        // PORTED_RVA: 0x8a6b6b0
        public SyncModels(
            IEntityContext userEntityContext,
            IEntityContext battleEntityContext,
            ITimeController timeController,
            HashSet<string> clanBadwords,
            string badWordsRegexp,
            string languageCode,
            string showTsString,
            IUdpWrapper battleUdpWrapper,
            int serverTick,
            IPlayerUidProvider uidProvider,
            bool isParseBinaryLogs,
            bool binaryRepresentation,
            IBackwardsCompatibilityTournamentValidator tournamentValidator)
        {
            _userEntityContext = userEntityContext;
            _battleEntityContext = battleEntityContext;
            _timeController = timeController;
            _userEntities = new UserEntities(_userEntityContext);
            _userUpdater = new EntityUpdater<IUserEntity>(_userEntities.UserEntity);
            _userTempUpdater = new EntityUpdater<IUserTempEntity>(_userEntities.UserTempEntity);
            _binaryEntitiesLogModel = new BinaryEntitiesLogModel(isParseBinaryLogs);
            _battleModel = new BattleModel(_userUpdater, _userTempUpdater);

            var battleReferences = _battleEntityContext.References;
            var entitiesDescriptions = battleReferences.Get<IEntityDescription>("entities");
            var userReferences = _userEntityContext.References;
            IFriendDescription friendDescription = userReferences.Get<IFriendDescription>("friends")["0"];
            IClanMembersDescription clanMembersDescription = userReferences.Get<IClanMembersDescription>("clan_members")["0"];
            IApartmentDescription apartmentDescription = userReferences.Get<IApartmentDescription>("apartment")["0"];
            IPvpSettingsDescription pvpSettingsDescription = userReferences.Get<IPvpSettingsDescription>("pvp_settings")["0"];

            BadWordsModel badWordsModel = new BadWordsModel(badWordsRegexp);
            TimelineDiff timeline = new TimelineDiff();
            ClientWorldEntities simulatedEntities = new ClientWorldEntities(_battleEntityContext, timeController.BattleNow, true, _binaryEntitiesLogModel, _battleModel, uidProvider, badWordsModel);
            ClientWorldEntities serverEntities = new ClientWorldEntities(_battleEntityContext, timeController.BattleNow, false, _binaryEntitiesLogModel, _battleModel, uidProvider, badWordsModel);
            WorldEntitiesRequestParser serverParser = new WorldEntitiesRequestParser(serverEntities);
            WorldEntitiesRequestParser simulatedParser = new WorldEntitiesRequestParser(simulatedEntities);

            _tickModel = new TickModel();
            _lastUpdateTickModel = new TickModel();
            _inputGenerator = new BattleSyncUnreliableUdpInputGenerator(timeController.BattleNow);
            _battleEntities = new BattleEntities(
                _battleEntityContext,
                entitiesDescriptions,
                timeController,
                _inputGenerator,
                _engine,
                _binaryEntitiesLogModel,
                timeline,
                serverEntities,
                simulatedEntities,
                serverParser,
                simulatedParser,
                serverTick,
                binaryRepresentation);
            _userFieldsUpdater = new UserFieldsUpdater<IUserEntity>(_userEntities.UserEntity);
            _wholeModel = new WholeModel();
            _userTempModel = new UserTempModel(_userTempUpdater);
            _userModel = new UserModel(_userUpdater, _userTempModel, battleReferences.Get<IBattleDescription>("battles")["clan"], _tickModel, timeController.UserNow, uidProvider);
            _battleSessionModel = new BattleSessionModel();
            _userBattleModel = new UserBattleModel(_userTempUpdater);
            _findBattleModel = new FindBattleModel(_userTempUpdater, _userModel, _userBattleModel, _battleSessionModel);
            _entitiesModel = new EntitiesModel(_battleEntities, new BattleEntityModelFactory(timeController.BattleNow, _battleEntityContext, _tickModel));
            _mapPointsModel = new MapPointsModel(userReferences.Get<IMapPointDescription>("map_points"), timeController.UserNow, _userModel);
            _navGridModel = new NavGridModel(_battleEntities);
            _friendsModel = new FriendsModel(friendDescription, _userEntities.UserEntity.Friends, _userEntities.UserTempEntity);
            _clanExpBonusModel = new ClanExpBonusModel();
            _clanUpdater = new EntityUpdater<IClanEntity>(_userEntities.ClanEntity);
            _clanMembersModel = new ClanMembersModel(_userEntities.ClanEntity, _userEntities.ClanEntity.ClanMembers, TagDescription, userEntityContext.Timers, timeController.UserNow, clanMembersDescription, _clanExpBonusModel, 15000L);
            _clanModel = new ClanModel(_clanUpdater, badWordsModel, GetClanRegion(languageCode), clanBadwords);
            _clanConnectedModel = new ClanConnectedModel(_userEntities.UserTempEntity);
            _clanRequestsClientModel = new ClanRequestsClientModel(_clanModel, showTsString);
            _cachedClans = new CachedClansModel(timeController.UserNow, _userEntityContext, badWordsModel);
            _clanListModel = new ClanListModel();
            _friendInvites = new FriendInvitesModel(_friendsModel);
            _clanInvites = new ClanInvitesModel(_userTempModel.FieldClanInvites, _userModel, timeController.UserNow);
            _userDelayedResponseModel = new DelayedResponseModel(timeController.UserNow, 5000L);
            _battleDelayedResponseModel = new DelayedResponseModel(timeController.BattleNow, 5000L);
            _broadcastMessageModel = new BroadcastMessageModel();
            _restartTimeModel = new ServerRestartTimeModel();
            _engineModel = new EngineModel(_engine, _navGridModel, _entitiesModel, _battleEntityContext);
            _builderModel = new BuilderModel(_entitiesModel, _battleEntityContext.References.Get<IFurnitureDescription>("furniture"));
            _builderActionButtons = new BuilderActionButtons();
            _builderSelectorModel = new BuilderSelectorModel(_builderModel);
            _builderRoomSelectorModel = new BuilderRoomSelectorModel();
            _builderUiInputModel = new BuilderUiInputModel();
            _cameraModel = new CameraModel(55f, 25f, 20f, 35f);
            _inputSender = new global::LdoeClient.Controllers.SyncUnreliableUdpInputSender.SyncUnreliableUdpInputSender(timeController.BattleNow, serverTick, serverTick, battleUdpWrapper);
            _mapTransportsModel = new MapTransportsModel(_userEntities.UserTempEntity, _userEntityContext.References.Get<IMapTransportDescription>("map_transports"));
            _freeInventoryItems = new FreeInventoryItemsModel(_userEntityContext.References.Get<IFreeInventoryItemDescription>("free_inventory_items"), _userModel, _entitiesModel, _battleModel, _battleSessionModel, _tickModel);
            _autoPassSelectedLocationModel = new AutoPassSelectedLocationModel();
            _autoPassRewardModel = new AutoPassRewardModel(_userUpdater, _userEntityContext.References.Get<IInventoryItemDescription>("inventory_items"));
            _selectedMapPointModel = new SelectedMapPointModel(userEntityContext.References);
            _dormitoryUpdater = new EntityUpdater<IDormitoryEntity>(_userEntities.DormitoryEntity);
            _dormitoryModel = new DormitoryModel(_userUpdater, _userTempUpdater, _dormitoryUpdater);
            _dormitoryMembersModel = new DormitoryMembersModel(_dormitoryUpdater, TagDescription, userEntityContext.Timers, 15000L, uidProvider);
            _dormitoryMembersOnlineModel = new DormitoryMembersOnlineModel(_dormitoryMembersModel);
            _quickRatingStartModel = new QuickRatingStartModel(_userUpdater, _userTempUpdater);
            _quickRatingsUpdater = new EntityUpdater<IQuickRatingGroupEntity>(_userEntities.QuickRatingGroupEntity);
            _quickRatingModel = new QuickRatingModel(_quickRatingsUpdater, userReferences, _userUpdater);

            IContractSettingsDescription contractSettings = _userEntityContext.References.Get<IContractSettingsDescription>("contracts_settings")["0"];
            _contractsModel = new ContractsModel(_userUpdater, (ExpiringResource)_userModel.Resources[contractSettings.ContractsUpdateResource.Id], userEntityContext.Timers, _battleSessionModel, timeController.UserNow, timeController.BattleNow, contractSettings);
            _chatsModel = new ChatsModel(_userModel, _friendsModel, TagDescription, timeController.UserNow, timeController.BattleNow, badWordsModel, _clanMembersModel, _dormitoryMembersModel, _dormitoryModel, _quickRatingModel, uidProvider, _userTempUpdater.Entity.PartyMembers);
            _slumsModel = new SlumsModel(_userUpdater);
            _homeModel = new HomeModel(_slumsModel, _dormitoryModel, _userModel, _clanConnectedModel);
            _currentMapPointsModel = new CurrentMapPointsModel(_userModel, _clanModel, _dormitoryModel);

            List<IRoadModel> roads = new List<IRoadModel>();
            roads.Add(new RoadModel(timeController.UserNow));
            IDormitoryDescription dormitoryDescription = userReferences.Get<IDormitoryDescription>("dormitories")["0"];
            for (int i = 0; i < clanMembersDescription.Limit + dormitoryDescription.MembersLimit; i++)
            {
                roads.Add(new RoadModel(timeController.UserNow));
            }

            _globalMapUpdateModel = new GlobalMapUpdateModel();
            _globalMapRoads = new GlobalMapRoadsModel(_userModel.GlobalMapUserModel, roads, _homeModel, _clanMembersModel, _dormitoryMembersModel, _tickModel, _mapPointsModel, uidProvider);
            _mailboxModel = new MailboxModel();
            _squadModel = new SquadModel(_userTempUpdater, SquadSettingsDescription, timeController.UserNow);
            _squadMembersModel = new SquadMembersModel(_userTempUpdater, _squadModel, SquadSettingsDescription, TagDescription);
            _squadStartCheckModel = new SquadStartCheckModel(_squadModel, _squadMembersModel, _userModel);
            _squadInvitesModel = new SquadInvitesModel(_userTempUpdater, userReferences.Get<ISquadSettingsDescription>("squad_settings")["0"], _battleModel, _userModel);
            _donateNotificationModel = new DonateNotificationModel();
            _syncFakeLoadScreenModel = new SyncFakeLoadScreenModel(timeController.UserNow, _tickModel);
            _reminder = new ChangeHomeStateReminder();
            _squadScreenModel = new SquadScreenModel();
            _dormitoryNotificationModel = new DormitoryNotificationModel(_dormitoryModel, _tickModel, timeController.UserNow);
            _squadBlockerModel = new SquadBlockerModel(_userTempUpdater);

            IMetroDescription metroDescription = userReferences.Get<IMetroDescription>("metro")["0"];
            var resourceDescriptions = _userEntityContext.References.Get<IResourceDescription>("resources");
            _metroEntranceModel = new MetroEntranceModel(_userUpdater, _entitiesModel, timeController.UserNow, userEntityContext.Timers, metroDescription, _userModel.BusinessModel);
            _metroTravelModel = new MetroTravelModel(metroDescription, resourceDescriptions, _userUpdater, _userModel.GetResourceField<IResourceField>("silver"), timeController.UserNow, userEntityContext.Timers);
            _metroLocationNameModel = new MetroLocationNameModel(_userUpdater, badWordsModel);
            _playerEntitySetModel = new PlayerEntitySetModel(_userModel, _battleModel, _entitiesModel, _chatsModel);
            _leaveBattleModel = new LeaveBattleModel(_userModel, _userBattleModel, _battleModel, _metroEntranceModel, _entitiesModel, _homeModel, userEntityContext.References.Get<ISquadLocationDescription>("squad_locations"));
            _craftRecipesModel = new CraftRecipesModel(_userUpdater.Entity.CraftRecipeBook, _userModel.BusinessModel, battleReferences);
            _createClanResultModel = new CreateClanResultModel();
            _battlePassModel = new BattlePassModel(_userUpdater, timeController.UserNow);
            _notificationModel = new NotificationModel();
            _builderValidationModel = new BuilderValidationModel(_battleModel, serverEntities.WorldModel);
            _rentingOutStorageModel = new RentingOutStorageModel(_userUpdater.Entity);
            _apartmentPermissions = new ApartmentPermissionsModels(_userTempUpdater, _userUpdater.Entity.ApartmentPermissions);
            _popularity = new PopularityModel(_userTempUpdater);
            _apartmentLikesModel = new ApartmentLikesModel(_userUpdater);
            _apartmentVisitorsModel = new ApartmentVisitorsModel(_userTempUpdater);
            _apartmentGrade = new ApartmentGradeModel(_userUpdater, _userModel.GetResourceField<IResourceField>("gold"), _userModel.GetResourceField<IResourceField>("platinum"), _userTempModel.IsApartmentGradeInProgress);
            _apartmentVisitLimit = new ApartmentVisitLimitModel(apartmentDescription, _userUpdater);
            _roomSkinGroupModel = new RoomSkinGroupModel(_userUpdater);
            _furnitureNotificationModel = new FurnitureNotificationModel(_battleModel, _battleSessionModel, _entitiesModel, _userModel.FurnitureCollection);
            _pvpEnterModel = new PvpEnterModel(pvpSettingsDescription, timeController.UserNow, _userTempUpdater, _userModel.GetResourceField<IResourceField>(pvpSettingsDescription.PriceResource.Id));
            _pvpRewardsModel = new PvpRewardsModel(_userUpdater);
            _partyChatMessagesModel = new PartyChatMessagesModel(_userTempUpdater.Entity.PartyMembers.Chat);
            _tournamentModels = new TournamentMemberCollectionController(
                _userEntities.ClanEntity.TournamentsCollection,
                userEntityContext.References.Get<ClientTournamentRule>("tournaments_client").ToDictionary<ClientTournamentRule, string, ISharedTournamentRule>(rule => rule.Id, rule => rule),
                tournamentValidator);
            CompletedTournamentsModel = new SyncCompletedClanTournamentsModel();
            SyncBattleKillsMonitorModel = new SyncBattleKillsMonitorModel(_battleModel, _battleSessionModel, _entitiesModel);
        }

        // PORTED_RVA: 0x8a71340
        public void SetSyncHasVisible(IBoolFlagAdapter syncHasVisited)
        {
            _chatWarningsObserver = new ChatWarningsObserver(
                _chatsModel,
                _userModel,
                _homeModel,
                _dormitoryMembersModel,
                _clanMembersModel,
                _timeController.UserNow,
                _friendsModel,
                syncHasVisited);
            _chatWarningsObserver.AddListener();
        }

        // PORTED_RVA: 0x8a71494
        private void OnBattleSessionClosed()
        {
            ClearBattle();
        }

        // PORTED_RVA: 0x8a71524
        private void OnClanLeft()
        {
            _clanMembersModel.Clear();
            _clanRequestsClientModel.Clear();
        }

        // PORTED_RVA: 0x8a71640
        public void UpdateClanRegion(string languageCode)
        {
            _clanModel.CurrentSelectedLanguage = GetClanRegion(languageCode);
        }

        // PORTED_RVA: 0x8a70f6c
        private string GetClanRegion(string languageCode)
        {
            return _userEntityContext.References.Get<IClanLanguageDescription>("clan_languages").Contains(languageCode)
                ? languageCode
                : "en";
        }

        // PORTED_RVA: 0x8a716fc
        private void OnDormitoryLeft()
        {
            _dormitoryMembersModel.Clear();
        }

        // PORTED_RVA: 0x8a7171c
        public void Activate()
        {
            _battleEntities.AddListener();
            _playerEntitySetModel.AddListener();
            _userModel.ClanLeft += OnClanLeft;
            _userModel.AddListener();
            _clanConnectedModel.AddListener();
            _entitiesModel.AddListener();
            _battleModel.BattleStarted += OnBattleStarted;
            _battleSessionModel.CurrentBattleSessionClosed += OnBattleSessionClosed;
            _battleModel.AddListener();
            _userBattleModel.AddListener();
            _findBattleModel.AddListener();
            _friendInvites.AddListener();
            _clanInvites.AddListener();
            _engineModel.AddListener();
            _globalMapRoads.AddListener();
            _userTempModel.AddListener();
            _clanModel.AddListener();
            _freeInventoryItems.AddListener();
            _autoPassRewardModel.AddListener();
            _slumsModel.AddListener();
            _dormitoryModel.Left += OnDormitoryLeft;
            _dormitoryModel.AddListeners();
            _homeModel.AddListeners();
            _syncFakeLoadScreenModel.AddListener();
            _dormitoryMembersOnlineModel.AddListener();
            _squadModel.AddListener();
            _squadInvitesModel.AddListener();
            _dormitoryNotificationModel.AddListener();
            _squadBlockerModel.AddListener();
            _metroEntranceModel.AddListener();
            _metroTravelModel.AddListener();
            _craftRecipesModel.AddListeners();
            _quickRatingStartModel.AddListener();
            _quickRatingModel.AddListeners();
            _battlePassModel.AddListeners();
            _contractsModel.AddListener();
            _builderSelectorModel.AddListeners();
            _rentingOutStorageModel.AddListeners();
            _apartmentPermissions.AddListeners();
            _popularity.AddListeners();
            _apartmentLikesModel.AddListeners();
            _apartmentGrade.AddListeners();
            _apartmentVisitorsModel.AddListeners();
            _apartmentVisitLimit.AddListeners();
            _roomSkinGroupModel.AddListeners();
            _furnitureNotificationModel.AddListeners();
            _pvpEnterModel.AddListeners();
            _pvpRewardsModel.AddListeners();
            SyncBattleKillsMonitorModel.AddListeners();
            _tournamentModels.Activate();
        }

        // PORTED_RVA: 0x8a7200c
        public void Deactivate()
        {
            _battleEntities.RemoveListener();
            _playerEntitySetModel.RemoveListener();
            _userModel.ClanLeft -= OnClanLeft;
            _userModel.RemoveListener();
            _battleModel.BattleStarted -= OnBattleStarted;
            _battleSessionModel.CurrentBattleSessionClosed -= OnBattleSessionClosed;
            _battleModel.RemoveListener();
            _userBattleModel.RemoveListener();
            _clanConnectedModel.RemoveListener();
            _entitiesModel.RemoveListener();
            _findBattleModel.RemoveListener();
            _friendInvites.RemoveListener();
            _clanInvites.RemoveListener();
            _engineModel.RemoveListener();
            _globalMapRoads.RemoveListener();
            _userTempModel.RemoveListener();
            _clanModel.RemoveListener();
            _freeInventoryItems.RemoveListener();
            _autoPassRewardModel.RemoveListener();
            _slumsModel.RemoveListener();
            _dormitoryModel.Left -= OnDormitoryLeft;
            _dormitoryModel.RemoveListeners();
            _homeModel.RemoveListeners();
            _chatWarningsObserver?.RemoveListener();
            _syncFakeLoadScreenModel.RemoveListener();
            _mailboxModel.Dispose();
            _dormitoryMembersOnlineModel.RemoveListener();
            _squadModel.RemoveListener();
            _squadInvitesModel.RemoveListener();
            _squadMembersModel.Clear();
            _dormitoryNotificationModel.RemoveListener();
            _squadBlockerModel.RemoveListener();
            _metroEntranceModel.RemoveListener();
            _metroTravelModel.RemoveListener();
            _craftRecipesModel.RemoveListeners();
            _quickRatingStartModel.RemoveListener();
            _quickRatingModel.RemoveListeners();
            _contractsModel.RemoveListener();
            _cachedClans.RemoveListeners();
            _battlePassModel.RemoveListeners();
            _builderSelectorModel.RemoveListeners();
            _rentingOutStorageModel.RemoveListeners();
            _apartmentPermissions.RemoveListeners();
            _popularity.RemoveListeners();
            _apartmentLikesModel.RemoveListeners();
            _apartmentGrade.RemoveListeners();
            _apartmentVisitorsModel.RemoveListeners();
            _apartmentVisitLimit.RemoveListeners();
            _roomSkinGroupModel.RemoveListeners();
            _furnitureNotificationModel.RemoveListeners();
            _pvpEnterModel.RemoveListeners();
            _pvpRewardsModel.RemoveListeners();
            SyncBattleKillsMonitorModel.RemoveListeners();
            _tournamentModels.Deactivate();
        }

        // PORTED_RVA: 0x8a72970
        private void OnBattleStarted()
        {
            _syncBattleModels = new SyncBattleModels(
                _battleEntities.ServerEntities.WorldModel,
                _battleEntities,
                _entitiesModel,
                _metroEntranceModel,
                _apartmentLikesModel,
                _battleEntityContext,
                _navGridModel,
                _builderModel,
                _userModel,
                _contractsModel,
                _timeController.BattleNow,
                _tickModel);
            _syncBattleModels.AddListener();
        }

        // PORTED_RVA: 0x8a71498
        private void ClearBattle()
        {
            ClientLogger.Log("SyncModels.ClearBattle");
            _battleModel.Clear();
            _leaveBattleModel.Clear();
            _syncBattleModels.RemoveListener();
            _syncBattleModels = null;
        }
    }
}
