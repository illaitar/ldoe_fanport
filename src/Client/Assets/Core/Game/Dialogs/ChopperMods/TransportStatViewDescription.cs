// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.TransportStatViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class TransportStatViewDescription : Description
    {
        // PORTED_RVA: 0x52788f4
        public string Title { get; }

        // PORTED_RVA: 0x52788fc
        public string ResourceId { get; }

        // PORTED_RVA: 0x5278904
        public float TopAbsoluteLimit { get; }

        // PORTED_RVA: 0x527890c
        public float BottomAbsoluteLimit { get; }

        // PORTED_RVA: 0x5278914
        public bool ReversedDraw { get; }

        // PORTED_RVA: 0x527891c
        public float BaseValue { get; }

        // PORTED_RVA: 0x5278924
        public string PerkId { get; }

        // PORTED_RVA: 0x527892c
        public TransportStatViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Title = descrNode.GetString("title", "");
            ResourceId = descrNode.GetString("resource_id", "");
            TopAbsoluteLimit = descrNode.GetFloat("top_limit", 0f);
            BottomAbsoluteLimit = descrNode.GetFloat("bottom_limit", 0f);
            ReversedDraw = descrNode.GetBool("reversed_draw", false);
            BaseValue = descrNode.GetFloat("base_value", 0f);
            PerkId = descrNode.GetString("perk_id", "");
        }
    }
}
