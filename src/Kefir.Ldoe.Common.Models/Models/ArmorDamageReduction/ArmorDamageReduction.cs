// PORTED_CLASS: Models.ArmorDamageReduction.ArmorDamageReduction
using System;

namespace Models.ArmorDamageReduction
{
    public class ArmorDamageReduction : IArmorDamageReduction
    {
        private readonly float _modifier;
        private readonly long _armorLimit;

        // PORTED_RVA: 0x8b06a18
        public ArmorDamageReduction(float modifier)
        {
            _modifier = modifier;
            _armorLimit = (long)Math.Floor(1f / modifier);
        }
    }
}
