// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.ElementalArmorDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class ElementalArmorDescription : TypedDescription, IElementalArmorDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly Dictionary<string, float> _weaknesses = new Dictionary<string, float>();
        private readonly float _reduceModifier;

        // PORTED_RVA: 0x5e2763c
        public bool SaveEnableState { get; private set; }

        // PORTED_RVA: 0x5e2764c
        public ElementalArmorDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SaveEnableState = descrNode.GetBool("save_enable_state");
            _reduceModifier = descrNode.GetFloat("reduce_modifier");
            float defaultBoostModifier = descrNode.GetFloat("boost_modifier");
            if (descrNode.TryGetValue("weakness", out object value) && value is IDictionary<string, object> weaknessNode)
            {
                foreach (string key in weaknessNode.Keys)
                {
                    _weaknesses[key] = weaknessNode.TryGetNode(key).GetFloat("boost_modifier", defaultBoostModifier);
                }
            }
            else
            {
                foreach (string weakness in descrNode.GetHashSetString("weakness"))
                {
                    _weaknesses[weakness] = defaultBoostModifier;
                }
            }
        }

        // PORTED_RVA: 0x5e27c4c
        public bool CheckProtected(IElementalAttackDescription elementalAttack)
        {
            return !elementalAttack.CheckPenetration(_weaknesses.Keys);
        }

        // PORTED_RVA: 0x5e27d28
        public float CalculateDamage(float incomingDamage, IElementalAttackDescription elementalAttack)
        {
            if (elementalAttack.CheckPenetration(_weaknesses.Keys))
            {
                return incomingDamage * (1f + GetBoostModifier(elementalAttack));
            }
            return Math.Max(1f, incomingDamage * (1f - _reduceModifier));
        }

        // PORTED_RVA: 0x5e28214
        public HitElementalArmorModifier CalculateElementalArmorModifierType(IElementalAttackDescription elementalAttack)
        {
            return elementalAttack.CheckPenetration(_weaknesses.Keys)
                ? HitElementalArmorModifier.Boost
                : HitElementalArmorModifier.Reduce;
        }

        // PORTED_RVA: 0x5e27e70
        private float GetBoostModifier(IElementalAttackDescription elementalAttack)
        {
            float maxBoost = float.MinValue;
            foreach (string strength in elementalAttack.Strength)
            {
                if (_weaknesses.TryGetValue(strength, out float boost))
                {
                    maxBoost = Math.Max(maxBoost, boost);
                }
            }
            return maxBoost;
        }
    }
}
