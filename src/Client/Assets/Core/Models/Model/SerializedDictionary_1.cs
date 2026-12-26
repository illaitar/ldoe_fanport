// PORTED_CLASS: Assets.Core.Models.Model.SerializedDictionary`1
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Model
{
    public class SerializedDictionary<T> : DebugDictionary<string, T>, ISerializableObject where T : ISerializableObject
    {
        private readonly Func<T, bool> _checkDefault;

        // PORTED_RVA: 0x7a83d18
        public bool IsSerializable => true;

        // PORTED_RVA: 0x7a83d20
        public SerializedDictionary(Func<T, bool> checkDefault = null)
        {
            _checkDefault = checkDefault ?? CheckDefault;
        }

        // PORTED_RVA: 0x7a83da0
        private bool CheckDefault(T arg)
        {
            return false;
        }

        // PORTED_RVA: 0x7a83da8
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasPrevious = false;
            foreach (KeyValuePair<string, T> pair in this)
            {
                if (!_checkDefault(pair.Value) && pair.Value.IsSerializable)
                {
                    if (hasPrevious)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKey(pair.Key);
                    writer.WriteValue(pair.Value);
                    hasPrevious = true;
                }
            }
            writer.WriteDictionaryEnd();
        }
    }
}
