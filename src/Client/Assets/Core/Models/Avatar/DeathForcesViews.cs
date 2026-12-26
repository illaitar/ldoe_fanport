// PORTED_CLASS: Assets.Core.Models.Avatar.DeathForcesViews
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Avatar
{
    public class DeathForcesViews : DebugDictionary<string, Vector3>
    {
        // PORTED_RVA: 0x5f3caf0
        public DeathForcesViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                List<float> values = node.GetFloatList(pair.Key);
                Add(pair.Key, new Vector3(values[0], values[1], values[2]));
            }
        }
    }
}
