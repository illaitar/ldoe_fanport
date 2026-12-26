// PORTED_CLASS: Assets.Core.Models.Users.Migrations.WeaponMigrationInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    internal class WeaponMigrationInfo
    {
        // PORTED_RVA: 0x5fffcd8
        // PORTED_RVA: 0x5fffce0
        public float Base { get; private set; }

        // PORTED_RVA: 0x5fffce8
        // PORTED_RVA: 0x5fffcf0
        public IList<IDictionary<string, float>> Slots { get; private set; }

        // PORTED_RVA: 0x5ffebe8
        public WeaponMigrationInfo(IDictionary<string, object> node)
        {
            Base = node.GetFloat("base", 0f);
            Slots = new List<IDictionary<string, float>>();
            IList<IDictionary<string, object>> slotsList = node.GetNodeList("slots");
            foreach (IDictionary<string, object> slotNode in slotsList)
            {
                Dictionary<string, float> slotDict = new Dictionary<string, float>();
                foreach (KeyValuePair<string, object> kvp in slotNode)
                {
                    slotDict.Add(kvp.Key, slotNode.GetFloat(kvp.Key, 0f));
                }

                Slots.Add(slotDict);
            }
        }
    }
}
