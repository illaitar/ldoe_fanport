// PORTED_CLASS: Assets.Core.ConfirmedAction.CompletedClanTournamentsModel
namespace Assets.Core.ConfirmedAction
{
    public class CompletedClanTournamentsModel
    {
        private readonly global::Assets.Core.Models.Users.Player _player;
        private readonly global::Assets.Core.ConfirmedAction.ConfirmedActionHandler _confirmedActionHandler;
        private readonly global::Assets.Core.ConfirmedAction.ConfirmedActionHandler _adminConfirmedActionHandler;
        private bool _requestedTournamentRewards;
        private global::Assets.Core.Any.SimpleCancellationToken _cancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
        private readonly global::System.Lazy<global::Framework.Legacy.Core.Message.IMessage> _requestRewardsMessage =
            new global::System.Lazy<global::Framework.Legacy.Core.Message.IMessage>(() => new global::Models.Message.RequestTournamentRewardsMessage());
        private global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> _requestRewardsAwaiter;
        private global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> _confirmAfterSaveAwaiter;
        private global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> _adminConfirmAfterSaveAwaiter;
        private const string _completedClanTournaments = "completed_clan_tournaments";
        private const string _adminCompletedClanTournaments = "admin_completed_clan_tournaments";
        private const string _completionState = "completion_state";
        private const string _persistedState = "persisted";
        private const string _awardedIndices = "awarded_indices";
        private const string _elseBranchIndices = "else_branch_indices";

        // PORTED_RVA: 0x5769638
        public event global::System.Action<string> TournamentCompleted;

        // PORTED_RVA: 0x5769798
        public CompletedClanTournamentsModel(global::Assets.Core.Models.Users.Player player)
        {
            _player = player;
            _confirmedActionHandler = new global::Assets.Core.ConfirmedAction.ConfirmedActionHandler(player.Context.SaveProvider, player.Context.SyncContext.RequestManager);
            _adminConfirmedActionHandler = new global::Assets.Core.ConfirmedAction.ConfirmedActionHandler(player.Context.SaveProvider, player.Context.SyncContext.RequestManager);
        }

        // PORTED_RVA: 0x5769a94
        public void Init()
        {
            _cancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
            _player.Context.SyncModels.CompletedTournamentsModel.TournamentCompleted += OnTournamentCompleted;
            _player.Context.SyncModels.CompletedTournamentsModel.AdminTournamentCompleted += OnAdminTournamentCompleted;
        }

        // PORTED_RVA: 0x5769d64
        public void RequestTournamentRewards()
        {
            _requestedTournamentRewards = true;
        }

        // PORTED_RVA: 0x5769d70
        public async void Update()
        {
            if (!_requestedTournamentRewards || _requestRewardsAwaiter != null || _cancellationToken.IsCancelled)
            {
                return;
            }

            _requestRewardsAwaiter = global::Client.Helpers.CoopSyncHelper.SendMessage(
                _player.Context.SyncContext.RequestManager,
                _requestRewardsMessage.Value,
                global::Client.Helpers.CoopSyncHelper.MessageTarget.User);

            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> result =
                await global::Assets.Core.Extensions.AsyncExtensions.ContinueInMainThread(_requestRewardsAwaiter);

            if (!_cancellationToken.IsCancelled)
            {
                if (result.IsRight)
                {
                    _requestedTournamentRewards = false;
                }

                _requestRewardsAwaiter = null;
            }
        }

        // PORTED_RVA: 0x5769e18
        public bool IsTournamentCompleted(string tournamentId)
        {
            global::Assets.Core.Models.Users.PlayerStorageModel storage = _player.PlayerStorages.GetModel(_completedClanTournaments);
            global::System.Collections.Generic.IDictionary<string, object> node = global::Extensions.RawNodeExtension.TryGetNode(storage.PropertiesNode, tournamentId);
            return global::Extensions.RawNodeExtension.GetInt(node, _completionState, 0) == (int)global::Models.Model.Ratings.History.TournamentMemberAwardState.FinishedAwarded;
        }

        // PORTED_RVA: 0x5769ebc
        public global::Assets.Core.Extensions.PooledSet<int> GetTournamentAwardedIndices(string tournamentId)
        {
            global::Assets.Core.Models.Users.PlayerStorageModel storage = _player.PlayerStorages.GetModel(_completedClanTournaments);
            global::System.Collections.Generic.IDictionary<string, object> node = global::Extensions.RawNodeExtension.TryGetNode(storage.PropertiesNode, tournamentId);
            return InnerGetIndices(node, _awardedIndices);
        }

