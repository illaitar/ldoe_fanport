// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.BaseElementalAttackDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class BaseElementalAttackDescription : IElementalAttackDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5e29758
        public static BaseElementalAttackDescription Instance { get; }

        // PORTED_RVA: 0x5e297b0
        public string Id => string.Empty;

        // PORTED_RVA: 0x5e297c8
        public IReadOnlyCollection<string> Strength { get; }

        // PORTED_RVA: 0x5e29884
        static BaseElementalAttackDescription()
        {
            Instance = new BaseElementalAttackDescription();
        }

        // PORTED_RVA: 0x5e297d0
        private BaseElementalAttackDescription()
        {
            Strength = Array.Empty<string>();
        }

        // PORTED_RVA: 0x5e2987c
        public bool CheckPenetration(IEnumerable<string> armorWeaknesses)
        {
            return false;
        }
    }
}
