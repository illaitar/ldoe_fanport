// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.NextCycleTransitionAllowedAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Common.ReactCore;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class NextCycleTransitionAllowedAdapter : BaseCoreController, IModelAdapter, IController
    {
        private readonly RegionalEncountersModel _model;
        private readonly bool _propertyAlreadyExist;
        private readonly bool _oldNextCycleTransitionAllowed;

        // PORTED_RVA: 0x5e07ef8
        public NextCycleTransitionAllowedAdapter(RegionalEncountersModel model, IDictionary<string, object> initNode, string bossStageId)
        {
            _model = model;
            _propertyAlreadyExist = initNode.ContainsKey("is_next_cycle_transition_allowed");
            _oldNextCycleTransitionAllowed = initNode.TryGetNode(bossStageId).GetBool("is_next_cycle_transition_allowed", false);
        }

        // PORTED_RVA: 0x5e08018
        protected override void OnActivate()
        {
            if (!_propertyAlreadyExist && _oldNextCycleTransitionAllowed)
            {
                _model.AllowNextCycleTransition();
            }
        }

        // PORTED_RVA: 0x5e08048
        protected override void OnDeactivate()
        {
        }
    }
}
