// PORTED_CLASS: Assets.Core.Manager.ServerCommands.RefreshLocationClientCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.CodeLocations;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class RefreshLocationClientCommand : ClientCommand
    {
        private readonly ISyncPriceAction _action;
        private readonly string _locationDescriptionId;
        private readonly int _priceAmount;
        private readonly string _resourceId;
        private readonly long _ts;
        private const string PlaceAnalytics = "kd";
        private const string AnalyticsCategory = "auto";

        // PORTED_RVA: 0x57e420c
        public override string Type => "refresh_location";

        // PORTED_RVA: 0x57e424c
        public RefreshLocationClientCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            string key = initNode.GetString("action", "");
            _action = player.Context.References.SyncActions[key];
            _locationDescriptionId = initNode.GetString("location_description_id", "");
            _priceAmount = initNode.GetInt("price_amount", 0);
            _ts = initNode.GetLong("ts", 0L);
        }

        // PORTED_RVA: 0x57e43b8
        public RefreshLocationClientCommand(Player player, ISyncPriceAction action, string locationDescriptionId) : base(player)
        {
            _action = action;
            _locationDescriptionId = locationDescriptionId;
            _priceAmount = (int)_action.SyncPrice.GetAmount(player);
            _resourceId = _action.SyncPrice.ResourceId;
            _ts = (long)player.TsNow.Now;
        }

        // PORTED_RVA: 0x57e46a8
        protected override bool Check(IValue value)
        {
            return _action.CheckRequirement(_player);
        }

        // PORTED_RVA: 0x57e4758
        protected override void OnExecute(IValue value)
        {
            RefreshLocation();
            if (_action.SendAnalyticsInClientCommand)
            {
                _player.Context.AnalyticsManager.SpendGoldEvent(_ts, AnalyticsCategory, PlaceAnalytics, _locationDescriptionId, _priceAmount);
            }
        }

        // PORTED_RVA: 0x57e4888
        private void RefreshLocation()
        {
            if (_player.GlobalMapMovement.GlobalMapDescription.Locations.TryGetValue(_locationDescriptionId, out GlobalMapLocationDescription value))
            {
                RefreshCodeLocation(value);
                RefreshLocationCooldownTimerResource();
                _action.Execute(_player);
            }
        }

        // PORTED_RVA: 0x57e4ac4
        private void RefreshLocationCooldownTimerResource()
        {
            if (_player.References.GlobalMapsView[_player.GlobalMapMovement.GlobalMapDescription.Id].Locations.TryGetValue(_locationDescriptionId, out GlobalMapLocationViewDescription value))
            {
                string cooldownTimerResource = value.CooldownTimerResource;
                if (!string.IsNullOrEmpty(cooldownTimerResource))
                {
                    _player.Resources.Get<IResource>(cooldownTimerResource).SetAmount(_ts);
                }
            }
        }

        // PORTED_RVA: 0x57e4998
        private void RefreshCodeLocation(GlobalMapLocationDescription locationDescription)
        {
            if (!string.IsNullOrEmpty(locationDescription.CodeLocation))
            {
                CodeLocation codeLocation = _player.GlobalMapMovement.CodeLocationsCollection.Dictionary[locationDescription.CodeLocation];
                codeLocation.SetLastEnterTs(_ts - codeLocation.Description.Period);
            }
        }

        // PORTED_RVA: 0x57e4d1c
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57e4d20
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57e4de0
        public override IMessage GetMessage()
        {
            return new RefreshSingleLocationMessage(_resourceId, _priceAmount, _locationDescriptionId, Guid.NewGuid().ToString());
        }

        // PORTED_RVA: 0x57e4e88
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("action", _action.Id);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("location_description_id", _locationDescriptionId);
            writer.NextValue();
            writer.WriteKeyValue("price_amount", _priceAmount);
            writer.WriteDictionaryEnd();
        }
    }
}
