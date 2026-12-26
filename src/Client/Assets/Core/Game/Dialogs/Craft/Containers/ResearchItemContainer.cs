// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.ResearchItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using I2.Loc;
using Assets.Core.Manager;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Extensions;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class ResearchItemContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        public Image Background;
        [Space]
        public Sprite Active;
        public Sprite Inactive;
        public Sprite ActiveSpecial;
        public Sprite InactiveSpecial;
        [Space]
        public Image Icon;
        [Space]
        public GameObject NewRecipeGo;
        [Space]
        public CustomText NameLabel;
        public Localize NameLocalize;
        [Space]
        public Color DefaultTextColor;
        public Color LockedTextColor;
        [Space]
        public Button Button;
        [Space]
        public UIElementObject UIElementObject;
        [Space]
        public StateElementBase ElementalAttackModifierEnabledState;
        public Image ElementalAttackModifierIcon;

        // PORTED_RVA: 0x5221f14
        public void SetElementalModifierActive(bool isActive)
        {
            if (ElementalAttackModifierEnabledState != null)
            {
                ElementalAttackModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x5221fb0
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (ElementalAttackModifierIcon != null)
            {
                ElementalAttackModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x5222048
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x5220e18
        public void SetElementalModifierAlpha(float alpha)
        {
            if (ElementalAttackModifierIcon != null)
            {
                ElementalAttackModifierIcon.SetAlpha(alpha);
            }
        }

        // PORTED_RVA: 0x522204c
        public ResearchItemContainer()
        {
        }
    }
}
