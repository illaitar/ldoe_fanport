// PORTED_CLASS: LdoeClient.Controllers.UdpEventGenerator.UserUdpEventGenerator
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.References;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models;
using LdoeClient.Models.Migration;
using LdoeClient.Models.RequestParsers;
using LdoeClient.Network;
using LdoeClient.Utils;
using Models.Model.ClientParserDescription;

namespace LdoeClient.Controllers.UdpEventGenerator
{
    public class UserUdpEventGenerator : UdpEventGenerator
    {
#pragma warning disable 0649
        private Action<string, IValue> RequestReceived;
#pragma warning restore 0649
        private readonly ISyncModels _models;
        private readonly IChatsModelRequestParser _chatsModelRequestParser;
        private readonly ISyncCheckerModel _syncCheckerModel;
        private bool _isFirstWhole = true;
        private bool _isFirstClanFrom = true;
        private bool _isFirstDormitoryFrom = true;
        private bool _isFirstQuickRatingFrom = true;
        private readonly IMigrations _migrations;
        private readonly IReplicationChecker _replicationChecker;
        private int _migrationVersion;
        private readonly IEntityDescription _userEntityDescription;
        private readonly IEntityDescription _userTempEntityDescription;
        private readonly IEntityDescription _clanEntityDescription;
        private readonly IEntityDescription _dormitoryEntityDescription;
        private readonly IEntityDescription _quickRatingsEntityDescription;
        private readonly IClientParserDescription _clientParser;
        private readonly IValue _nullValue = new NullValue();

        // PORTED_RVA: 0x8a78374
        public UserUdpEventGenerator(IUdpWrapper udpWrapper, ISyncModels models, IChatsModelRequestParser chatsModelRequestParser, IReferences references, IClientParserDescription clientParser, ISyncCheckerModel syncCheckerModel, IMigrations migrations, IReplicationChecker replicationChecker)
            : base(udpWrapper)
        {
            _models = models;
            _chatsModelRequestParser = chatsModelRequestParser;
            _syncCheckerModel = syncCheckerModel;
            IDictionaryCollection<IEntityDescription> entities = references.Get<IEntityDescription>("entities");
            _userEntityDescription = entities["user"];
            _userTempEntityDescription = entities["user_temp"];
            _clanEntityDescription = entities["clan"];
            _dormitoryEntityDescription = entities["dormitory"];
            _quickRatingsEntityDescription = entities["quick_rating_group"];
            _migrations = migrations;
            _replicationChecker = replicationChecker;
            _clientParser = clientParser;
        }