        // PORTED_RVA: 0x5769fd0
        public global::Assets.Core.Extensions.PooledSet<int> GetTournamentElseBranchIndices(string tournamentId)
        {
            global::Assets.Core.Models.Users.PlayerStorageModel storage = _player.PlayerStorages.GetModel(_completedClanTournaments);
            global::System.Collections.Generic.IDictionary<string, object> node = global::Extensions.RawNodeExtension.TryGetNode(storage.PropertiesNode, tournamentId);
            return InnerGetIndices(node, _elseBranchIndices);
        }

        // PORTED_RVA: 0x576a060
        private void OnTournamentCompleted(global::System.ValueTuple<string, string, global::Models.Model.Ratings.History.TournamentMemberAwardState, int> data)
        {
            string ruleId = data.Item1;
            string tournamentId = data.Item2;
            global::Models.Model.Ratings.History.TournamentMemberAwardState awardState = data.Item3;
            int place = data.Item4;

            global::Assets.Core.Models.Users.PlayerStorageModel storage = _player.PlayerStorages.GetModel(_completedClanTournaments);
            global::System.Collections.Generic.IDictionary<string, object> node = global::Extensions.RawNodeExtension.TryGetNode(storage.PropertiesNode, tournamentId);
            if (global::Extensions.RawNodeExtension.GetInt(node, _completionState, 0) > 0)
            {
                if (global::Extensions.RawNodeExtension.GetInt(node, _persistedState, 0) <= 0)
                {
                    ConfirmAfterSave(tournamentId, _cancellationToken, _completedClanTournaments);
                    return;
                }

                _confirmedActionHandler.ConfirmImmediately(new global::Models.Message.ConfirmTournamentRewardsMessage(tournamentId), _cancellationToken);
                return;
            }

            if (awardState == global::Models.Model.Ratings.History.TournamentMemberAwardState.FinishedAwarded)
            {
                if (ValidateRequest(tournamentId, ruleId, place, out global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> rewards))
                {
                    global::System.ValueTuple<global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<int>> awarded = AwardRewards(rewards);
                    SaveRewardToPlayerStorage(storage, global::Models.Model.Ratings.History.TournamentMemberAwardState.FinishedAwarded, tournamentId, awarded.Item1, awarded.Item2);
                    SendGetRewardsForClanTournamentsAnalytics(ruleId, place);
                    ConfirmAfterSave(tournamentId, _cancellationToken, _completedClanTournaments);
                    TournamentCompleted?.Invoke(tournamentId);
                }

                return;
            }

            if (awardState == global::Models.Model.Ratings.History.TournamentMemberAwardState.FinishedNotAwarded)
            {
                _confirmedActionHandler.ConfirmImmediately(new global::Models.Message.ConfirmTournamentRewardsMessage(tournamentId), _cancellationToken);
                return;
            }

            string message = string.Format("OnTournamentCompleted Unexpected awardState {0} for tournament {1}", awardState, tournamentId);
            global::Assets.Core.Manager.CrashlyticsManager.LogFirstException(new global::Assets.Core.Exceptions.FirstCustomException(message, new global::System.Diagnostics.StackTrace().ToString()));
            _confirmedActionHandler.ConfirmImmediately(new global::Models.Message.ConfirmTournamentRewardsMessage(tournamentId), _cancellationToken);
        }

        // PORTED_RVA: 0x576a3c0
        private global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> ConfirmAfterSave(string tournamentId, global::Assets.Core.Any.SimpleCancellationToken cancellationToken, string storageKey)
        {
            if (_confirmAfterSaveAwaiter == null || _confirmAfterSaveAwaiter.IsCompleted)
            {
                _confirmAfterSaveAwaiter = InnerConfirmAfterSave(tournamentId, cancellationToken, storageKey, _confirmedActionHandler);
            }

            return _confirmAfterSaveAwaiter;
        }

        // PORTED_RVA: 0x576b288
        private global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> AdminConfirmAfterSave(string tournamentId, global::Assets.Core.Any.SimpleCancellationToken cancellationToken, string storageKey)
        {
            if (_adminConfirmAfterSaveAwaiter == null || _adminConfirmAfterSaveAwaiter.IsCompleted)
            {
                _adminConfirmAfterSaveAwaiter = InnerConfirmAfterSave(tournamentId, cancellationToken, storageKey, _adminConfirmedActionHandler);
            }

            return _adminConfirmAfterSaveAwaiter;
        }

