// PORTED_CLASS: Assets.Core.Models.Users.ServerResourceHistoryContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Users
{
    public class ServerResourceHistoryContainer : IModel, ISerializableObject
    {
        private readonly HashSet<string> _points;

        // PORTED_RVA: 0x5fa7958
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5fa7960
        public int Count => _points.Count;

        // PORTED_RVA: 0x5fa79a8
        public IEnumerable<string> Points => _points;

        // PORTED_RVA: 0x5f996a0
        public ServerResourceHistoryContainer(IDictionary<string, object> initNode)
        {
            _points = initNode.GetHashSet<string>("points");
        }

        // PORTED_RVA: 0x5fa79b0
        public bool Contains(string point)
        {
            return _points.Contains(point);
        }

        // PORTED_RVA: 0x5fa7a08
        public bool Add(IEnumerable<string> allServerPoints)
        {
            bool changed = _points.Add(allServerPoints);
            if (changed)
            {
                SaveData();
            }
            return changed;
        }

        // PORTED_RVA: 0x5fa7a74
        private void SaveData()
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5fa7b3c
        public bool Remove(string point)
        {
            bool changed = _points.Remove(point);
            if (changed)
            {
                SaveData();
            }
            return changed;
        }

        // PORTED_RVA: 0x5fa7ba8
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("points", (IEnumerable<string>)_points);
            writer.WriteDictionaryEnd();
        }
    }
}
