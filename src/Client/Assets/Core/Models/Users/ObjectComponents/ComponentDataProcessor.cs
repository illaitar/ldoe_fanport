// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ComponentDataProcessor
using System.Collections.Generic;
using System.Text;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ComponentDataProcessor
    {
        private readonly LocationModel _location;
        private readonly LocationObjectModel _locationObject;
        private readonly StringBuilder _strBuilder;
        private const string _separator = ":";
        private const string _key = "key";
        private const string _valueParameterName = "value";

        // PORTED_RVA: 0x5faf0ac
        public ComponentDataProcessor(LocationModel location, LocationObjectModel locationObject)
        {
            _location = location;
            _locationObject = locationObject;
            _strBuilder = new StringBuilder();
        }

        // PORTED_RVA: 0x5faf148
        public void SetData(IDictionary<string, object> data)
        {
            string key = data.GetString(_key, string.Empty);
            int value = data.GetInt(_valueParameterName, 0);
            string fullKey = GetFullKey(key, _locationObject);
            _location.IntDataItems.GetItem(fullKey, value).SetValue(value);
        }

        // PORTED_RVA: 0x5faf310
        public int GetData(IDictionary<string, object> data)
        {
            string key = data.GetString(_key, string.Empty);
            string fullKey = GetFullKey(key, _locationObject);
            return _location.IntDataItems.GetItem(fullKey, 0).GetValue();
        }

        // PORTED_RVA: 0x5faf3e0
        public bool IsValueAchieved(IDictionary<string, object> data)
        {
            string key = data.GetString(_key, string.Empty);
            int value = data.GetInt(_valueParameterName, 0);
            string fullKey = GetFullKey(key, _locationObject);
            return _location.IntDataItems.GetItem(fullKey, 0).GetValue() == value;
        }

        // PORTED_RVA: 0x5faf25c
        private string GetFullKey(string key, LocationObjectModel locationObject)
        {
            _strBuilder.Clear();
            _strBuilder.Append(locationObject.UId);
            _strBuilder.Append(_separator);
            _strBuilder.Append(key);
            return _strBuilder.ToString();
        }
    }
}
