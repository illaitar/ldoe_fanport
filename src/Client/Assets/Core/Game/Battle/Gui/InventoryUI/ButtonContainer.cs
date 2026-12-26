// PORTED_CLASS: Assets.Core.Game.Battle.Gui.InventoryUI.ButtonContainer
namespace Assets.Core.Game.Battle.Gui.InventoryUI
{
    public class ButtonContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject Root;
        public global::UnityEngine.UI.Button Button;
        public global::TMPro.CustomText ButtonLabel;
        public global::I2.Loc.Localize ButtonLocalize;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.InputModule.SingleShortcutTip ShortcutTip;

        public bool Interactable
        {
            // PORTED_RVA: 0x4ca2958
            get => Button != null && Button.interactable;
        }

        // PORTED_RVA: 0x4ca29e0
        public void ChangeInteractable(bool state)
        {
            Button.interactable = state;
        }

        // PORTED_RVA: 0x4ca29fc
        public void SetLocalizeTerm(string term)
        {
            ButtonLocalize.SetTerm(term);
        }

        // PORTED_RVA: 0x4ca2a14
        public void SetActiveButton(bool isActive)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Root, isActive);
        }

        // PORTED_RVA: 0x4ca2a20
        public ButtonContainer()
        {
        }
    }
}
