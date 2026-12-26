// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestDialogContainer
namespace Assets.Core.Game.Dialogs.Inventory.PoliceStation
{
    public class RewardChestDialogContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image TitleIcon;
        public global::TMPro.CustomText TitleLabel;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image StackIcon;
        public global::TMPro.CustomText CellLabel;
        public global::TMPro.CustomText AttemptsAmountLabel;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animation Animation;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Dialogs.Inventory.HardMode.AnimatedStackDropController StackDropController;
        public global::TMPro.CustomText DescriptionLabel;
        public global::TMPro.CustomText AttemptsLabel;

        // PORTED_RVA: 0x50b0ae4
        public RewardChestDialogContainer()
        {
        }
    }
}
