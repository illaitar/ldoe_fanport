// PORTED_CLASS: Assets.Core.Models.Arguments.DescriptionArguments
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Arguments
{
    public class DescriptionArguments : AbstractArguments
    {
        private readonly IDictionary<string, object> _node;

        // PORTED_RVA: 0x5f442e0
        public DescriptionArguments(IDictionary<string, object> node)
        {
            _node = node;
        }

        // PORTED_RVA: 0x5f44310
        public override bool ContainsKey(string key)
        {
            return _node.ContainsKey(key);
        }

        // PORTED_RVA: 0x5f443bc
        public override bool GetBool(string key, bool defaultValue = false)
        {
            return _node.GetBool(key, defaultValue);
        }

        // PORTED_RVA: 0x5f443c8
        public override double GetDouble(string key, double defaultValue = 0d)
        {
            return _node.GetDouble(key, defaultValue);
        }

        // PORTED_RVA: 0x5f443d4
        public override long GetLong(string key, long defaultValue = 0L)
        {
            return _node.GetLong(key, defaultValue);
        }

        // PORTED_RVA: 0x5f443e0
        public override string GetString(string key, string defaultValue = "")
        {
            return _node.GetString(key, defaultValue);
        }

        // PORTED_RVA: 0x5f443ec
        public override IEntity GetEntity(string key)
        {
            return null;
        }

        // PORTED_RVA: 0x5f443f4
        public override object GetObject(string key)
        {
            return _node[key];
        }

        // PORTED_RVA: 0x660fa48
        public override void Set<T>(string key, T value)
        {
            _node[key] = value;
        }

        // PORTED_RVA: 0x5f4449c
        public override Vector3 GetVector3(string key, Vector3 defaultValue = default)
        {
            IList<float> list = _node.GetFloatList(key);
            if (list.Count > 0)
            {
                return list.GetVector3();
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x5f44538
        public override IArguments Clone()
        {
            return new DescriptionArguments(_node);
        }

        // PORTED_RVA: 0x5f445a4
        public override void Release()
        {
            _node.Clear();
        }

        // PORTED_RVA: 0x5f44648
        public override IEnumerator<KeyValuePair<string, object>> GetEnumerator()
        {
            return _node.GetEnumerator();
        }
    }
}
