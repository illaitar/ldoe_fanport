// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BikeSkinCollection.BikeSkinCollectionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.ChopperMods;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Game.Dialogs.Wardrobe;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.BikeSkinCollection
{
    public class BikeSkinCollectionContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        [Space]
        public AnimatedStackDropController StackDrop;
        [Space]
        public ModelPreviewController ModelPreview;
        [Space]
        public CharacterSkinPreviewerContainer SkinPreviewerContainer;
        [Space]
        public Button ClaimButton;
        [Space]
        public CustomText Timer;
        [Space]
        public List<BikeSkinCollectionPriceItemController> Items;

        // PORTED_RVA: 0x51601b8
        public BikeSkinCollectionContainer()
        {
        }
    }
}
