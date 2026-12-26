// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BaseAngleDetectorRequirement
using System.Collections.Generic;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BaseAngleDetectorRequirement : ConeDetectorRequirement
    {
        // PORTED_RVA: 0x474f64c
        public BaseAngleDetectorRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x474f740
        protected override float GetRotation(CharacterModel model)
        {
            return (float)model.Stats["base_angle"].GetAmount();
        }
    }
}
