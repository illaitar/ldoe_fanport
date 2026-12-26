// PORTED_CLASS: Assets.Core.Manager.ServerCommands.CoinReviveCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class CoinReviveCommand : ClientCommand
    {
        private const string ReviveResetNegativeStatsRewardId = "revive_reset_negative_stats";
        private readonly string _locationId;
        private readonly string _guid;
        private readonly CharacterModel _playerCharacter;
        private readonly bool _deserialized;
        private readonly long _ts;
        private readonly int _amount;
        private readonly ISyncPriceAction _action;
        private readonly bool _isAbTestGroup;

        // PORTED_RVA: 0x57d8440
        public override string Type => "coin_revive_command";

        // PORTED_RVA: 0x57d8480
        public CoinReviveCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _deserialized = true;
            IDictionary<string, object> initNode2 = initNode.TryGetNode("character");
            _playerCharacter = new CharacterModel("-1", player.Context.References.Avatars["player"], player.Context, initNode2, true, true);
            _locationId = initNode.GetString("location", "");
            _guid = initNode.GetString("guid", "");
            _ts = initNode.GetLong("ts", 0L);
            _amount = initNode.GetInt("amount", 0);
            string @string = initNode.GetString("action", "");
            if (!string.IsNullOrEmpty(@string))
            {
                _action = player.Context.References.SyncActions[@string];
            }
            _isAbTestGroup = initNode.GetBool("is_ab_test_group", false);
        }

        // PORTED_RVA: 0x57d8764
        public CoinReviveCommand(Player player, string locationId, int amount, ISyncPriceAction action, bool isAbTestGroup) : base(player)
        {
            _locationId = locationId;
            _guid = Guid.NewGuid().ToString();
            _playerCharacter = player.LastDeadCharacter ?? player.Character;
            _ts = (long)player.TsNow.Now;
            _action = action;
            _amount = amount;
            _isAbTestGroup = isAbTestGroup;
        }

        // PORTED_RVA: 0x57d88d0
        protected override bool Check(IValue value)
        {
            if (!_deserialized)
            {
                return true;
            }
            return _player.Context.SyncContext.SyncGameManager.Models.UserEntities.UserEntity.CoinRevivesInfo.Value == _guid;
        }

        // PORTED_RVA: 0x57d8b14
        protected override async void OnExecute(IValue value)
        {
            if (!_player.Character.IsDead)
            {
                return;
            }
            if (!_player.Context.GlobalMap.TryGetLocation(_locationId, out LocationModel locationModel))
            {
                return;
            }
            _player.ChangeCharacter(_playerCharacter);
            _playerCharacter.Effects.ClearAllEffects();
            _player.Context.References.Rewards["revive_reset_negative_stats"].Reward.Award(_player);
            LimitedResource limitedResource = _playerCharacter.Stats.Get<LimitedResource>("health");
            limitedResource.SetDecreaseAmount(0.0);
            limitedResource.SetAmount(limitedResource.Maximum);
            _player.UnsetRevive();
            _player.ClearReviveStash();
            _player.Character.UnsetMakeDrop();
            _playerCharacter.ResetCreateTs();
            await AsyncExtensions.WaitForConditionAsync(() => _player.Stash.HasCorpses(locationModel.Id));
            _player.Stash.Clear(locationModel.Id);
            locationModel.Characters.TryRemoveAllCharactersWithAvatar("player");
            locationModel.StopOnLeave();
            _player.GlobalMapMovement.SetLocationToHome();
            _action?.Execute(_player);
            _player.Context.AnalyticsManager.SpendGoldEvent(_ts, "coins", "revive", string.Empty, _amount);
            _player.Context.AnalyticsManager.SendRevival("coin_revive", _locationId, _amount);
        }

        // PORTED_RVA: 0x57d8bb8
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57d8bbc
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57d8c7c
        public override IMessage GetMessage()
        {
            return new CoinReviveMessage(_guid, _isAbTestGroup);
        }

        // PORTED_RVA: 0x57d8ce4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("location", _locationId);
            writer.NextValue();
            writer.WriteKeyValue("guid", _guid);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("amount", _amount);
            writer.NextValue();
            writer.WriteKeyValue("action", _action?.Id ?? string.Empty);
            writer.NextValue();
            writer.WriteKeyValue("is_ab_test_group", _isAbTestGroup);
            writer.NextValue();
            writer.WriteKeyValue("character", _playerCharacter);
            writer.WriteDictionaryEnd();
        }
    }
}
