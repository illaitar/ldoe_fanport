// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.ElementalArmorModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Client.Models.Common;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class ElementalArmorModel : IElementalArmorModel, IModel, ISerializableObject, IChangable
    {
        private readonly ElementalArmorDescription _description;

        // PORTED_RVA: 0x5e282f4
        public event Action Changed;

        // PORTED_RVA: 0x5e2842c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5e28434
        public IElementalArmorDescription ArmorDescription => _description;

        // PORTED_RVA: 0x5e2843c
        public bool Enabled { get; private set; }

        // PORTED_RVA: 0x5e2844c
        public ElementalArmorModel(ElementalDamageRulesDescription rules, ElementalArmorDescription description, IDictionary<string, object> initNode)
        {
            _description = description;
            Enabled = !_description.SaveEnableState || initNode.GetBool("enabled");
        }

        // PORTED_RVA: 0x5e284f4
        public float CalculateDamage(float incomingDamage, IElementalAttackDescription elementalAttack)
        {
            if (!Enabled)
            {
                return incomingDamage;
            }
            return _description.CalculateDamage(incomingDamage, elementalAttack);
        }

        // PORTED_RVA: 0x5e28514
        public HitElementalArmorModifier CalculateElementalArmorModifierType(IElementalAttackDescription elementalAttack)
        {
            if (!Enabled)
            {
                return HitElementalArmorModifier.Unmodified;
            }
            return _description.CalculateElementalArmorModifierType(elementalAttack);
        }

        // PORTED_RVA: 0x5e28538
        public bool CheckProtected(IElementalAttackDescription elementalAttack)
        {
            if (!Enabled)
            {
                return false;
            }
            return _description.CheckProtected(elementalAttack);
        }

        // PORTED_RVA: 0x5e2855c
        public void Disable(string armorId = "")
        {
            Enabled = false;
            CallChanged();
        }

        // PORTED_RVA: 0x5e28598
        public void Enable(string armorId = "")
        {
            Enabled = true;
            CallChanged();
        }

        // PORTED_RVA: 0x5e2857c
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5e285bc
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", _description.Id);
            if (_description.SaveEnableState)
            {
                writer.NextValue();
                writer.WriteKeyValue("enabled", Enabled);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
