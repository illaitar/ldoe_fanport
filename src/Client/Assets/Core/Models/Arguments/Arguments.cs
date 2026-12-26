// PORTED_CLASS: Assets.Core.Models.Arguments.Arguments
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Arguments
{
    public class Arguments : AbstractArguments
    {
        // PORTED_RVA: 0x5f44244
        private static readonly Stack<Arguments> _argsPool = new Stack<Arguments>(StackSize);
        private readonly Dictionary<string, object> _args;
        private const int StackSize = 1000;

        // PORTED_RVA: 0x5f4343c
        public Arguments()
        {
            _args = new Dictionary<string, object>();
        }

        // PORTED_RVA: 0x5f3969c
        public static Arguments GetFromPool()
        {
            if (_argsPool.Count == 0)
            {
                return new Arguments();
            }
            Arguments args = _argsPool.Pop();
            args.Clear();
            return args;
        }

        // PORTED_RVA: 0x5f43514
        public static Arguments GetFromPoolAndPrepare(IArguments newArgsData)
        {
            Arguments args = GetFromPool();
            if (newArgsData != null)
            {
                args.SetArgs(newArgsData);
            }
            return args;
        }

        // PORTED_RVA: 0x5f43878
        public Arguments(IArguments args)
        {
            _args = new Dictionary<string, object>(args.Count());
            foreach (KeyValuePair<string, object> pair in args)
            {
                _args[pair.Key] = pair.Value;
            }
        }

        // PORTED_RVA: 0x5f43bec
        public override bool ContainsKey(string key)
        {
            return _args.ContainsKey(key);
        }

        // PORTED_RVA: 0x5f43c44
        public override bool GetBool(string key, bool defaultValue = false)
        {
            return _args.GetBool(key, defaultValue);
        }

        // PORTED_RVA: 0x5f43c50
        public override double GetDouble(string key, double defaultValue = 0d)
        {
            return _args.GetDouble(key, defaultValue);
        }

        // PORTED_RVA: 0x5f43c5c
        public override long GetLong(string key, long defaultValue = 0L)
        {
            return _args.GetLong(key, defaultValue);
        }

        // PORTED_RVA: 0x5f43c68
        public override string GetString(string key, string defaultValue = "")
        {
            return _args.GetString(key, defaultValue);
        }

        // PORTED_RVA: 0x5f43c74
        public override IEntity GetEntity(string key)
        {
            return (IEntity)_args[key];
        }

        // PORTED_RVA: 0x5f43d08
        public override object GetObject(string key)
        {
            return _args.TryGetValue(key, out object value) ? value : null;
        }

        // PORTED_RVA: 0x5f43d80
        public void AddBool(string key, bool value)
        {
            Set(key, value);
        }

        // PORTED_RVA: 0x5f43dfc
        public void AddDouble(string key, double value)
        {
            Set(key, value);
        }

        // PORTED_RVA: 0x5f43e80
        public void AddLong(string key, long value)
        {
            Set(key, value);
        }

        // PORTED_RVA: 0x5f43efc
        public void AddString(string key, string value)
        {
            Set(key, value);
        }

        // PORTED_RVA: 0x5f3976c
        public void AddEntity(string key, IEntity value)
        {
            Set(key, value);
        }

        // PORTED_RVA: 0x5f397e8
        public void AddObject(string key, object value)
        {
            Set(key, value);
        }

        // PORTED_RVA: 0x68df808
        public override void Set<T>(string key, T value)
        {
            _args[key] = value;
        }

        // PORTED_RVA: 0x5f43f78
        public override Vector3 GetVector3(string key, Vector3 defaultValue = default)
        {
            IList<float> list = _args.GetFloatList(key);
            if (list.Count > 0)
            {
                return list.GetVector3();
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x5f434c4
        public void Clear()
        {
            _args.Clear();
        }

        // PORTED_RVA: 0x5f44014
        public override IArguments Clone()
        {
            return new Arguments(this);
        }

        // PORTED_RVA: 0x5f4406c
        public override void Release()
        {
            if (_argsPool.Count < StackSize)
            {
                Clear();
                _argsPool.Push(this);
            }
        }

        // PORTED_RVA: 0x5f44138
        public override IEnumerator<KeyValuePair<string, object>> GetEnumerator()
        {
            return _args.GetEnumerator();
        }

        // PORTED_RVA: 0x5f43588
        private void SetArgs(IArguments args)
        {
            foreach (KeyValuePair<string, object> pair in args)
            {
                _args[pair.Key] = pair.Value;
            }
        }

        // PORTED_RVA: 0x5f441cc
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _argsPool.Clear();
        }
    }
}
