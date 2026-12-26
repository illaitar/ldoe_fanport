// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Halloween.CatrinasDialogContainer
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Halloween
{
    public class CatrinasDialogContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        [Space]
        public Image TitleIcon;
        public Image AvatarImage;
        public Image Bar;
        [Space]
        public CustomText TitleLabel;
        public CustomText MessageLabel;
        public CustomText DialogDescriptionLabel;
        public CustomText ButtonLabel;
        public CustomText PointsLabel;
        public CustomText AmountLabel;
        [Space]
        public Button CompleteButton;

        // PORTED_RVA: 0x50c8540
        public CatrinasDialogContainer()
        {
        }
    }
}
