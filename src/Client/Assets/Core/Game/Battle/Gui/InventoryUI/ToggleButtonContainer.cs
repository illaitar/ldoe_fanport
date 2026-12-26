// PORTED_CLASS: Assets.Core.Game.Battle.Gui.InventoryUI.ToggleButtonContainer
namespace Assets.Core.Game.Battle.Gui.InventoryUI
{
    public class ToggleButtonContainer : global::Assets.Core.Game.Battle.Gui.InventoryUI.ButtonContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image BackgroundImage;
        public global::UnityEngine.Sprite BackgroundSprite1;
        public global::UnityEngine.Sprite BackgroundSprite2;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image ButtonIcon;
        public global::UnityEngine.Sprite IconSprite1;
        public global::UnityEngine.Sprite IconSprite2;

        // PORTED_RVA: 0x4ca4790
        public void ChangeState(bool state)
        {
            ButtonIcon.sprite = state ? IconSprite2 : IconSprite1;
            BackgroundImage.sprite = state ? BackgroundSprite2 : BackgroundSprite1;
        }

        // PORTED_RVA: 0x4ca47f4
        public ToggleButtonContainer()
        {
        }
    }
}
