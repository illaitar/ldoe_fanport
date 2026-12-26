// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BoxQuests.BoxQuestsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.BoxQuests
{
    public class BoxQuestsDialogContainer : MonoBehaviour
    {
        public CustomText Header;
        public Image Sprite;
        public CustomText Description;
        public LabelNotifyController ErrorFinalizaionText;
        public Button FinilizeButton;
        public Button CloseButton;
        public List<BoxQuestsDialogItemController> Items;

        // PORTED_RVA: 0x5155d10
        public BoxQuestsDialogContainer()
        {
        }
    }
}
