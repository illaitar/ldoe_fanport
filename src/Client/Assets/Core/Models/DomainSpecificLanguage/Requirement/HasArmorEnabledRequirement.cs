// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.HasArmorEnabledRequirement
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class HasArmorEnabledRequirement : Requirement
    {
        private readonly HashSet<string> _armors;

        // PORTED_RVA: 0x4762030
        public HasArmorEnabledRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _armors = descrNode.GetHashSetString("armors");
        }

        // PORTED_RVA: 0x47620cc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IElementalArmorModel armor = ((CharacterModel)entity)?.ElementalArmor?.Value;
            if (armor == null)
            {
                return false;
            }
            if (armor is CompositeArmorModel compositeArmor)
            {
                return compositeArmor.Armors.Any(currentArmor => currentArmor.Enabled && _armors.Contains(currentArmor.ArmorDescription.Id));
            }
            return armor.Enabled && _armors.Contains(armor.ArmorDescription.Id);
        }
    }
}