        // PORTED_RVA: 0x8a78804
        protected override void RequestHandle(IValue value)
        {
            string key = value[0].AsString();
            if (_syncCheckerModel.UseParserIgnoreRules && _clientParser.ContainsIgnoredKeys(key))
            {
                return;
            }
            switch (key)
            {
                case "whole":
                {
                    string version = _clientParser.WholeVersionPath.Extract(value).AsString();
                    _syncCheckerModel.SetWholeSyncReferencesVersion(version);
                    long ts = _clientParser.WholeTsPath.Extract(value).AsLong();
                    IValue userValue = _clientParser.WholeUserPath.Extract(value);
                    IValue userTempValue = _clientParser.WholeUserTempPath.Extract(value);
                    _migrationVersion = userValue.TryGetNode("migration_version").AsInt(0);
                    IValue filteredUser = IgnoreEntityFields(userValue, _userEntityDescription);
                    if (!_replicationChecker.ValidateWhole(filteredUser))
                    {
                        break;
                    }
                    _models.UserUpdater.From(ts, filteredUser);
                    IValue filteredUserTemp = IgnoreEntityFields(userTempValue, _userTempEntityDescription);
                    _models.UserTempUpdater.From(ts, filteredUserTemp);
                    _models.QuickRatingModel.RecalculateResultPlaces();
                    _models.UserUpdater.CompleteUpdate(ts);
                    _models.UserTempUpdater.CompleteUpdate(ts);
                    _models.UserModel.Whole(_isFirstWhole);
                    _models.UserBattleModel.Whole(_isFirstWhole);
                    _models.FriendsModel.Whole();
                    _models.UserTempModel.Whole(_isFirstWhole);
                    _models.HomeModel.Whole(_isFirstWhole);
                    _models.UserModel.AfterUpdate();
                    _models.WholeModel.OnWhole(_isFirstWhole);
                    _models.SquadMembersModel.Whole();
                    if (_isFirstWhole)
                    {
                        _models.ChatsModel.MarkReaded(_models.ChatsModel.GetPartyChat());
                    }
                    _isFirstWhole = false;
                    break;
                }
                case "whole_fields":
                {
                    long ts = _clientParser.WholeFieldsTsPath.Extract(value).AsLong(0L);
                    IValue fieldsValue = IgnoreEntityFields(_clientParser.WholeFieldsValuePath.Extract(value), _userEntityDescription);
                    _models.UserFieldsUpdater.From(ts, fieldsValue);
                    break;
                }
                case "diff":
                {
                    long ts = _clientParser.DiffTsPath.Extract(value).AsLong();
                    IValue userValue = _clientParser.DiffUserPath.Extract(value);
                    IValue userTempValue = _clientParser.DiffUserTempPath.Extract(value);
                    IValue filteredUser = IgnoreEntityFields(userValue, _userEntityDescription);
                    if (!_replicationChecker.ValidateDiff(filteredUser))
                    {
                        break;
                    }
                    IValue filteredUserTemp = IgnoreEntityFields(userTempValue, _userTempEntityDescription);
                    if (!filteredUser.IsNull)
                    {
                        _models.UserUpdater.Update(ts, filteredUser);
                    }
                    if (!filteredUserTemp.IsNull)
                    {
                        _models.UserTempUpdater.Update(ts, filteredUserTemp);
                    }
                    if (!filteredUser.IsNull)
                    {
                        _models.QuickRatingModel.RecalculateResultPlaces();
                        _models.UserUpdater.CompleteUpdate(ts);
                    }
                    if (!filteredUserTemp.IsNull)
                    {
                        _models.UserTempUpdater.CompleteUpdate(ts);
                    }
                    if (!filteredUser.IsNull)
                    {
                        _models.UserModel.Diff();
                    }
                    if (!filteredUserTemp.IsNull)
                    {
                        _models.UserTempModel.Diff();
                    }
                    _models.UserModel.AfterUpdate();
                    break;
                }
                case "chat":
                    _chatsModelRequestParser.UpdatePrivateChat(_clientParser.ChatValuePath.Extract(value));
                    break;
                case "clan_from":
                {
                    long ts = _clientParser.ClanFromTsPath.Extract(value).AsLong();
                    IValue clanValue = IgnoreEntityFields(_clientParser.ClanFromEntityPath.Extract(value), _clanEntityDescription);
                    _models.ClanUpdater.From(ts, clanValue);
                    _models.ClanUpdater.CompleteUpdate(ts);
                    _models.ClanRequestsClientModel.Whole();
                    _models.ClanMembersModel.Whole(_clientParser.ClanFromIndexPath.Extract(value).AsString());
                    _models.ClanConnectedModel.Whole();
                    _chatsModelRequestParser.FromClanChat(_isFirstClanFrom);
                    _models.ClanModel.Whole(_isFirstClanFrom);
                    _isFirstClanFrom = false;
                    break;
                }
                case "clan_update":
                {
                    long ts = _clientParser.ClanUpdateTsPath.Extract(value).AsLong();
                    IValue clanValue = IgnoreEntityFields(_clientParser.ClanUpdateEntityPath.Extract(value), _clanEntityDescription);
                    if (!clanValue.IsNull)
                    {
                        _models.ClanUpdater.Update(ts, clanValue);
                        _models.ClanUpdater.CompleteUpdate(ts);
                    }
                    _chatsModelRequestParser.UpdateClanChat();
                    break;
                }
                case "dormitory_whole":
                {
                    long ts = _clientParser.DormitoryFromTsPath.Extract(value).AsLong();
                    IValue dormValue = IgnoreEntityFields(_clientParser.DormitoryFromEntityPath.Extract(value), _dormitoryEntityDescription);
                    _models.DormitoryUpdater.From(ts, dormValue);
                    _models.DormitoryUpdater.CompleteUpdate(ts);
                    _models.DormitoryMembersModel.Whole();
                    _chatsModelRequestParser.FromDormitoryChat(_isFirstDormitoryFrom);
                    _isFirstDormitoryFrom = false;
                    break;
                }
                case "dormitory_diff":
                {
                    long ts = _clientParser.DormitoryUpdateTsPath.Extract(value).AsLong();
                    IValue dormValue = IgnoreEntityFields(_clientParser.DormitoryUpdateEntityPath.Extract(value), _dormitoryEntityDescription);
                    _models.DormitoryUpdater.Update(ts, dormValue);
                    _models.DormitoryUpdater.CompleteUpdate(ts);
                    _chatsModelRequestParser.UpdateDormitoryChat();
                    break;
                }
                case "qrg_whole":
                {
                    long ts = _clientParser.QuickRatingGroupFromTsPath.Extract(value).AsLong();
                    IValue selfKey = _clientParser.QuickRatingGroupFromSelfKeyPath.Extract(value);
                    IValue qrgValue = IgnoreEntityFields(_clientParser.QuickRatingGroupFromEntityPath.Extract(value), _quickRatingsEntityDescription);
                    _models.QuickRatingModel.From(selfKey.AsString());
                    _models.QuickRatingsUpdater.From(ts, qrgValue);
                    _models.QuickRatingModel.LocalPlayerModel.UpdateLocalPlayer();
                    _models.QuickRatingsUpdater.CompleteUpdate(ts);
                    _chatsModelRequestParser.FromQuickRatingChat(_isFirstQuickRatingFrom);
                    _isFirstQuickRatingFrom = false;
                    break;
                }
                case "qrg_diff":
                {
                    long ts = _clientParser.QuickRatingGroupFromTsPath.Extract(value).AsLong();
                    IValue qrgValue = IgnoreEntityFields(_clientParser.QuickRatingGroupFromEntityPath.Extract(value), _quickRatingsEntityDescription);
                    _models.QuickRatingsUpdater.Update(ts, qrgValue);
                    _models.QuickRatingsUpdater.CompleteUpdate(ts);
                    _chatsModelRequestParser.UpdateQuickRatingChat();
                    break;
                }
                case "delayed_response":
                {
                    DelayedResponseValue response = new DelayedResponseValue(_clientParser.DelayedResponseResultPath.Extract(value).AsBool(), _clientParser.DelayedResponseValuePath.Extract(value));
                    _models.UserDelayedResponseModel.Response(_clientParser.DelayedResponseIndexPath.Extract(value).AsLong(), response);
                    break;
                }
                case "create_clan_result":
                    _models.CreateClanResultModel.Update(_clientParser.CreateClanResultValuePath.Extract(value));
                    break;
                case "delete_clan_result":
                    _models.UserModel.DeleteClanResult = _clientParser.DeleteClanResultValuePath.Extract(value).AsString();
                    break;
                case "restart":
                    _models.RestartTimeModel.SetRestartTime(_clientParser.RestartTsPath.Extract(value).AsLong());
                    break;
                case "notify":
                    _models.NotificationModel.Update(value);
                    break;
                case "tournament_completed":
                    _models.CompletedTournamentsModel.OnTournamentCompleted(value);
                    break;
                case "admin_tournament_completed":
                    _models.CompletedTournamentsModel.OnAdminTournamentCompleted(value);
                    break;
                case "account_deleted":
                    _models.UserEntities.UserEntity.Bans.From(value[1]);
                    break;
            }
            RequestReceived?.Invoke(key, value);
        }

