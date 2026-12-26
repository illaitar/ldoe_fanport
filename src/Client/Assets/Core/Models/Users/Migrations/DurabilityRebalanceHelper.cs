// PORTED_CLASS: Assets.Core.Models.Users.Migrations.DurabilityRebalanceHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.Users.Migrations.MigrationReferences;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public static class DurabilityRebalanceHelper
    {
        private const string _boostDurabilityKey = "boost_durability";
        private const string _decreaseDurabilityKey = "decrease_durability";

        // PORTED_RVA: 0x5fe50d8
        public static void RescaleStack(IDictionary<string, object> stackNode, DurabilityRebalanceChange change)
        {
            if (change.From <= 0)
            {
                return;
            }
            int boostDurability = stackNode.GetInt(_boostDurabilityKey, 0);
            if (boostDurability != 0)
            {
                stackNode[_boostDurabilityKey] = Scale(boostDurability, change);
            }
            if (stackNode.ContainsKey("durability"))
            {
                int durability = stackNode.GetInt("durability", 0);
                int decreaseDurability = stackNode.GetInt(_decreaseDurabilityKey, 0);
                int? rescaled = Rescale(durability, boostDurability, decreaseDurability, change);
                if (!rescaled.HasValue)
                {
                    stackNode.Remove("durability");
                }
                else
                {
                    stackNode["durability"] = rescaled.Value;
                }
            }
        }

        // PORTED_RVA: 0x5fed370
        public static int? Rescale(int durability, int boostDurability, int decreaseDurability, DurabilityRebalanceChange change)
        {
            if (durability <= 0 || change.To <= 0)
            {
                return 0;
            }
            int newMax = change.To - decreaseDurability + Scale(boostDurability, change);
            if (newMax <= 0)
            {
                return 0;
            }
            if (durability < boostDurability - decreaseDurability + change.From)
            {
                return Math.Min(Math.Max(Scale(durability, change), 1), newMax);
            }
            if (decreaseDurability == 0)
            {
                return null;
            }
            return newMax;
        }

        // PORTED_RVA: 0x5fed2a4
        private static int Scale(int value, DurabilityRebalanceChange change)
        {
            return (int)Math.Round((double)value * change.To / change.From, MidpointRounding.AwayFromZero);
        }
    }
}
