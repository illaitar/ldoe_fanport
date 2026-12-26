// PORTED_CLASS: Assets.Core.Models.CharacterImpacts.RoadCharacterImpactSystemDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.CharacterImpacts
{
    public class RoadCharacterImpactSystemDescription : Description.Description
    {
        private readonly string _traceId;
        private readonly int _traceIntId;
        private readonly float _rate;
        private readonly List<string> _impacts;
        private HashSet<string> _tracesBlackList;
        private HashSet<int> _tracesIntBlackList;

        // PORTED_RVA: 0x5e5ddc0
        public RoadCharacterImpactSystemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _traceId = descrNode.GetString("trace_id", string.Empty);
            _traceIntId = string.IsNullOrEmpty(_traceId) ? -1 : HashCode.Combine(_traceId);
            _rate = descrNode.GetFloat("rate", 0f);
            _impacts = descrNode.GetStringList("impacts");
            _tracesBlackList = descrNode.GetHashSet<string>("traces_black_list");
            _tracesIntBlackList = new HashSet<int>(_tracesBlackList.Count);
            foreach (string trace in _tracesBlackList)
            {
                _tracesIntBlackList.Add(HashCode.Combine(trace));
            }
        }

        // PORTED_RVA: 0x5e5e454
        public RoadCharacterImpactSystem CreateSystem(LocationController locationController, References references)
        {
            List<CharacterImpactDescription> impacts = _impacts
                .Select(impactId => references.CharacterImpacts.Impacts[impactId])
                .ToList();
            return new RoadCharacterImpactSystem(locationController, _traceIntId, impacts, Id, _rate, _tracesIntBlackList);
        }
    }
}
