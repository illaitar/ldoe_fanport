// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicPerksContainer
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public class MechanicPerksContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Button ConfirmButton;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText PointsCountLabel;
        public string PointsColor;
        public global::TMPro.CustomText DescriptionLabel;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicPerkSelectionButtonController> Perks;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Button SkipButton;
        public global::TMPro.CustomText SkipPrice;
        public global::UnityEngine.GameObject SkipButtonGO;

        // PORTED_RVA: 0x50b6204
        public MechanicPerksContainer()
        {
        }
    }
}
