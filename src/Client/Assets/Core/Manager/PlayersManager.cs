using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Versions;
using Assets.Core.Sync.SingleAdapters;
using Framework.Legacy.Core.Awaiter;
using LdoeClient.Controllers;
using LdoeClient.Models.Chat;
using LdoeClient.Models.Friends;
using Models.Unit;
using Utils.Runtime;

namespace Assets.Core.Manager
{
    public class PlayersManager : ManagerBase, ISaveManager, ISerializableObject
    {
        private IShopInboxSyncItemsController _shopInboxSyncItemsController;
        private BoolFlagAdapter _hasVisitedSync;
        private IResource _healerSpawnResource;

        public event Action OnPlayerCharacterChanged;

        public bool IsSerializable => true;
        public Player Self { get; private set; }

        protected override async IAwaiter<Unit> OnInit(GameManager manager, IDictionary<string, object> data)
        {
            ISyncModels syncModels = Manager.SyncGameManager.Models;
            IChatsModel chatsModel = syncModels.ChatsModel;
            IFriendInvitesModel friendInvitesModel = syncModels.FriendInvitesModel;

            Dictionary<string, object> additionalFields = new Dictionary<string, object>
            {
                { "signature_check", CheatsChecker.SignatureResult },
                { "activities", CheatsChecker.ActivityResult },
                { "rooted", CheatsChecker.SuResult },
                { "cheats", CheatsChecker.CheaterAppsInstalled }
            };
            manager.Player.Context.AnalyticsManager.CustomTrack(true, true, "status_init", "cheater_check", "security", 1, "", additionalFields);

            // DISABLED_SCOPE: ShopInboxSyncItems & Sync BlackList skipped in offline mode
            if (chatsModel != null && Self.BlackList != null)
            {
                chatsModel.BlackListModel = Self.BlackList;
            }
            if (friendInvitesModel != null && Self.BlackList != null)
            {
                friendInvitesModel.BlackListModel = Self.BlackList;
            }

            _healerSpawnResource = Self.Resources["healer_spawn"];
            _healerSpawnResource.AmountChanged += OnHealerSpawnResourceChanged;

            Manager.References.Rewards["reset_player_character"].Reward.Award(Self.Character);

            foreach (IActionDescription gift in Self.References.Gifts.Values)
            {
                if (Self.Gifts.Check(Self, gift))
                {
                    Self.Gifts.Make(Self, gift);
                }
            }

            _hasVisitedSync = new BoolFlagAdapter(Self.BoolFlags["sync_has_visited"]);
            _hasVisitedSync.AddListeners();
            syncModels.SetSyncHasVisible(_hasVisitedSync);

            await AsyncExtensions.WaitForConditionAsync(() => Manager.AnalyticsManager.IsInitialized);

            Self.OnCharacterUpdated += CallCharacterUpdated;
            CallCharacterUpdated();
            return Unit.unit;
        }

        public void SetPlayer(Player player)
        {
            Self = player;
        }

        private void CallCharacterUpdated()
        {
            OnPlayerCharacterChanged?.Invoke();
        }

        public void OfferVersions()
        {
            foreach (VersionDescription version in Self.References.Versions.Values)
            {
                if (version.Active)
                {
                    Self.Versions.Offer(Self, version);
                }
            }
        }

        private void OnHealerSpawnResourceChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (Math.Abs(oldvalue - newvalue) > 0.01)
            {
                Manager.AnalyticsManager.CustomTrack(true, true, "ads", "healer", "coming", 1, "", null);
            }
        }

        protected override void OnUpdate()
        {
        }

        public override void Dispose()
        {
            if (Self != null)
            {
                Self.OnCharacterUpdated -= CallCharacterUpdated;
                Self.Dispose();
            }

            if (_healerSpawnResource != null)
            {
                _healerSpawnResource.AmountChanged -= OnHealerSpawnResourceChanged;
            }

            if (_shopInboxSyncItemsController != null)
            {
                _shopInboxSyncItemsController.Dispose();
            }

            if (_hasVisitedSync != null)
            {
                _hasVisitedSync.RemoveListeners();
            }
        }

        public void Serialize(ISerializeWriter writer)
        {
            Self.Serialize(writer);
        }
    }
}
