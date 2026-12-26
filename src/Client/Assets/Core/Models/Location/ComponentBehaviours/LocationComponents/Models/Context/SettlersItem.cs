// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context.SettlersItem
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context
{
    public class SettlersItem : ISerializableObject
    {
        // PORTED_RVA: 0x5d3cb38
        // PORTED_RVA: 0x5d3cb40
        public string Uid { get; private set; }
        // PORTED_RVA: 0x5d3cb48
        public string Name { get; }
        // PORTED_RVA: 0x5d3cb50
        public string Spec { get; }
        // PORTED_RVA: 0x5d3cb58
        public bool Injured { get; }
        // PORTED_RVA: 0x5d3cb60
        public HashSet<string> Perks { get; }

        // PORTED_RVA: 0x5d3cbc0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5d39428
        public SettlersItem(string uid, IDictionary<string, object> initNode)
        {
            Uid = uid;
            Name = initNode.GetString("name", string.Empty);
            Spec = initNode.GetString("spec", string.Empty);
            Injured = initNode.GetBool("injured", false);
            Perks = initNode.GetHashSetString("perks");
        }

        // PORTED_RVA: 0x5d396c4
        public SettlersItem(string uid, SettlerData data)
        {
            Uid = uid;
            Name = data.Name;
            Spec = data.Spec;
            Injured = data.Injured;
            Perks = data.Perks;
        }

        // PORTED_RVA: 0x5d39850
        public void SetUid(string uid)
        {
            Uid = uid;
        }

        // PORTED_RVA: 0x5d3cb68
        public bool HasPerk(string perkId)
        {
            return Perks.Contains(perkId);
        }

        // PORTED_RVA: 0x5d3cbc8
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("name", Name);
            writer.NextValue();
            writer.WriteKeyValue("spec", Spec);
            writer.NextValue();
            writer.WriteKeyValue("injured", Injured);
            writer.NextValue();
            writer.WriteKeyValue("perks", Perks);
            writer.WriteDictionaryEnd();
        }
    }
}
