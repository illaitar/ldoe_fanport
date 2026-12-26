// PORTED_CLASS: Models.Extensions.ValueExtensions
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Models.Extensions
{
    public static class ValueExtensions
    {
        public static class Consts
        {
            public static readonly StringValue Ok;
            public static readonly StringValue Fail;
            public static readonly StringValue InvalidArguments;
            public static readonly IEither<IValue, IValue> InvalidArgumentsLeft;
            public static readonly NullValue NullValue;
            public static readonly IValue MessageMatchingError;
            public static readonly StringValue UnknownUser;
            public static readonly StringValue InvalidUserTag;
            public static readonly StringValue Cooldown;
            public static readonly StringValue ChatMute;
            public static readonly StringValue PriceCheckFailValue;
            public static readonly IEither<IValue, IValue> EmptyRight;
            public static readonly IEither<IValue, IValue> EmptyLeft;
            public static readonly IEither<IValue, IValue> Timeout;
            public static readonly IEither<IValue, IValue> Down;
            public static readonly IEither<IValue, IValue> AlreadyHasKey;
            public static readonly IEither<IValue, IValue> AlreadyMember;
            public static readonly IEither<IValue, IValue> NotLinkedLeft;
            public static readonly IEither<IValue, IValue> AlreadyLinkedRight;
            public static readonly IEither<IValue, IValue> PriceCheckFailLeft;
            public static readonly IEither<IValue, IValue> AlreadyInPartyResponse;
            public static readonly IValue AlreadyInPartyValue;
            public static readonly IValue InvalidStateValue;
            public static readonly IEither<IValue, IValue> InvalidStateLeft;
            public static readonly IValue ValidStateValue;
            public static readonly IValue InsufficientRights;
            public static readonly IValue Whole;
            public static readonly IValue Diff;
            public static readonly IValue NotInPartyValue;
            public static readonly IValue InPartyValue;
            public static readonly IValue NotLinked;
            public static readonly IValue AlreadyLinked;
            public static readonly IValue PendingInviteValue;
            public static readonly IValue NoPendingInviteValue;
            public static readonly IValue NotLeader;
            public static readonly IValue EmptyGroup;
            public static readonly IValue NoLeader;
            public static readonly IEither<IValue, IValue> NoLeaderLeft;
            public static readonly IValue Full;
            public static readonly IEither<IValue, IValue> FullLeft;
            public static readonly IEither<IValue, IValue> LockedLeft;
            public static readonly IValue LockedValue;
            public static readonly IValue GlobalLockedValue;
            public static readonly IValue TimeoutValue;
            public static readonly IValue NotInWaitingRoom;
            public static readonly IValue ResourceLocationBattleAlreadyStarted;
            public static readonly IValue NotInBattle;
            public static readonly IValue InBattle;
            public static readonly IValue RoomFound;
            public static readonly IValue Requesting;
            public static readonly IValue Request;
            public static readonly IEither<IValue, IValue> AlreadyInProcessLeft;
            public static readonly IValue AlreadyInProcessValue;
            public static readonly IValue NoCheats;
            public static readonly IValue ClanFromValue;
            public static readonly IValue ClanUpdateValue;
            public static readonly IValue AlreadyReceivedVersion;
            public static readonly IValue Exception;
            public static readonly IValue WrongReward;
            public static readonly IValue NotInClan;
            public static readonly IEither<IValue, IValue> NotInClanLeft;
            public static readonly IValue NoConnection;
            public static readonly IValue Leaving;
            public static readonly IValue Blocked;
            public static readonly IValue Renaming;
            public static readonly IValue ReadyCheckingValue;
            public static readonly IValue TerminateValue;
            public static readonly IValue NotFoundValue;
            public static readonly IValue AlreadyAdminAwarded;
            public static readonly IValue NotAvailable;
            public static readonly IValue AccountDeletedValue;
            public static readonly IEither<IValue, IValue> OperationCanceledLeft;
            public static readonly StringValue ThereIsNotActiveTournamentInTournamentsDescription;
            public static readonly StringValue ThereIsNotCoopLimitsSettingsForSingleLocation;
            public static readonly StringValue ThereIsNotResourceInResourcesDescription;
            public static readonly StringValue ResourceIsNotConsumable;
            public static readonly StringValue ThereIsNoActiveTournament;
            public static readonly StringValue ActiveTournamentIdIsEmpty;
            public static readonly StringValue ConsumeRewardFailed;
            public static readonly StringValue ThereIsNotDescriptionForTournamentRule;

            // PORTED_RVA: 0x8c149c8
            static Consts()
            {
                Ok = new StringValue("ok");
                Fail = new StringValue("fail");
                InvalidArguments = new StringValue("invalid_arguments");
                InvalidArgumentsLeft = new Left<IValue, IValue>(new StringValue("invalid_arguments"));
                NullValue = new NullValue();
                MessageMatchingError = new StringValue("message_matching_error");
                UnknownUser = new StringValue("unknown_user");
                InvalidUserTag = new StringValue("invalid_user_tag");
                Cooldown = new StringValue("cooldown");
                ChatMute = new StringValue("chat_mute");
                PriceCheckFailValue = new StringValue("price_check_fail");
                EmptyRight = new Right<IValue, IValue>(Ok);
                EmptyLeft = new Left<IValue, IValue>(NullValue);
                Timeout = new Left<IValue, IValue>(new StringValue("timeout"));
                Down = new Left<IValue, IValue>(new StringValue("down"));
                AlreadyHasKey = new Left<IValue, IValue>(new StringValue("already_has_key"));
                AlreadyMember = new Left<IValue, IValue>(new StringValue("already_member"));
                NotLinkedLeft = new Left<IValue, IValue>(new StringValue("not_linked"));
                AlreadyLinkedRight = new Right<IValue, IValue>(new StringValue("already_linked"));
                PriceCheckFailLeft = new Left<IValue, IValue>(new StringValue("price_check_fail"));
                AlreadyInPartyResponse = new Left<IValue, IValue>(new StringValue("already_in_party"));
                AlreadyInPartyValue = new StringValue("already_in_party");
                InvalidStateValue = new StringValue("invalid_state");
                InvalidStateLeft = new Left<IValue, IValue>(new StringValue("invalid_state"));
                ValidStateValue = new StringValue("valid_state");
                InsufficientRights = new StringValue("insufficient_rights");
                Whole = new StringValue("whole");
                Diff = new StringValue("diff");
                NotInPartyValue = new StringValue("not_in_party");
                InPartyValue = new StringValue("in_party");
                NotLinked = new StringValue("not_linked");
                AlreadyLinked = new StringValue("already_linked");
                PendingInviteValue = new StringValue("pending_invite");
                NoPendingInviteValue = new StringValue("no_pending_invite");
                NotLeader = new StringValue("not_leader");
                EmptyGroup = new StringValue("empty_group");
                NoLeader = new StringValue("no_leader");
                NoLeaderLeft = new Left<IValue, IValue>(new StringValue("no_leader"));
                Full = new StringValue("full");
                FullLeft = new Left<IValue, IValue>(Full);
                LockedLeft = new Left<IValue, IValue>(new StringValue("locked"));
                LockedValue = new StringValue("locked");
                GlobalLockedValue = new StringValue("global_locked");
                TimeoutValue = new StringValue("timeout");
                NotInWaitingRoom = new StringValue("not_in_waiting_room");
                ResourceLocationBattleAlreadyStarted = new StringValue("resource_location_battle_already_started");
                NotInBattle = new StringValue("not_in_battle");
                InBattle = new StringValue("in_battle");
                RoomFound = new StringValue("room_found");
                Requesting = new StringValue("requesting");
                Request = new StringValue("request");
                AlreadyInProcessLeft = new Left<IValue, IValue>(new StringValue("already_in_process"));
                AlreadyInProcessValue = new StringValue("already_in_process");
                NoCheats = new StringValue("no_cheats");
                ClanFromValue = new StringValue("clan_from");
                ClanUpdateValue = new StringValue("clan_update");
                AlreadyReceivedVersion = new StringValue("already_received_version");
                Exception = new StringValue("exception");
                WrongReward = new StringValue("wrong_reward");
                NotInClan = new StringValue("not_in_clan");
                NotInClanLeft = new Left<IValue, IValue>(new StringValue("not_in_clan"));
                NoConnection = new StringValue("no_connection");
                Leaving = new StringValue("leaving");
                Blocked = new StringValue("blocked");
                Renaming = new StringValue("renaming");
                ReadyCheckingValue = new StringValue("ready_checking");
                TerminateValue = new StringValue("terminate");
                NotFoundValue = new StringValue("not_found");
                AlreadyAdminAwarded = new StringValue("already_admin_awarded");
                NotAvailable = new StringValue("not_available");
                AccountDeletedValue = new StringValue("account_deleted");
                OperationCanceledLeft = new Left<IValue, IValue>(new StringValue("operation_canceled"));
                ThereIsNotActiveTournamentInTournamentsDescription = new StringValue("there_is_not_active_tournament_in_tournaments_description");
                ThereIsNotCoopLimitsSettingsForSingleLocation = new StringValue("there_is_coop_limits_settings_for_single_location");
                ThereIsNotResourceInResourcesDescription = new StringValue("there_is_not_resource_in_resources_description");
                ResourceIsNotConsumable = new StringValue("resource_is_not_consumable");
                ThereIsNoActiveTournament = new StringValue("there_is_no_active_tournament");
                ActiveTournamentIdIsEmpty = new StringValue("active_tournament_id_is_empty");
                ConsumeRewardFailed = new StringValue("consume_reward_failed");
                ThereIsNotDescriptionForTournamentRule = new StringValue("there_is_not_description_for_tournament_rule");
            }
        }

        // PORTED_RVA: 0x8c141f0
        public static IValue ConvertToIValue(this object item)
        {
            if (item == null)
            {
                return new NullValue();
            }

            Type type = item.GetType();
            if (type == typeof(string))
            {
                return new StringValue(item.ToString());
            }
            if (type == typeof(long))
            {
                return new LongValue(Convert.ToInt64(item));
            }
            if (type == typeof(int))
            {
                return new IntValue(Convert.ToInt32(item));
            }
            if (type == typeof(double))
            {
                return new DoubleValue(Convert.ToDouble(item));
            }
            if (type == typeof(float))
            {
                return new FloatValue(Convert.ToSingle(item));
            }
            if (type == typeof(decimal))
            {
                return new DoubleValue(Convert.ToDouble(item));
            }
            if (type == typeof(bool))
            {
                return new BoolValue(Convert.ToBoolean(item));
            }

            if (item is IList<object> rawList)
            {
                return CreateListValue(rawList);
            }
            if (item is IDictionary<string, string> rawStringDictionary)
            {
                return CreateDictionaryValue(rawStringDictionary);
            }
            if (item is IDictionary<string, object> rawObjectDictionary)
            {
                return CreateDictionaryValue(rawObjectDictionary);
            }

            return new NullValue();
        }

        // PORTED_RVA: 0x8c1494c
        public static string ConcatenateTag(string name, long index)
        {
            return string.Format("{0}{1}", name, index);
        }

        // PORTED_RVA: 0x8c146d4
        private static IValue CreateListValue(IList<object> rawList)
        {
            List<IValue> list = new List<IValue>(rawList.Count);
            for (int i = 0; i < rawList.Count; i++)
            {
                list.Add(rawList[i].ConvertToIValue());
            }
            return new ListValue(list);
        }

        // PORTED_RVA: 0x690a34c
        private static IValue CreateDictionaryValue<T>(IDictionary<string, T> rawDictionary)
        {
            Dictionary<string, IValue> dict = new Dictionary<string, IValue>(rawDictionary.Count);
            foreach (KeyValuePair<string, T> pair in rawDictionary)
            {
                dict[pair.Key] = pair.Value.ConvertToIValue();
            }
            return new DictionaryValue(dict);
        }
    }
}
