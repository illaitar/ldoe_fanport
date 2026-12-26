// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.CompositeArmorModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Client.Models.Common;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class CompositeArmorModel : IElementalArmorModel, IModel, ISerializableObject, IChangable
    {
        private readonly CompositeArmorDescription _description;

        // PORTED_RVA: 0x5e24f34
        public event Action Changed;

        // PORTED_RVA: 0x5e2506c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5e25074
        public bool Enabled => Armors.Any(armor => armor.Enabled);

        // PORTED_RVA: 0x5e25170
        public IElementalArmorDescription ArmorDescription => _description;

        // PORTED_RVA: 0x5e25178
        public List<IElementalArmorModel> Armors { get; }

        // PORTED_RVA: 0x5e25180
        public CompositeArmorModel(ElementalDamageRulesDescription rules, CompositeArmorDescription description, IDictionary<string, object> initNode)
        {
            _description = description;
            Armors = new List<IElementalArmorModel>(_description.ArmorsIds.Count);
            IDictionary<string, object> armorsNode = initNode.TryGetNode("armors");
            foreach (string armorId in _description.ArmorsIds)
            {
                IDictionary<string, object> armorInitNode = armorsNode.TryGetNode(armorId);
                IElementalArmorDescription armorDescription = rules.GetArmor(armorId);
                IElementalArmorModel armorModel = FactoryManager.Factory.Build<IElementalArmorModel>(armorDescription.Type, new object[] { rules, armorDescription, armorInitNode });
                Armors.Add(armorModel);
            }
        }

        // PORTED_RVA: 0x5e25664
        public float CalculateDamage(float incomingDamage, IElementalAttackDescription elementalAttack)
        {
            foreach (IElementalArmorModel armor in Armors)
            {
                incomingDamage = armor.CalculateDamage(incomingDamage, elementalAttack);
            }
            return incomingDamage;
        }

        // PORTED_RVA: 0x5e25828
        public HitElementalArmorModifier CalculateElementalArmorModifierType(IElementalAttackDescription elementalAttack)
        {
            bool hasReduce = false;
            bool hasBoost = false;
            foreach (IElementalArmorModel armor in Armors)
            {
                HitElementalArmorModifier modifier = armor.CalculateElementalArmorModifierType(elementalAttack);
                if (modifier == HitElementalArmorModifier.Reduce)
                {
                    hasReduce = true;
                }
                else if (modifier == HitElementalArmorModifier.Boost)
                {
                    hasBoost = true;
                }
            }
            if (hasReduce == hasBoost)
            {
                return HitElementalArmorModifier.Unmodified;
            }
            return hasReduce ? HitElementalArmorModifier.Reduce : HitElementalArmorModifier.Boost;
        }

        // PORTED_RVA: 0x5e25a10
        public bool CheckProtected(IElementalAttackDescription elementalAttack)
        {
            return Armors.Any(armor => armor.CheckProtected(elementalAttack));
        }

        // PORTED_RVA: 0x5e25b00
        public void Enable(string armorId = "")
        {
            if (string.IsNullOrEmpty(armorId))
            {
                EnableAll();
                return;
            }
            foreach (IElementalArmorModel armor in Armors)
            {
                if (armor.ArmorDescription.Id == armorId)
                {
                    armor.Enable();
                    CallChanged();
                    break;
                }
            }
        }

        // PORTED_RVA: 0x5e2600c
        public void Disable(string armorId = "")
        {
            if (string.IsNullOrEmpty(armorId))
            {
                DisableAll();
                return;
            }
            foreach (IElementalArmorModel armor in Armors)
            {
                if (armor.ArmorDescription.Id == armorId)
                {
                    armor.Disable();
                    CallChanged();
                    break;
                }
            }
        }

        // PORTED_RVA: 0x5e25e14
        private void EnableAll()
        {
            foreach (IElementalArmorModel armor in Armors)
            {
                armor.Enable();
            }
            CallChanged();
        }

        // PORTED_RVA: 0x5e26320
        private void DisableAll()
        {
            foreach (IElementalArmorModel armor in Armors)
            {
                armor.Disable();
            }
            CallChanged();
        }

        // PORTED_RVA: 0x5e25ff0
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5e264fc
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", _description.Id);
            writer.NextValue();
            writer.WriteKey("armors");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (IElementalArmorModel armor in Armors)
            {
                if (armor.IsSerializable)
                {
                    if (needNext)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKeyValue(armor.ArmorDescription.Id, armor);
                    needNext = true;
                }
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
