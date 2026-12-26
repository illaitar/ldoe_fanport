// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.EmptyElementalArmorModel
using System;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Client.Models.Common;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class EmptyElementalArmorModel : IElementalArmorModel, IModel, ISerializableObject, IChangable
    {
        // PORTED_RVA: 0x5e290d0
        public event Action Changed;

        // PORTED_RVA: 0x5e29208
        public static EmptyElementalArmorModel Instance { get; }

        // PORTED_RVA: 0x5e29260
        public bool IsSerializable => false;

        // PORTED_RVA: 0x5e29268
        public bool Enabled => false;

        // PORTED_RVA: 0x5e29270
        public IElementalArmorDescription ArmorDescription => EmptyElementalArmorDescription.Instance;

        // PORTED_RVA: 0x5e29320
        static EmptyElementalArmorModel()
        {
            Instance = new EmptyElementalArmorModel();
        }

        // PORTED_RVA: 0x5e292f8
        private EmptyElementalArmorModel()
        {
        }

        // PORTED_RVA: 0x5e29300
        public float CalculateDamage(float incomingDamage, IElementalAttackDescription elementalAttack)
        {
            return incomingDamage;
        }

        // PORTED_RVA: 0x5e29304
        public HitElementalArmorModifier CalculateElementalArmorModifierType(IElementalAttackDescription elementalAttack)
        {
            return HitElementalArmorModifier.Unmodified;
        }

        // PORTED_RVA: 0x5e2930c
        public bool CheckProtected(IElementalAttackDescription elementalAttack)
        {
            return false;
        }

        // PORTED_RVA: 0x5e29314
        public void Disable(string armorId = "")
        {
        }

        // PORTED_RVA: 0x5e29318
        public void Enable(string armorId = "")
        {
        }

        // PORTED_RVA: 0x5e2931c
        public void Serialize(ISerializeWriter writer)
        {
        }
    }
}
