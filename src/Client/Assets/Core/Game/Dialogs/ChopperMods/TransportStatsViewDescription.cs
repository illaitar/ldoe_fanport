// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.TransportStatsViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class TransportStatsViewDescription : Description
    {
        // PORTED_RVA: 0x5278b00
        // PORTED_RVA: 0x5278b08
        public string CaptionTerm { get; private set; }

        // PORTED_RVA: 0x5278b10
        // PORTED_RVA: 0x5278b18
        public Dictionary<string, TransportStatViewDescription> TransportStatViewDescriptions { get; private set; }

        // PORTED_RVA: 0x5278b20
        public TransportStatsViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CaptionTerm = descrNode.GetString("caption_label", "");
            TransportStatViewDescriptions = BuildDictionaryDescription<TransportStatViewDescription>(descrNode.GetNode("stats"));
        }
    }
}
