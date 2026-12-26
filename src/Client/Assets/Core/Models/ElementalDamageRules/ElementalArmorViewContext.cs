// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.ElementalArmorViewContext
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.MainUI.HealthBar;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Models.ElementalDamageRules
{
    public readonly struct ElementalArmorViewContext
    {
        // PORTED_RVA: 0x5e2883c
        public Func<string, Sprite> GetSprite { get; }

        // PORTED_RVA: 0x5e28844
        public ElementalDamageRulesDescription ElementalDamageRules { get; }

        // PORTED_RVA: 0x5e2884c
        public Graphic IconBackground { get; }

        // PORTED_RVA: 0x5e28854
        public StateElementBase StateBackground { get; }

        // PORTED_RVA: 0x5e2885c
        public List<ArmorItemContainer> ArmorItems { get; }

        // PORTED_RVA: 0x5e28864
        public IElementalArmorModel ArmorModel { get; }

        // PORTED_RVA: 0x5e2886c
        public int CurrentArmorIndex { get; }

        // PORTED_RVA: 0x5e275a0
        public ElementalArmorViewContext(
            Func<string, Sprite> getSprite,
            ElementalDamageRulesDescription elementalDamageRules,
            Graphic iconBackground,
            StateElementBase stateBackground,
            List<ArmorItemContainer> armorItems,
            IElementalArmorModel armorModel,
            int currentArmorIndex = 0)
        {
            GetSprite = getSprite;
            ElementalDamageRules = elementalDamageRules;
            IconBackground = iconBackground;
            StateBackground = stateBackground;
            ArmorItems = armorItems;
            ArmorModel = armorModel;
            CurrentArmorIndex = currentArmorIndex;
        }
    }
}
