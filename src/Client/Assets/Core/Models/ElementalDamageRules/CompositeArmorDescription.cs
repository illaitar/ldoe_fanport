// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.CompositeArmorDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class CompositeArmorDescription : TypedDescription, IElementalArmorDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5e24ea8
        public List<string> ArmorsIds { get; private set; }

        // PORTED_RVA: 0x5e24eb8
        public CompositeArmorDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ArmorsIds = descrNode.GetStringList("armors");
        }
    }
}
