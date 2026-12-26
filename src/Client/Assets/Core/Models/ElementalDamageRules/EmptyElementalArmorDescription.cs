// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.EmptyElementalArmorDescription
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class EmptyElementalArmorDescription : IElementalArmorDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5e28fb0
        public static EmptyElementalArmorDescription Instance { get; }

        // PORTED_RVA: 0x5e29008
        public string Id => string.Empty;

        // PORTED_RVA: 0x5e29020
        public string Type => "empty";

        // PORTED_RVA: 0x5e29068
        static EmptyElementalArmorDescription()
        {
            Instance = new EmptyElementalArmorDescription();
        }

        // PORTED_RVA: 0x5e29060
        private EmptyElementalArmorDescription()
        {
        }
    }
}
