// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.EmptyElementalArmorViewDescription
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using UnityEngine;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class EmptyElementalArmorViewDescription : IElementalArmorViewDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5e29388
        public static EmptyElementalArmorViewDescription Instance { get; }

        // PORTED_RVA: 0x5e293e0
        public string Id => string.Empty;

        // PORTED_RVA: 0x5e294c0
        static EmptyElementalArmorViewDescription()
        {
            Instance = new EmptyElementalArmorViewDescription();
        }

        // PORTED_RVA: 0x5e293f8
        private EmptyElementalArmorViewDescription()
        {
        }

        // PORTED_RVA: 0x5e29400
        public void Draw(ElementalArmorViewContext context)
        {
            context.ArmorItems[context.CurrentArmorIndex].ElementalArmorEquippedState.State = 0;
            context.StateBackground.State = 0;
        }

        // PORTED_RVA: 0x5e29488
        public Color32 GetColorForHealthBarBackground()
        {
            return Color.clear;
        }

        // PORTED_RVA: 0x5e294a0
        public bool TryGetRicochetView(string ricochetType, ElementalDamageRulesDescription damageRules, out RicochetViewDescription ricochetView)
        {
            ricochetView = null;
            return false;
        }
    }
}
