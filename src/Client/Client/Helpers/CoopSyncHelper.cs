// PORTED_CLASS: Client.Helpers.CoopSyncHelper
namespace Client.Helpers
{
    public static class CoopSyncHelper
    {
        public enum MessageTarget
        {
            User = 0,
            Battle = 1,
        }

        public enum GoToCoopHubFailReason
        {
            Unknown = 0,
            ByToken = 1,
            Appearance = 2,
            ClusterNotFound = 3,
            InitParty = 4,
            JoinParty = 5,
            StartWaitingRoom = 6,
        }

        // PORTED_RVA: 0x4eb5788
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>> GoToCoopHub(global::Assets.Core.Manager.GameManager manager, global::System.Threading.CancellationToken cancellationToken)
        {
            if (!manager.SyncContext.SyncGameManager.Models.UserModel.AppearanceModel.IsSkinSchemeSelected)
            {
                global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> appearanceResult = await SetAppearance(manager);
                if (appearanceResult.IsLeft)
                {
                    global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason reason = cancellationToken.IsCancellationRequested
                        ? global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.ByToken
                        : global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.Appearance;
                    return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(reason);
                }
            }

            global::Framework.Legacy.Core.Either.IEither<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue> result = manager.Player.Context.SyncModels.UserEntities.UserEntity.Party.InParty
                ? await JoinWaitingRoom(manager, cancellationToken)
                : await InitPartyAndCreateWaitingRoom(manager, cancellationToken);

            if (cancellationToken.IsCancellationRequested)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.ClusterNotFound);
            }

