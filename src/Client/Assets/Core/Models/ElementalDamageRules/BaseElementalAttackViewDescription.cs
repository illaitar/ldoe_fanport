// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.BaseElementalAttackViewDescription
using System;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using UnityEngine;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class BaseElementalAttackViewDescription : IElementalAttackViewDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5e298e8
        public static BaseElementalAttackViewDescription Instance { get; }

        // PORTED_RVA: 0x5e29940
        public string Id => string.Empty;

        // PORTED_RVA: 0x5e29a64
        static BaseElementalAttackViewDescription()
        {
            Instance = new BaseElementalAttackViewDescription();
        }

        // PORTED_RVA: 0x5e29958
        private BaseElementalAttackViewDescription()
        {
        }

        // PORTED_RVA: 0x5e29960
        public IElementalAttackModifierViewContext GetViewContext()
        {
            return EmptyElementalAttackModifierViewContext.Instance;
        }

        // PORTED_RVA: 0x5e299c4
        public void Draw(IElementalAttackModifierContainer container, Func<string, Sprite> _)
        {
            container.SetElementalModifierActive(false);
        }
    }
}