        // PORTED_RVA: 0x8a7ad28
        protected override void DisconnectHandle()
        {
            _models.UserModel.Disconnect();
            _models.UserBattleModel.Disconnect();
            _models.UserTempModel.Disconnect();
        }

        // PORTED_RVA: 0x8a7afdc
        protected override void CloseHandle(string reason)
        {
            ClientLogger.LogFormat(LogChannel.SYNC_USER_RECEIVE, "OnUserClosed reason: {0}", reason);
            DisconnectHandle();
        }

        // PORTED_RVA: 0x8a7a6a0
        private IValue IgnoreEntityFields(IValue value, IEntityDescription entityDescription)
        {
            if (!_syncCheckerModel.UseParserIgnoreRules)
            {
                return value;
            }
            if (!_clientParser.TryGetIgnoredEntityFields(entityDescription.Id, out IIgnoredEntityFields ignoredFields))
            {
                return value;
            }
            if (value.IsNull)
            {
                return value;
            }
            Dictionary<string, IValue> result = new Dictionary<string, IValue>();
            foreach (KeyValuePair<string, IValue> pair in value.TryAsDictionary())
            {
                if (!ignoredFields.Contains(pair.Key))
                {
                    result.Add(pair.Key, pair.Value);
                }
            }
            if (result.Count < 1)
            {
                return _nullValue;
            }
            return new DictionaryValue(result);
        }
    }
}
