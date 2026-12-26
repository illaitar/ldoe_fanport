// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.TransportByInventoryPartViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class TransportByInventoryPartViewDescription : Description
    {
        // PORTED_RVA: 0x5275bb4
        // PORTED_RVA: 0x5275bbc
        public string Icon { get; private set; }

        // PORTED_RVA: 0x5275bc4
        // PORTED_RVA: 0x5275bcc
        public string TextId { get; private set; }

        // PORTED_RVA: 0x5275bd4
        // PORTED_RVA: 0x5275bdc
        public string TransportId { get; private set; }

        // PORTED_RVA: 0x5275be4
        public TransportByInventoryPartViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            TextId = descrNode.GetString("text", "");
            TransportId = descrNode.GetString("transport", "");
        }
    }
}