        // PORTED_RVA: 0x576b158
        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> InnerConfirmAfterSave(string tournamentId, global::Assets.Core.Any.SimpleCancellationToken cancellationToken, string storageKey, global::Assets.Core.ConfirmedAction.ConfirmedActionHandler handler)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> result =
                await handler.ConfirmAfterSave(new global::Models.Message.ConfirmTournamentRewardsMessage(tournamentId), cancellationToken);
            await global::Assets.Core.Extensions.MainThreadSynchronizer.WaitForMainThread();
            if (!result.IsLeft)
            {
                if (cancellationToken.IsCancelled)
                {
                    return global::Models.Extensions.ValueExtensions.Consts.OperationCanceledLeft;
                }

                global::Assets.Core.Models.Users.PlayerStorageModel storage = _player.PlayerStorages.GetModel(storageKey);
                global::System.Collections.Generic.IDictionary<string, object> node =
                    new global::System.Collections.Generic.Dictionary<string, object>(global::Extensions.RawNodeExtension.TryGetNode(storage.PropertiesNode, tournamentId));
                node[_persistedState] = 1;
                storage.SetProperty(tournamentId, node);
            }

            return result;
        }

        // PORTED_RVA: 0x576b378
        private void OnAdminTournamentCompleted(global::System.ValueTuple<string, string, global::Models.Model.Ratings.History.TournamentMemberAwardState, int> data)
        {
            string ruleId = data.Item1;
            string tournamentId = data.Item2;
            global::Models.Model.Ratings.History.TournamentMemberAwardState awardState = data.Item3;
            int place = data.Item4;

            global::Assets.Core.Models.Users.PlayerStorageModel adminStorage = _player.PlayerStorages.GetModel(_adminCompletedClanTournaments);
            global::System.Collections.Generic.IDictionary<string, object> node = global::Extensions.RawNodeExtension.TryGetNode(adminStorage.PropertiesNode, tournamentId);
            if (global::Extensions.RawNodeExtension.GetInt(node, _completionState, 0) > 0)
            {
                if (global::Extensions.RawNodeExtension.GetInt(node, _persistedState, 0) <= 0)
                {
                    AdminConfirmAfterSave(tournamentId, _cancellationToken, _adminCompletedClanTournaments);
                    return;
                }

                _adminConfirmedActionHandler.ConfirmImmediately(new global::Models.Message.ConfirmTournamentRewardsMessage(tournamentId), _cancellationToken);
                return;
            }

            if (awardState == global::Models.Model.Ratings.History.TournamentMemberAwardState.FinishedAwarded)
            {
                if (ValidateRequest(tournamentId, ruleId, place, out global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> rewards))
                {
                    global::System.ValueTuple<global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<int>> awarded = AwardRewards(rewards);
                    global::Assets.Core.Models.Users.PlayerStorageModel storage = _player.PlayerStorages.GetModel(_completedClanTournaments);
                    SaveRewardToPlayerStorage(adminStorage, global::Models.Model.Ratings.History.TournamentMemberAwardState.FinishedAwarded, tournamentId, awarded.Item1, awarded.Item2);
                    SaveRewardToPlayerStorage(storage, global::Models.Model.Ratings.History.TournamentMemberAwardState.FinishedAwarded, tournamentId, awarded.Item1, awarded.Item2);
                    SendGetRewardsForClanTournamentsAnalytics(ruleId, place);
                    AdminConfirmAfterSave(tournamentId, _cancellationToken, _adminCompletedClanTournaments);
                    TournamentCompleted?.Invoke(tournamentId);
                }

                return;
            }

            if (awardState == global::Models.Model.Ratings.History.TournamentMemberAwardState.FinishedNotAwarded)
            {
                _adminConfirmedActionHandler.ConfirmImmediately(new global::Models.Message.ConfirmTournamentRewardsMessage(tournamentId), _cancellationToken);
                return;
            }

            string message = string.Format("OnAdminTournamentCompleted Unexpected awardState {0} for tournament {1}", awardState, tournamentId);
            global::Assets.Core.Manager.CrashlyticsManager.LogFirstException(new global::Assets.Core.Exceptions.FirstCustomException(message, new global::System.Diagnostics.StackTrace().ToString()));
            _adminConfirmedActionHandler.ConfirmImmediately(new global::Models.Message.ConfirmTournamentRewardsMessage(tournamentId), _cancellationToken);
        }

