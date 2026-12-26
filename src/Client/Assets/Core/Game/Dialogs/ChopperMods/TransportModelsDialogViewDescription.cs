// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.TransportModelsDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class TransportModelsDialogViewDescription : Description
    {
        // PORTED_RVA: 0x527712c
        // PORTED_RVA: 0x5277134
        public string LevelStringTerm { get; private set; }

        // PORTED_RVA: 0x527713c
        // PORTED_RVA: 0x5277144
        public Dictionary<string, StatsUpgradesViewDescription> TransportViewDescriptions { get; private set; }

        // PORTED_RVA: 0x527714c
        // PORTED_RVA: 0x5277154
        public string DurabilityIcon { get; private set; }

        // PORTED_RVA: 0x527715c
        // PORTED_RVA: 0x5277164
        public string FuelIcon { get; private set; }

        // PORTED_RVA: 0x527716c
        // PORTED_RVA: 0x5277174
        public string InventoryIcon { get; private set; }

        // PORTED_RVA: 0x527717c
        // PORTED_RVA: 0x5277184
        public string MaximumLevelTextId { get; private set; }

        // PORTED_RVA: 0x527718c
        // PORTED_RVA: 0x5277194
        public IDictionary<string, TransportByInventoryPartViewDescription> TransportsPartsViewDescriptions { get; private set; }

        // PORTED_RVA: 0x527719c
        // PORTED_RVA: 0x52771a4
        public string DraftsTextId { get; private set; }

        // PORTED_RVA: 0x52771ac
        // PORTED_RVA: 0x52771b4
        public string SelectTextId { get; private set; }

        // PORTED_RVA: 0x52771bc
        // PORTED_RVA: 0x52771c4
        public string LevelUpTextId { get; private set; }

        // PORTED_RVA: 0x52771cc
        public TransportModelsDialogViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TransportViewDescriptions = BuildDictionaryDescription<StatsUpgradesViewDescription>(descrNode.GetNode("transport_view_description"));
            LevelStringTerm = descrNode.GetString("level_term", "");
            DurabilityIcon = descrNode.GetString("durability_icon", "");
            FuelIcon = descrNode.GetString("fuel_icon", "");
            InventoryIcon = descrNode.GetString("inventory_icon", "");
            MaximumLevelTextId = descrNode.GetString("maximum_level_text", "");
            DraftsTextId = descrNode.GetString("drafts_text", "");
            SelectTextId = descrNode.GetString("select_text", "");
            TransportsPartsViewDescriptions = BuildDictionaryDescription<TransportByInventoryPartViewDescription>(descrNode.GetNode("transports_by_inventory_parts"));
            LevelUpTextId = descrNode.GetString("level_up_text", "");
        }
    }
}
