// PORTED_CLASS: Assets.Core.Models.Arguments.LayeredArguments
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Arguments
{
    public class LayeredArguments : AbstractArguments
    {
        private readonly Dictionary<string, object> _local = new Dictionary<string, object>();
        private readonly IArguments _parent;

        // PORTED_RVA: 0x5f446e8
        public LayeredArguments(IArguments parent)
        {
            _parent = parent;
        }

        // PORTED_RVA: 0x5f44784
        public override bool ContainsKey(string key)
        {
            if (_local.ContainsKey(key))
            {
                return true;
            }
            return _parent != null && _parent.ContainsKey(key);
        }

        // PORTED_RVA: 0x5f44870
        public override object GetObject(string key)
        {
            if (_local.TryGetValue(key, out object value))
            {
                return value;
            }
            return _parent?.GetObject(key);
        }

        // PORTED_RVA: 0x5f4496c
        public override bool GetBool(string key, bool defaultValue = false)
        {
            if (_local.ContainsKey(key))
            {
                return _local.GetBool(key, defaultValue);
            }
            return _parent != null ? _parent.GetBool(key, defaultValue) : defaultValue;
        }

        // PORTED_RVA: 0x5f44a88
        public override double GetDouble(string key, double defaultValue = 0d)
        {
            if (_local.ContainsKey(key))
            {
                return _local.GetDouble(key, defaultValue);
            }
            return _parent != null ? _parent.GetDouble(key, defaultValue) : defaultValue;
        }

        // PORTED_RVA: 0x5f44ba4
        public override long GetLong(string key, long defaultValue = 0L)
        {
            if (_local.ContainsKey(key))
            {
                return _local.GetLong(key, defaultValue);
            }
            return _parent != null ? _parent.GetLong(key, defaultValue) : defaultValue;
        }

        // PORTED_RVA: 0x5f44cc0
        public override string GetString(string key, string defaultValue = "")
        {
            if (_local.ContainsKey(key))
            {
                return _local.GetString(key, defaultValue);
            }
            return _parent?.GetString(key, defaultValue) ?? defaultValue;
        }

        // PORTED_RVA: 0x5f44ddc
        public override IEntity GetEntity(string key)
        {
            if (_local.TryGetValue(key, out object value))
            {
                return (IEntity)value;
            }
            if (_parent != null)
            {
                return _parent.GetEntity(key);
            }
            throw new KeyNotFoundException(key);
        }

        // PORTED_RVA: 0x671ac48
        public override void Set<T>(string key, T value)
        {
            _local[key] = value;
        }

        // PORTED_RVA: 0x5f44f44
        public override Vector3 GetVector3(string key, Vector3 defaultValue = default)
        {
            if (_local.ContainsKey(key))
            {
                IList<float> list = _local.GetFloatList(key);
                return list.Count > 0 ? list.GetVector3() : defaultValue;
            }
            return _parent != null ? _parent.GetVector3(key, defaultValue) : defaultValue;
        }

        // PORTED_RVA: 0x5f45098
        public override IArguments Clone()
        {
            Arguments clone = new Arguments();
            if (_parent != null)
            {
                foreach (KeyValuePair<string, object> pair in _parent)
                {
                    clone.Set(pair.Key, pair.Value);
                }
            }
            foreach (KeyValuePair<string, object> pair in _local)
            {
                clone.Set(pair.Key, pair.Value);
            }
            return clone;
        }

        // PORTED_RVA: 0x5f454e0
        public override void Release()
        {
            _local.Clear();
        }

        // PORTED_RVA: 0x5f45530
        public override IEnumerator<KeyValuePair<string, object>> GetEnumerator()
        {
            HashSet<string> seen = new HashSet<string>();
            foreach (KeyValuePair<string, object> pair in _local)
            {
                seen.Add(pair.Key);
                yield return pair;
            }
            if (_parent != null)
            {
                foreach (KeyValuePair<string, object> pair in _parent)
                {
                    if (seen.Add(pair.Key))
                    {
                        yield return pair;
                    }
                }
            }
        }
    }
}
