// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.DespawnRegionalEncountersEventCommand
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class DespawnRegionalEncountersEventCommand : IGlobalMapEventCommand
    {
        private readonly EntityContext _context;
        private readonly IGlobalMapEvent _event;
        private readonly string _locationId;
        private readonly IDebugLogger _logger;

        public bool Valid
        {
            // PORTED_RVA: 0x5e04400
            get => _context.Player.GlobalMapMovement.MapPoints.ExistLocationAssociation(_locationId)
                && _event.Description is RegionalEncountersGlobalMapEventDescription;
        }

        // PORTED_RVA: 0x5e0450c
        public DespawnRegionalEncountersEventCommand(EntityContext context, IGlobalMapEvent @event, string locationId, IDebugLogger logger)
        {
            _context = context;
            _event = @event;
            _locationId = locationId;
            _logger = logger;
        }

        // PORTED_RVA: 0x5e04580
        public void Execute()
        {
            _event.Complete(_context.Player);
        }
    }
}
