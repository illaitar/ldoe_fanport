// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.ResetRegionalEncountersEventCommand
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class ResetRegionalEncountersEventCommand : IGlobalMapEventCommand
    {
        private readonly EntityContext _context;
        private readonly IGlobalMapEvent _event;
        private readonly string _locationId;
        private readonly bool _allowLocationReset;
        private readonly IDebugLogger _logger;

        public bool Valid
        {
            // PORTED_RVA: 0x5e04ac0
            get => _context.Player.GlobalMapMovement.MapPoints.ExistLocationAssociation(_locationId)
                && _event.Description is RegionalEncountersGlobalMapEventDescription;
        }

        // PORTED_RVA: 0x5e048f8
        public ResetRegionalEncountersEventCommand(EntityContext context, IGlobalMapEvent @event, string locationId, bool allowLocationReset, IDebugLogger logger)
        {
            _context = context;
            _event = @event;
            _locationId = locationId;
            _allowLocationReset = allowLocationReset;
            _logger = logger;
        }

        // PORTED_RVA: 0x5e04bcc
        public void Execute()
        {
            GlobalMapLocationDescription locationDescription = _context.GlobalMap.Description.Locations[_locationId];
            int pointId = _context.Player.GlobalMapMovement.MapPoints.GetAssociatedPointId(locationDescription);
            double eventTime = _event.Description.CalculateEventTime(_context.Player, pointId);
            _event.SetTs(eventTime);
            if (_allowLocationReset && locationDescription.ReloadLevelsOnEventSpawn)
            {
                _context.GlobalMap.ReloadLocation(_context.Player, _locationId);
            }
        }
    }
}
