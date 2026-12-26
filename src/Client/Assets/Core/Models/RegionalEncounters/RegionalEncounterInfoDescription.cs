// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncounterInfoDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncounterInfoDescription : Description.Description
    {
        public enum RarityState
        {
            Common = 0,
            Rare = 1,
            ExtraRare = 2,
        }

        // PORTED_RVA: 0x5e02c9c
        public int BossPoints { get; }

        // PORTED_RVA: 0x5e02ca4
        public RarityState Rarity { get; }

        // PORTED_RVA: 0x5e02cac
        public double AdditionalResourceAmount { get; }

        // PORTED_RVA: 0x5e02cb4
        public RegionalEncounterInfoDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BossPoints = descrNode.GetInt("boss_points");
            string rarity = descrNode.GetString("rarity", "common");
            switch (rarity)
            {
                case "common":
                    Rarity = RarityState.Common;
                    break;
                case "rare":
                    Rarity = RarityState.Rare;
                    break;
                case "extra_rare":
                    Rarity = RarityState.ExtraRare;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            AdditionalResourceAmount = descrNode.GetDouble("additional_resource_amount");
        }
    }
}
