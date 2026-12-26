// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.BaseCollectionContainer
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Collection;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.Collections;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class BaseCollectionContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject Root;
        [SpaceAttribute]
        public Image TitleIcon;
        public CustomText TitleLabel;
        [SpaceAttribute]
        public ButtonContainer FinalizeButton;
        public ButtonContainer AutofillButton;
        [SpaceAttribute]
        public List<BaseCollectionItemController> Items;
        public List<BaseCollectionItemController> ItemsCount6;

        // PORTED_RVA: 0x5143944
        public void SetupCollectionTitleView(CollectionView collectionView, GameManager manager)
        {
            TitleLabel.text = LocalizationManager.GetTermTranslation(collectionView.Name);
            if (TitleIcon != null)
            {
                TitleIcon.sprite = manager.LoadManager.GetSprite(collectionView.TitleIcon);
                TitleIcon.SetNativeSize();
            }
        }

        // PORTED_RVA: 0x5143a8c
        public void SetupCollectionFinalizeButtonView(IBuildingCollectionDescription collectionDescription, CollectionView collectionView, bool isReadyToFinalize, bool thereIsAvailableShopPackId)
        {
            string term;
            if (thereIsAvailableShopPackId && !isReadyToFinalize)
            {
                term = string.IsNullOrEmpty(collectionView.BuyShopPackButtonText)
                    ? "ui_buy_button"
                    : collectionView.BuyShopPackButtonText;
            }
            else
            {
                term = string.IsNullOrEmpty(collectionView.FinalizeButtonText)
                    ? "ui_inventory_collection_finilize_button"
                    : collectionView.FinalizeButtonText;
            }
            FinalizeButton.SetLocalizeTerm(term);
        }

        // PORTED_RVA: 0x5143b3c
        public BaseCollectionContainer()
        {
        }
    }
}
