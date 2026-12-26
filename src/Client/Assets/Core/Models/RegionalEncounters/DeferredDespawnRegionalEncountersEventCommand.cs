// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.DeferredDespawnRegionalEncountersEventCommand
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class DeferredDespawnRegionalEncountersEventCommand : IGlobalMapEventCommand
    {
        private readonly EntityContext _context;
        private readonly IGlobalMapEvent _event;
        private readonly string _locationId;
        private readonly EncounterLifetimes _lifetimes;
        private readonly IDebugLogger _logger;

        public bool Valid
        {
            // PORTED_RVA: 0x5e03f48
            get => _context.Player.GlobalMapMovement.MapPoints.ExistLocationAssociation(_locationId)
                && _event.Description is RegionalEncountersGlobalMapEventDescription;
        }

        // PORTED_RVA: 0x5e04054
        public DeferredDespawnRegionalEncountersEventCommand(EntityContext context, IGlobalMapEvent @event, string locationId, EncounterLifetimes lifetimes, IDebugLogger logger)
        {
            _context = context;
            _event = @event;
            _locationId = locationId;
            _lifetimes = lifetimes;
            _logger = logger;
        }

        // PORTED_RVA: 0x5e040e4
        public void Execute()
        {
            double remainingLifetime = _lifetimes.GetRemainingLifetime(_locationId);
            _event.SetTs(Math.Max(remainingLifetime, 1.0));
        }
    }
}
