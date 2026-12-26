// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RefreshEventCommand
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RefreshEventCommand : IGlobalMapEventCommand
    {
        private readonly IGlobalMapEventCommand _spawnEventEventCommand;
        private readonly IGlobalMapEventCommand _resetRegionalEncountersEventCommand;

        public bool Valid
        {
            // PORTED_RVA: 0x5e0463c
            get => _resetRegionalEncountersEventCommand.Valid || _spawnEventEventCommand.Valid;
        }

        // PORTED_RVA: 0x5e04750
        public RefreshEventCommand(EntityContext context, IGlobalMapEvent @event, string locationId, string questId, bool allowLocationReset, IDebugLogger logger, GlobalMapEventsHandler globalMapEventsHandler)
        {
            _spawnEventEventCommand = new SpawnEventCommand(context, @event, locationId, questId, logger, globalMapEventsHandler);
            _resetRegionalEncountersEventCommand = new ResetRegionalEncountersEventCommand(context, @event, locationId, allowLocationReset, logger);
        }

        // PORTED_RVA: 0x5e0497c
        public void Execute()
        {
            if (_resetRegionalEncountersEventCommand.Valid)
            {
                _resetRegionalEncountersEventCommand.Execute();
            }
            else
            {
                _spawnEventEventCommand.Execute();
            }
        }
    }
}
