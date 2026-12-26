// PORTED_CLASS: Assets.Core.Models.CharacterImpacts.CharacterImpactSystem
using System.Collections.Generic;
using Assets.Core.Ecs.System;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.CharacterImpacts
{
    public class CharacterImpactSystem : RateSystem<CharacterModel>
    {
        private readonly List<CharacterImpactDescription> _impacts;

        // PORTED_RVA: 0x5e5d3a4
        public CharacterImpactSystem(List<CharacterImpactDescription> impacts, string id, float rate)
            : base(id, rate, 1)
        {
            _impacts = impacts;
        }

        // PORTED_RVA: 0x5e5d424
        protected override void Update(CharacterModel item, double deltaTime)
        {
            for (int i = 0; i < _impacts.Count; i++)
            {
                _impacts[i].Apply(item, null, 1.0);
            }
        }
    }
}