        // PORTED_RVA: 0x576a7d8
        private global::System.ValueTuple<global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<int>> AwardRewards(global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> rewards)
        {
            global::System.Collections.Generic.List<int> awardedIndices = new global::System.Collections.Generic.List<int>();
            global::System.Collections.Generic.List<int> elseBranchIndices = new global::System.Collections.Generic.List<int>();
            for (int i = 0; i < rewards.Count; i++)
            {
                if (rewards[i] is global::Assets.Core.Models.DomainSpecificLanguage.Reward.RequirementReward reqReward)
                {
                    if (!reqReward.Requirement.Check(_player, _player.Context.Arguments))
                    {
                        continue;
                    }
                }

                bool conditionMet = true;
                if (rewards[i] is global::Assets.Core.Models.DomainSpecificLanguage.Reward.RequirementElseReward reqElseReward)
                {
                    conditionMet = reqElseReward.Requirement.Check(_player, _player.Context.Arguments);
                }

                if (rewards[i].Award(_player, _player.Context.Arguments).Success.IsRight)
                {
                    awardedIndices.Add(i);
                    if (!conditionMet)
                    {
                        elseBranchIndices.Add(i);
                    }
                }
            }

            return new global::System.ValueTuple<global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<int>>(awardedIndices, elseBranchIndices);
        }

        // PORTED_RVA: 0x576a4b0
        private bool ValidateRequest(string tournamentId, string ruleId, int place, out global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> rewards)
        {
            rewards = new global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>();
            if (!_player.References.CoopTournaments.Tournaments.TryGetValue(ruleId, out global::Client.Models.Coop.Tournaments.TournamentDescription tournamentDescription))
            {
                string message = string.Concat(new string[] { "Tournament ", tournamentId, " rule ", ruleId, " not found in client tournaments.json" });
                global::Assets.Core.Manager.CrashlyticsManager.LogFirstException(new global::Assets.Core.Exceptions.FirstCustomException(message, new global::System.Diagnostics.StackTrace().ToString()));
                return false;
            }

            if (!tournamentDescription.RewardsForPlaces.TryGetValue(place, out rewards))
            {
                rewards = new global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(0);
            }

            return true;
        }

        // PORTED_RVA: 0x5769f4c
        private static global::Assets.Core.Extensions.PooledSet<int> InnerGetIndices(global::System.Collections.Generic.IDictionary<string, object> node, string key)
        {
            global::Assets.Core.Extensions.PooledSet<int> result = global::Assets.Core.Extensions.PooledSet<int>.Get();
            global::Extensions.RawNodeExtension.GetIntHashSetInplace(node, key, result.Set);
            return result;
        }

        // PORTED_RVA: 0x576ad50
        private static void SaveRewardToPlayerStorage(global::Assets.Core.Models.Users.PlayerStorageModel storage, global::Models.Model.Ratings.History.TournamentMemberAwardState awardState, string tournamentId, global::System.Collections.Generic.IReadOnlyList<int> awardedIndices, global::System.Collections.Generic.IReadOnlyList<int> elseBranchIndices)
        {
            global::System.Collections.Generic.Dictionary<string, object> node =
                new global::System.Collections.Generic.Dictionary<string, object>(global::Extensions.RawNodeExtension.TryGetNode(storage.PropertiesNode, tournamentId));
            node[_completionState] = (int)awardState;
            node[_awardedIndices] = awardedIndices;
            node[_elseBranchIndices] = elseBranchIndices;
            storage.SetProperty(tournamentId, node);
        }

        // PORTED_RVA: 0x576aedc
        private void SendGetRewardsForClanTournamentsAnalytics(string ruleId, int place)
        {
            global::System.ValueTuple<int, int> coinsAndTokens = global::Assets.Core.Game.Dialogs.Coop.CoopHelper.GetCoinsAndAutoTokensForPlace(_player.Context, ruleId, place);
            string ratingTableId = _player.Context.SyncContext.SyncGameManager.Models.Tournaments.GetFirstActiveRatingTableId(_player.Context.SyncUserNow);
            if (coinsAndTokens.Item1 > 0)
            {
                _player.Context.AnalyticsManager.CustomTrack(true, true, "coins_get_leaderboard", "leaderboard_ny", place.ToString(), coinsAndTokens.Item1, ratingTableId, null);
            }

            if (coinsAndTokens.Item2 > 0)
            {
                _player.Context.AnalyticsManager.CustomTrack(true, true, "auto_get_leaderboard", "leaderboard_ny", place.ToString(), coinsAndTokens.Item2, ratingTableId, null);
            }
        }

        // PORTED_RVA: 0x576b72c
        public void Dispose()
        {
            _player.Context.SyncModels.CompletedTournamentsModel.TournamentCompleted -= OnTournamentCompleted;
            _player.Context.SyncModels.CompletedTournamentsModel.AdminTournamentCompleted -= OnAdminTournamentCompleted;
            _cancellationToken.Cancel();
            _requestRewardsAwaiter = null;
            _requestedTournamentRewards = false;
        }
    }
}
