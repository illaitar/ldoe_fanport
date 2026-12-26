// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.CompositeArmorViewDescription
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.MainUI.HealthBar;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class CompositeArmorViewDescription : Description.Description, IElementalArmorViewDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5e26d2c
        public List<string> ArmorsIds { get; private set; }

        // PORTED_RVA: 0x5e26d3c
        public CompositeArmorViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ArmorsIds = descrNode.GetStringList("armors");
        }

        // PORTED_RVA: 0x5e26dc4
        public Color32 GetColorForHealthBarBackground()
        {
            return Color.clear;
        }

        // PORTED_RVA: 0x5e26ddc
        public bool TryGetRicochetView(string ricochetType, ElementalDamageRulesDescription damageRules, out RicochetViewDescription ricochetView)
        {
            foreach (string armorId in ArmorsIds)
            {
                if (damageRules.GetArmorView(armorId).TryGetRicochetView(ricochetType, damageRules, out ricochetView))
                {
                    return true;
                }
            }
            ricochetView = null;
            return false;
        }

        // PORTED_RVA: 0x5e2701c
        public void Draw(ElementalArmorViewContext context)
        {
            if (context.ArmorModel is CompositeArmorModel compositeArmorModel)
            {
                int index = 0;
                int firstEnabledIndex = -1;
                for (; index < compositeArmorModel.Armors.Count; index++)
                {
                    IElementalArmorModel armorModel = compositeArmorModel.Armors[index];
                    if (index >= context.ArmorItems.Count)
                    {
                        return;
                    }
                    IElementalArmorViewDescription armorView = context.ElementalDamageRules.GetArmorView(ArmorsIds[index]);
                    ElementalArmorViewContext subContext = new ElementalArmorViewContext(
                        context.GetSprite,
                        context.ElementalDamageRules,
                        context.IconBackground,
                        context.StateBackground,
                        context.ArmorItems,
                        compositeArmorModel.Armors[index],
                        index);
                    armorView.Draw(subContext);
                    if (firstEnabledIndex < 0 && armorModel.Enabled)
                    {
                        firstEnabledIndex = index;
                    }
                }
                for (; index < context.ArmorItems.Count; index++)
                {
                    context.ArmorItems[index].ElementalArmorEquippedState.State = 0;
                }
                if (firstEnabledIndex < 0)
                {
                    context.StateBackground.State = 0;
                    return;
                }
                context.StateBackground.State = 1;
                IElementalArmorViewDescription firstEnabledArmorView = context.ElementalDamageRules.GetArmorView(ArmorsIds[firstEnabledIndex]);
                context.IconBackground.color = firstEnabledArmorView.GetColorForHealthBarBackground();
                return;
            }
            foreach (ArmorItemContainer armorItem in context.ArmorItems)
            {
                armorItem.ElementalArmorEquippedState.State = 0;
            }
        }
    }
}
