// PORTED_CLASS: Assets.Core.Manager.ServerCommands.AutoPassLocationClientCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.GoToLocation.States.Movements;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.RegionalEncounters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class AutoPassLocationClientCommand : ClientCommand
    {
        private readonly int _priceAmount;
        private readonly string _resourceId;
        private readonly ISyncPriceAction _action;
        private readonly string _locationDescriptionId;
        private readonly string _experienceResourceId;
        private readonly string _questResourceId;
        private readonly IAutoPassingLocationsCurrencyProvider _locationsCurrencyProvider;
        private readonly string _currency;
        private readonly string _itemAnalytics;
        private readonly string _placeAnalytics;
        private readonly long _ts;

        // PORTED_RVA: 0x57d5958
        public override string Type => "autopass_location_command";

        // PORTED_RVA: 0x57d5998
        public AutoPassLocationClientCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _itemAnalytics = initNode.GetString("action", "");
            _action = player.Context.References.SyncActions[_itemAnalytics];
            _ts = initNode.GetLong("ts", 0L);
            _placeAnalytics = initNode.GetString("place_analytics", "");
            _currency = initNode.GetString("currency", "");
            _locationDescriptionId = initNode.GetString("location_description_id", "");
            _experienceResourceId = initNode.GetString("experience_resource_id", "");
            _questResourceId = initNode.GetString("quest_resource_id", "");
            _locationsCurrencyProvider = new RegionalEncountersAutoPassingViewModel(player, _locationDescriptionId);
        }

        // PORTED_RVA: 0x57d5c6c
        public AutoPassLocationClientCommand(string currency, string placeAnalytics, Player player, ISyncPriceAction action, string locationDescriptionId, string experienceResourceId, string questResourceId, IAutoPassingLocationsCurrencyProvider locationsCurrencyProvider) : base(player)
        {
            _action = action;
            _locationDescriptionId = locationDescriptionId;
            _experienceResourceId = experienceResourceId;
            _questResourceId = questResourceId;
            _priceAmount = (int)_action.SyncPrice.GetAmount(player);
            _resourceId = _action.SyncPrice.ResourceId;
            _locationsCurrencyProvider = locationsCurrencyProvider;
            _placeAnalytics = placeAnalytics;
            _ts = (long)player.TsNow.Now;
            _currency = currency;
            CrashlyticsManager.SpendGold(placeAnalytics ?? "");
        }

        // PORTED_RVA: 0x57d6020
        protected override bool Check(IValue value)
        {
            return _action.CheckRequirement(_player);
        }

        // PORTED_RVA: 0x57d60d0
        protected override void OnExecute(IValue value)
        {
            double num = CalculateResourceAmount(_experienceResourceId, _player);
            double num2 = CalculateResourceAmount(_questResourceId, _player);
            _locationsCurrencyProvider.BuildLocationsCurrency(_locationDescriptionId);
            _action.Execute(_player);
            _locationsCurrencyProvider.OnAutoPassCompleted(true);
            double num3 = CalculateResourceAmount(_experienceResourceId, _player);
            double num4 = CalculateResourceAmount(_questResourceId, _player);
            Dictionary<string, double> diffLocationsCurrency = _locationsCurrencyProvider.GetDiffLocationsCurrency();
            _player.GlobalMapMovement.LocationAutopassingModel.SetAutoPass(_locationDescriptionId, num3 - num, num4 - num2, diffLocationsCurrency);
            _player.Context.AnalyticsManager.CustomTrack(true, true, "auto", _locationDescriptionId, string.Empty, _priceAmount, string.Empty);
            if (_action.SendAnalyticsInClientCommand)
            {
                _player.Context.AnalyticsManager.SpendGoldEvent(_ts, _currency, _placeAnalytics, _itemAnalytics, _priceAmount);
            }
        }

        // PORTED_RVA: 0x57d647c
        private static double CalculateResourceAmount(string resourceId, Player player)
        {
            if (string.IsNullOrEmpty(resourceId))
            {
                return 0.0;
            }
            IResource resource = player.Resources[resourceId];
            if (resource == null)
            {
                return 0.0;
            }
            return resource.GetAmount();
        }

        // PORTED_RVA: 0x57d65c0
        protected override void OnFailExecute()
        {
            _locationsCurrencyProvider.OnAutoPassCompleted(false);
        }

        // PORTED_RVA: 0x57d6668
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57d6728
        public override IMessage GetMessage()
        {
            return new DecreaseResourceMessage(_resourceId, _priceAmount);
        }

        // PORTED_RVA: 0x57d6790
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("action", _action.Id);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("place_analytics", _placeAnalytics);
            writer.NextValue();
            writer.WriteKeyValue("currency", _currency);
            writer.NextValue();
            writer.WriteKeyValue("location_description_id", _locationDescriptionId);
            writer.NextValue();
            writer.WriteKeyValue("experience_resource_id", _experienceResourceId);
            writer.NextValue();
            writer.WriteKeyValue("quest_resource_id", _questResourceId);
            writer.WriteDictionaryEnd();
        }
    }
}
