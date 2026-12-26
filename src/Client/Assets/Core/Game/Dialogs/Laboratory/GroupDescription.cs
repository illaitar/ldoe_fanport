// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.GroupDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class GroupDescription
    {
        // PORTED_RVA: 0x4fceec8
        public string Group { get; }

        // PORTED_RVA: 0x4fceed0
        public float Weight { get; }

        // PORTED_RVA: 0x4fcee04
        public GroupDescription(IDictionary<string, object> node)
        {
            Group = node.GetString("group", string.Empty);
            Weight = node.GetFloat("weight", 0f);
        }
    }
}
