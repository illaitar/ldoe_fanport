// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.WardrobeSkinCollection.WardrobeSkinCollectionDialogContainer
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Game.Dialogs.Wardrobe;
using Client.UI.Common.ClickHoldController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.WardrobeSkinCollection
{
    public class WardrobeSkinCollectionDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public AnimatedStackDropController StackDrop;
        public CharacterSkinPreviewerContainer SkinPreviewerContainer;
        public Button ClaimButton;
        public CustomText Timer;
        public CustomText CollectionProgress;
        public Image ProgressBar;
        public CustomText PriceLabel;
        public GuiClickController CollectionCell;
        public GuiClickController RewardCell;
        public Image CollectionCellImage;
        public Image RewardCellImage;

        // PORTED_RVA: 0x508ee58
        public WardrobeSkinCollectionDialogContainer()
        {
        }
    }
}
