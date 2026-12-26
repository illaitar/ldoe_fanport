// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportRepairItemsRowViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs
{
    public class TransportRepairItemsRowViewDescription
    {
        public Dictionary<int, List<string>> Stacks { get; set; }

        // PORTED_RVA: 0x4d3c4f4
        public TransportRepairItemsRowViewDescription(IDictionary<string, object> descrNode)
        {
            Stacks = new Dictionary<int, List<string>>();
            IDictionary<string, object> node = descrNode.TryGetNode("stacks");
            foreach (string key in node.Keys)
            {
                Stacks.Add(Convert.ToInt32(key), node.GetStringList(key));
            }
        }
    }
}
