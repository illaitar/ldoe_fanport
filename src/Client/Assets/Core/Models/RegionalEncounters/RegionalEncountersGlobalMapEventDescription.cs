// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncountersGlobalMapEventDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncountersGlobalMapEventDescription : GlobalMapEventDescription
    {
        // PORTED_RVA: 0x5e1db24
        public RegionalEncountersGlobalMapEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5e1db2c
        public override bool Check(IEntity player)
        {
            if (!base.Check(player))
            {
                return false;
            }

            return TryGetActualModel(player.Context.Player, RegionalEncountersModelProvider.Filter.ActiveEncounter, out RegionalEncountersModel _);
        }

        // PORTED_RVA: 0x5e1df28
        public bool BaseCheck(IEntity player)
        {
            return PlayerRequirement.Check(player);
        }

        // PORTED_RVA: 0x5e1df30
        public override double CalculateEventTime(IEntity player, int eventPointId)
        {
            RegionalEncountersModelProvider provider = player.Context.Player.RegionalEncountersModelProvider;
            double maxLifetime = 0.0;
            foreach (string location in Locations)
            {
                if (provider.TryGetAvailableModelByLocation(location, RegionalEncountersModelProvider.Filter.PoolEncounter, out RegionalEncountersModel model, out string _))
                {
                    maxLifetime = Math.Max(maxLifetime, model.GetRemainingEncounterLifetime(location));
                }
            }

            return maxLifetime;
        }

        // PORTED_RVA: 0x5e1dc1c
        private bool TryGetActualModel(Player player, RegionalEncountersModelProvider.Filter filter, out RegionalEncountersModel actualModel)
        {
            actualModel = null;
            RegionalEncountersModelProvider provider = player.RegionalEncountersModelProvider;
            foreach (string location in Locations)
            {
                if (provider.TryGetAvailableModelByLocation(location, filter, out RegionalEncountersModel model, out string _))
                {
                    actualModel = model;
                    break;
                }
            }

            return actualModel != null;
        }
    }
}