            return result;
        }

        // PORTED_RVA: 0x4eb5870
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>> JoinWaitingRoom(global::Assets.Core.Manager.GameManager manager, global::System.Threading.CancellationToken cancellationToken)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> clusterResult = await GetCluster(manager);
            if (clusterResult.IsLeft)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.ClusterNotFound);
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.ByToken);
            }

            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> joinResult = await SendMessage(
                manager.RequestManager,
                new global::Models.PartyRoom.UdpUserJoinPartyWaitingRoomMessage(clusterResult.AsRight.AsString()),
                global::Client.Helpers.CoopSyncHelper.MessageTarget.User);

            if (joinResult.IsLeft)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.JoinParty);
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.ByToken);
            }

            return new global::Framework.Legacy.Core.Either.Right<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Models.Extensions.ValueExtensions.Consts.Ok);
        }

        // PORTED_RVA: 0x4eb5958
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> AcceptBattleInvite(global::Assets.Core.Manager.GameManager manager)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> result = await SendMessage(
                manager.RequestManager,
                new global::Models.Message.UdpUserAcceptBattleInviteMessage(),
                global::Client.Helpers.CoopSyncHelper.MessageTarget.User);

            if (result.IsRight)
            {
                manager.AnalyticsManager.AnalyticsCoopController.ClanCoopReadyCheck(global::Assets.Core.Models.Analytics.ClanCoopReadyCheckAnalyticsMark.Ready);
            }

            return result;
        }

        // PORTED_RVA: 0x4eb5a20
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> RejectBattleInvite(global::Assets.Core.Manager.GameManager manager)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> result = await SendMessage(
                manager.RequestManager,
                new global::Models.Message.UdpRejectBattleInviteMessage(),
                global::Client.Helpers.CoopSyncHelper.MessageTarget.User);

            if (result.IsRight)
            {
                manager.AnalyticsManager.AnalyticsCoopController.ClanCoopReadyCheck(global::Assets.Core.Models.Analytics.ClanCoopReadyCheckAnalyticsMark.NotReady);
            }

            return result;
        }

        // PORTED_RVA: 0x4eb5ae8
        private static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>> InitPartyAndCreateWaitingRoom(global::Assets.Core.Manager.GameManager manager, global::System.Threading.CancellationToken cancellationToken)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> initResult = await SendMessage(
                manager.RequestManager,
                new global::Models.PartyRoom.UdpUserInitPartyRoomMessage(),
                global::Client.Helpers.CoopSyncHelper.MessageTarget.User);

            if (initResult.IsLeft)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.InitParty);
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.ByToken);
            }

            _ = SendPartyInitAnalytics(manager);

            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> clusterResult = await GetCluster(manager);
            if (clusterResult.IsLeft)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.ClusterNotFound);
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.ByToken);
            }

            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> startResult = await SendMessage(
                manager.RequestManager,
                new global::Models.PartyRoom.UdpUserStartPartyWaitingRoom(clusterResult.AsRight.AsString()),
                global::Client.Helpers.CoopSyncHelper.MessageTarget.User);

            if (startResult.IsLeft)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.StartWaitingRoom);
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason.ByToken);
            }

            return new global::Framework.Legacy.Core.Either.Right<global::Client.Helpers.CoopSyncHelper.GoToCoopHubFailReason, global::Framework.Legacy.Core.Value.IValue>(global::Models.Extensions.ValueExtensions.Consts.Ok);
        }

        // PORTED_RVA: 0x4eb5bd0
        private static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Custom.Async.Unit> SendPartyInitAnalytics(global::Assets.Core.Manager.GameManager manager)
        {
            global::Models.Entities.PartyRoom.UserParty party = manager.Player.Context.SyncModels.UserEntities.UserEntity.Party;
            await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(() => !string.IsNullOrEmpty(party.PartyId));
            manager.Player.Context.AnalyticsManager.CustomTrack(true, true, "party", "created", party.PartyId, 1, "", null);
            return global::Framework.Legacy.Core.Custom.Async.Unit.unit;
        }

        // PORTED_RVA: 0x4eb5c9c
        private static global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> SetAppearance(global::Assets.Core.Manager.GameManager manager)
        {
            global::Assets.Core.Models.Resources.IResourceCollection stats = manager.Player.Character.Stats;
            int genderAmount = (int)stats["gender"].GetAmount();
            string gender = genderAmount != 0 ? "female" : "male";
            global::System.Collections.Generic.Dictionary<string, string> appearance = new global::System.Collections.Generic.Dictionary<string, string>();
            appearance.Add("skin_color", ((int)stats["skin_color"].GetAmount()).ToString());
            appearance.Add("hair_color", ((int)stats["hair_color"].GetAmount()).ToString());
            appearance.Add("haircut", ((int)stats["hair"].GetAmount() + 1).ToString());
            appearance.Add("beard", genderAmount != 0 ? "0" : ((int)stats["beard"].GetAmount() + 1).ToString());
            global::LdoeClient.Callbacks.AsyncCallbacks callbacks = new global::LdoeClient.Callbacks.AsyncCallbacks();
            manager.Player.Context.SyncContext.SyncGameManager.Senders.SetAppearanceMessageSender.Send(gender, appearance, callbacks);
            return callbacks.GetResultAsync();
        }

        // PORTED_RVA: 0x4eb6430
        public static global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> SendMessage(global::Assets.Core.Manager.GameManager manager, global::Framework.Legacy.Core.Message.IMessage message, global::Client.Helpers.CoopSyncHelper.MessageTarget target)
        {
            return SendMessage(manager?.RequestManager, message, target);
        }

        // PORTED_RVA: 0x4eb6444
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> SendMessage(global::Assets.Core.Manager.RequestManager requestManager, global::Framework.Legacy.Core.Message.IMessage message, global::Client.Helpers.CoopSyncHelper.MessageTarget target)
        {
            var udpHost = requestManager?.BtlConnection?.UdpHost;
            global::LdoeClient.Network.IUdpWrapper wrapper = udpHost == null
                ? null
                : (target == global::Client.Helpers.CoopSyncHelper.MessageTarget.User
                    ? udpHost.UdpUserWrapper
                    : udpHost.UdpBattleWrapper);
            if (wrapper == null)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>(
                    new global::Framework.Legacy.Core.Value.StringValue("offline"));
            }
            global::LdoeClient.Callbacks.AsyncCallbacks callbacks = new global::LdoeClient.Callbacks.AsyncCallbacks();
            wrapper.SendMessage(message, callbacks);
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> result = await callbacks.GetResultAsync();
            _ = result.IsLeft;
            return result;
        }

        // PORTED_RVA: 0x4eb6534
        public static global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> GetCluster(global::Assets.Core.Manager.GameManager manager)
        {
            global::Framework.Legacy.Core.Awaiter.Awaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> awaiter =
                new global::Framework.Legacy.Core.Awaiter.Awaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>>();
            if (!string.IsNullOrEmpty(manager.SyncGameManager.Models.UserModel.ClusterId))
            {
                awaiter.Complete(new global::Framework.Legacy.Core.Either.Right<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>(
                    new global::Framework.Legacy.Core.Value.StringValue(manager.SyncGameManager.Models.UserModel.ClusterId)));
            }
            else
            {
                manager.SyncGameManager.ClusterSelector.GetCluster(cluster =>
                {
                    awaiter.Complete(new global::Framework.Legacy.Core.Either.Right<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>(
                        new global::Framework.Legacy.Core.Value.StringValue(cluster)));
                });
            }

            return awaiter;
        }
    }
}
