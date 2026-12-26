// PORTED_CLASS: Assets.Core.Models.CharacterImpacts.RoadCharacterImpactSystem
using System.Collections.Generic;
using Assets.Core.Ecs.System;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.CharacterImpacts
{
    public class RoadCharacterImpactSystem : RateSystem<CharacterModel>
    {
        private readonly List<CharacterImpactDescription> _impacts;
        private readonly LocationController _locationController;
        private readonly int _traceId;
        private readonly HashSet<int> _tracesBlackList;

        // PORTED_RVA: 0x5e5e184
        public RoadCharacterImpactSystem(LocationController locationController, int traceId, List<CharacterImpactDescription> impacts, string systemId, float rate, HashSet<int> tracesBlackList)
            : base(systemId, rate, 1)
        {
            _locationController = locationController;
            _traceId = traceId;
            _impacts = impacts;
            _tracesBlackList = tracesBlackList;
        }

        // PORTED_RVA: 0x5e5e244
        protected override void Update(CharacterModel character, double deltaTime)
        {
            if (!_locationController.RoadsController.HasTraceInPosition(_traceId, character.Position))
            {
                return;
            }
            if (_locationController.RoadsController.HasAnyTraceInPosition(_tracesBlackList, character.Position))
            {
                return;
            }
            for (int i = 0; i < _impacts.Count; i++)
            {
                _impacts[i].Apply(character, null, 1.0);
            }
        }
    }
}
