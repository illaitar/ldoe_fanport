// PORTED_CLASS: Assets.Core.Manager.ServerCommands.ChangeLocationObjectComponentsCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class ChangeLocationObjectComponentsCommand : ClientCommand
    {
        private const string ItemAnalytics = "change_location_object_components";
        private const string Currency = "coins";
        private readonly string _resourceId;
        private readonly int _priceAmount;
        private readonly string _locationId;
        private readonly string _locationObjectUId;
        private readonly Dictionary<string, object> _componentValues;
        private readonly string _placeAnalytics;
        private readonly long _ts;

        // PORTED_RVA: 0x57d6fac
        public override string Type => "change_location_object_components_command";

        // PORTED_RVA: 0x57d6fec
        public ChangeLocationObjectComponentsCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _locationId = initNode.GetString("location", "");
            _locationObjectUId = initNode.GetString("location_object_uid", "");
            _componentValues = ReadComponentValues(initNode.TryGetNode("component_values"));
            _ts = initNode.GetLong("ts", 0L);
            _placeAnalytics = initNode.GetString("place_analytics", "");
        }

        // PORTED_RVA: 0x57d7598
        public ChangeLocationObjectComponentsCommand(string placeAnalytics, Player player, int priceAmount, string resourceId, string locationId, string locationObjectUId, IDictionary<string, object> componentValues) : base(player)
        {
            _priceAmount = priceAmount;
            _resourceId = resourceId;
            _locationId = locationId;
            _locationObjectUId = locationObjectUId;
            _componentValues = new Dictionary<string, object>(componentValues);
            _placeAnalytics = placeAnalytics;
            _ts = (long)player.TsNow.Now;
            CrashlyticsManager.SpendGold("change_location_object_components");
        }

        // PORTED_RVA: 0x57d7778
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("location", _locationId);
            writer.NextValue();
            writer.WriteKeyValue("location_object_uid", _locationObjectUId);
            writer.NextValue();
            writer.WriteKeyValue("component_values", (object)_componentValues);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("place_analytics", _placeAnalytics);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x57d7d68
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57d7d70
        protected override void OnExecute(IValue value)
        {
            if (_player.Context.GlobalMap.TryGetLocation(_locationId, out LocationModel locationModel))
            {
                LocationObjectModel item = locationModel.LocationObjects.GetItem(_locationObjectUId);
                if (item != null)
                {
                    foreach (KeyValuePair<string, object> componentValue in _componentValues)
                    {
                        if (item.Description.Components.TryGetValue(componentValue.Key, out IObjectComponentDescription value2))
                        {
                            ApplyComponentValue(value2, locationModel, item, componentValue.Value);
                        }
                    }
                }
            }
            _player.Context.AnalyticsManager.SpendGoldEvent(_ts, "coins", _placeAnalytics, "change_location_object_components", _priceAmount);
        }

        // PORTED_RVA: 0x57d8000
        private void ApplyComponentValue(object rawComponent, LocationModel locationModel, LocationObjectModel locationObject, object newValue)
        {
            if (rawComponent is LocationSbyteObjectComponentDescription locationSbyteObjectComponentDescription)
            {
                sbyte value = Convert.ToSByte(newValue);
                locationSbyteObjectComponentDescription.GetLocationResource(locationModel, locationObject).SetValue(value);
            }
            else if (rawComponent is LocationIntObjectComponentDescription locationIntObjectComponentDescription)
            {
                int value2 = Convert.ToInt32(newValue);
                locationIntObjectComponentDescription.GetLocationResource(locationModel, locationObject).SetValue(value2);
            }
            else if (rawComponent is LocationFloatObjectComponentDescription locationFloatObjectComponentDescription)
            {
                float value3 = Convert.ToSingle(newValue);
                locationFloatObjectComponentDescription.GetLocationResource(locationModel, locationObject).SetValue(value3);
            }
        }

        // PORTED_RVA: 0x57d716c
        private Dictionary<string, object> ReadComponentValues(IDictionary<string, object> node)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>(node.Count);
            foreach (string key in node.Keys)
            {
                dictionary[key] = node.GetValue<object>(key);
            }
            return dictionary;
        }

        // PORTED_RVA: 0x57d8210
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57d8214
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57d82d4
        public override IMessage GetMessage()
        {
            return new DecreaseResourceMessage(_resourceId, _priceAmount);
        }
    }
}
