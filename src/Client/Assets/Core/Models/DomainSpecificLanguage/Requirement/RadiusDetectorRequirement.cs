// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RadiusDetectorRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class RadiusDetectorRequirement : Requirement
    {
        private readonly float _radius;

        // PORTED_RVA: 0x4773fac
        public RadiusDetectorRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _radius = descrNode.GetFloat("radius", 0f);
        }

        // PORTED_RVA: 0x4774040
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CharacterModel source = (CharacterModel)arguments.GetEntity("source");
            CharacterModel target = (CharacterModel)arguments.GetEntity("target");
            return (target.Position - source.Position).sqrMagnitude <= _radius * _radius;
        }
    }
}
