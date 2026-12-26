// PORTED_CLASS: Assets.Core.Models.CharacterImpacts.CharacterImpactSystemDescription
using System.Collections.Generic;
using System.Linq;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.CharacterImpacts
{
    public class CharacterImpactSystemDescription : Description.Description
    {
        private readonly float _rate;
        private readonly List<string> _impacts;

        // PORTED_RVA: 0x5e5d4c4
        public CharacterImpactSystemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _rate = descrNode.GetFloat("rate", 0f);
            _impacts = descrNode.GetStringList("impacts");
        }

        // PORTED_RVA: 0x5e5d578
        public CharacterImpactSystem CreateSystem(References references)
        {
            List<CharacterImpactDescription> impacts = _impacts
                .Select(impactId => references.CharacterImpacts.Impacts[impactId])
                .ToList();
            return new CharacterImpactSystem(impacts, Id, _rate);
        }
    }
}
