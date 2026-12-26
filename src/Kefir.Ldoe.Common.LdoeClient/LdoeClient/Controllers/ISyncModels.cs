// PORTED_CLASS: LdoeClient.Controllers.ISyncModels
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Controllers.Battle.ClientDebugger;
using LdoeClient.Controllers.SyncUnreliableUdpInputGenerator;
using LdoeClient.Controllers.SyncUnreliableUdpInputSender;
using LdoeClient.Models;
using LdoeClient.Models.Apartment;
using LdoeClient.Models.Apartment.Permissions;
using LdoeClient.Models.AutoPass;
using LdoeClient.Models.Battle;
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
using LdoeClient.Models.SingleAdapters;
using LdoeClient.Models.Skins;
using LdoeClient.Models.Squad;
using LdoeClient.Models.Tournaments;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.Tag;

namespace LdoeClient.Controllers
{
    public interface ISyncModels : IController
    {
        ISyncBattleModels SyncBattleModels { get; }
        SyncPlayerScreenValue PlayerScreenValue { get; }
        ITagDescription TagDescription { get; }
        IEntities UserEntities { get; }
        IBattleEntities BattleEntities { get; }
        IWholeModel WholeModel { get; }
        IUserTempModel UserTempModel { get; }
        IUserModel UserModel { get; }
        IUserBattleModel UserBattleModel { get; }
        IFindBattleModel FindBattleModel { get; }
        IBattleSessionModel BattleSessionModel { get; }
        IFriendsModel FriendsModel { get; }
        IClanModel ClanModel { get; }
        IClanMembersModel ClanMembersModel { get; }
        IClanConnectedModel ClanConnectedModel { get; }
        IClanRequestsClientModel ClanRequestsClientModel { get; }
        IEntitiesModel EntitiesModel { get; }
        INavGridModel NavGridModel { get; }
        CachedClansModel CachedClans { get; }
        ClanListModel ClanListModel { get; }
        IBattleModel BattleModel { get; }
        IDelayedResponseModel UserDelayedResponseModel { get; }
        IChatsModel ChatsModel { get; }
        IServerRestartTimeModel RestartTimeModel { get; }
        IFriendInvitesModel FriendInvitesModel { get; }
        IClanInvitesModel ClanInvitesModel { get; }
        IUpdater<IEntity> UserFieldsUpdater { get; }
        IEntityUpdater<IUserEntity> UserUpdater { get; }
        BattleSyncUnreliableUdpInputGenerator InputGenerator { get; }
        ISyncUnreliableUdpInputSender InputSender { get; }
        ITickModel TickModel { get; }
        ITickModel LastUpdateTickModel { get; }
        IBinaryEntitiesLogModel BinaryEntitiesLogModel { get; }
        BuilderModel BuilderModel { get; }
        BuilderActionButtons BuilderActionButtons { get; }
        IDelayedResponseModel BattleDelayedResponseModel { get; }
        ICameraModel CameraModel { get; }
        IGlobalMapUpdateModel GlobalMapUpdateModel { get; }
        IGlobalMapRoadsModel GlobalMapRoadsModel { get; }
        ILeaveBattleModel LeaveBattleModel { get; }
        MapTransportsModel MapTransportsModel { get; }
        IEntityUpdater<IUserTempEntity> UserTempUpdater { get; }
        IEntityUpdater<IClanEntity> ClanUpdater { get; }
        IFreeInventoryItemsModel FreeInventoryItems { get; }
        IAutoPassSelectedLocationModel AutoPassSelectedLocationModel { get; }
        IAutoPassRewardModel AutoPassRewardModel { get; }
        ISelectedMapPointModel SelectedMapPointModel { get; }
        IEntityUpdater<IDormitoryEntity> DormitoryUpdater { get; }
        IDormitoryModel DormitoryModel { get; }
        IDormitoryMembersModel DormitoryMembersModel { get; }
        IDormitoryMembersOnlineModel DormitoryMembersOnlineModel { get; }
        ISlumsModel SlumsModel { get; }
        IHomeModel HomeModel { get; }
        IMapPointsModel MapPointsModel { get; }
        ICurrentMapPointsModel CurrentMapPointsModel { get; }
        ISquadModel SquadModel { get; }
        ISquadMembersModel SquadMembersModel { get; }
        ISquadInvitesModel SquadInvitesModel { get; }
        ISquadStartCheckModel SquadStartCheckModel { get; }
        IPutMailboxModel PutMailboxModel { get; }
        IMailboxModel MailboxModel { get; }
        ISyncFakeLoadScreenModel SyncFakeLoadScreenModel { get; }
        ChangeHomeStateReminder Reminder { get; }
        ISquadScreenModel SquadScreenModel { get; }
        IDonateNotificationModel DonateNotificationModel { get; }
        IDormitoryNotificationModel DormitoryNotificationModel { get; }
        ISquadBlockerModel SquadBlockerModel { get; }
        IMetroEntranceModel MetroEntranceModel { get; }
        IMetroTravelModel MetroTravelModel { get; }
        BroadcastMessageModel BroadcastMessageModel { get; }
        IMetroLocationNameModel MetroLocationNameModel { get; }
        ICraftRecipesModel CraftRecipesModel { get; }
        ICreateClanResultModel CreateClanResultModel { get; }
        IQuickRatingStartModel QuickRatingStartModel { get; }
        IEntityUpdater<IQuickRatingGroupEntity> QuickRatingsUpdater { get; }
        IQuickRatingModel QuickRatingModel { get; }
        IContractsModel ContractsModel { get; }
        IBattlePassModel BattlePassModel { get; }
        INotificationModel NotificationModel { get; }
        IBuilderValidationModel BuilderValidationModel { get; }
        IBuilderSelectorModel BuilderSelectorModel { get; }
        IRentingOutStorageModel RentingOutStorageModel { get; }
        IApartmentPermissionsModels ApartmentPermissions { get; }
        IPopularityModel Popularity { get; }
        IApartmentVisitorsModel ApartmentVisitors { get; }
        IBuilderUiInputModel BuilderUiInputModel { get; }
        IApartmentGradeModel ApartmentGrade { get; }
        IApartmentLikesModel ApartmentLikesModel { get; }
        IApartmentVisitLimitModel ApartmentVisitLimit { get; }
        IRoomSkinGroupModel RoomSkinGroupModel { get; }
        IFurnitureNotificationModel FurnitureNotificationModel { get; }
        IPvpEnterModel PvpEnterModel { get; }
        IPvpRewardsModel PvpRewardsModel { get; }
        IChangeableChatMessagesModel PartyChatMessagesModel { get; }
        TournamentMemberCollectionController Tournaments { get; }
        ISyncCompletedTournamentsModel CompletedTournamentsModel { get; }
        SyncBattleKillsMonitorModel SyncBattleKillsMonitorModel { get; }
        void UpdateClanRegion(string languageCode);
        void SetSyncHasVisible(IBoolFlagAdapter syncHasVisited);
    }
}
