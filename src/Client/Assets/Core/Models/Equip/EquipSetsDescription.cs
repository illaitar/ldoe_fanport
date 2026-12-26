// PORTED_CLASS: Assets.Core.Models.Equip.EquipSetsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Equip
{
    public class EquipSetsDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly Dictionary<string, SetDescription> _stackSetDictionary = new Dictionary<string, SetDescription>();

        public Descriptions<SetDescription> Sets { get; }

        // PORTED_RVA: 0x5dd7118
        public EquipSetsDescription(IDictionary<string, object> descrNode)
            : base("equip_sets", descrNode)
        {
            Sets = CreateDescriptions<SetDescription>(descrNode.GetNode("sets"));
            foreach (KeyValuePair<string, SetDescription> pair in Sets)
            {
                foreach (string stackId in pair.Value.InventoryStacks)
                {
                    _stackSetDictionary.Add(stackId, pair.Value);
                }
            }
        }

        // PORTED_RVA: 0x5dd7488
        public bool TryGetSet(string stackId, out SetDescription value)
        {
            return _stackSetDictionary.TryGetValue(stackId, out value);
        }
    }
}
