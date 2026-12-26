// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicExchangeCellContainer
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public class MechanicExchangeCellContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Models.ElementalDamageRules.IElementalAttackModifierContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.RectTransform CellTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image Icon;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText Count;
        public global::Assets.Core.Any.Tween.SpriteFeelAnimation Bar;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.UI.State.StateElementBase ElementalModifierEnabledState;
        public global::UnityEngine.UI.Image ElementalModifierIcon;

        // PORTED_RVA: 0x50b2d58
        public void SetElementalModifierActive(bool isActive)
        {
            if (ElementalModifierEnabledState != null)
            {
                ElementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x50b2df4
        public void SetElementalModifierSpriteItem(global::UnityEngine.Sprite spriteItem)
        {
            if (ElementalModifierIcon != null)
            {
                ElementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x50b2e8c
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x50b2e90
        public MechanicExchangeCellContainer()
        {
        }
    }
}
