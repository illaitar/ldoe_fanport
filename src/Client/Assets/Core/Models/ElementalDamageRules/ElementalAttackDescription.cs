// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.ElementalAttackDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class ElementalAttackDescription : Description.Description, IElementalAttackDescription, IDescription, IIdentified
    {
        private readonly HashSet<string> _strength;

        // PORTED_RVA: 0x5e29acc
        public IReadOnlyCollection<string> Strength => _strength;

        // PORTED_RVA: 0x5e29ad4
        public ElementalAttackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _strength = descrNode.GetHashSetString("strength");
        }

        // PORTED_RVA: 0x5e29b5c
        public bool CheckPenetration(IEnumerable<string> armorWeaknesses)
        {
            return _strength.ContainsAny(armorWeaknesses);
        }
    }
}
