// PORTED_CLASS: Assets.Core.Models.Companions.CompanionsModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionsModel : IModel, ISerializableObject
    {
        private readonly Dictionary<string, CompanionState> _states;

        // PORTED_RVA: 0x44f3ce8
        public bool IsSerializable => true;

        // PORTED_RVA: 0x44f3cf0
        public CompanionsModel(IDictionary<string, object> initNode)
        {
            _states = new Dictionary<string, CompanionState>();
            IDictionary<string, object> statesNode = initNode.TryGetNode("states");
            if (statesNode == null)
            {
                return;
            }

            foreach (string key in statesNode.Keys)
            {
                _states.Add(key, new CompanionState(statesNode.GetNode(key)));
            }
        }

        // PORTED_RVA: 0x44f4114
        public bool TryGet(string companionId, out CompanionState state)
        {
            return _states.TryGetValue(companionId, out state);
        }

        // PORTED_RVA: 0x44f417c
        public bool TryAdd(string companionId, CompanionState state)
        {
            return _states.TryAdd(companionId, state);
        }

        // PORTED_RVA: 0x44f41e4
        public void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x44f42ac
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("states");
            writer.WriteDictionaryStart();

            bool first = true;
            foreach (KeyValuePair<string, CompanionState> pair in _states)
            {
                if (!first)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue(pair.Key, pair.Value);
                first = false;
            }

            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
