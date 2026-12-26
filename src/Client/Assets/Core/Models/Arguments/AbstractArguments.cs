// PORTED_CLASS: Assets.Core.Models.Arguments.AbstractArguments
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using UnityEngine;

namespace Assets.Core.Models.Arguments
{
    public abstract class AbstractArguments : IArguments, IReadOnlyArguments, IEnumerable<KeyValuePair<string, object>>, IEnumerable
    {
        public abstract bool ContainsKey(string key);
        public abstract bool GetBool(string key, bool defaultValue = false);
        public abstract double GetDouble(string key, double defaultValue = 0d);
        public abstract long GetLong(string key, long defaultValue = 0L);
        public abstract string GetString(string key, string defaultValue = "");
        public abstract IEntity GetEntity(string key);
        public abstract object GetObject(string key);
        public abstract void Set<T>(string key, T value);
        public abstract Vector3 GetVector3(string key, Vector3 defaultValue = default);
        public abstract IArguments Clone();
        public abstract void Release();
        public abstract IEnumerator<KeyValuePair<string, object>> GetEnumerator();

        // PORTED_RVA: 0x668cb40
        public T Get<T>(string key, T defaultValue = default)
        {
            if (ContainsKey(key))
            {
                return (T)GetObject(key);
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x668cd50
        public ValueTuple<bool, T> TryGet<T>(string key, T defaultValue = default)
        {
            if (ContainsKey(key))
            {
                object obj = GetObject(key);
                if (obj is T)
                {
                    return (true, (T)obj);
                }
            }
            return (false, defaultValue);
        }

        // PORTED_RVA: 0x5f43424
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x5f43434
        protected AbstractArguments()
        {
        }
    }
}
