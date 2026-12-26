// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.TradeContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.Trader;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class TradeContainer : MonoBehaviour
    {
        public GameObject Root;
        [SpaceAttribute]
        public Image TitleIcon;
        public CustomText TitleLabel;
        [SpaceAttribute]
        public CustomText TraderMessageLabel;
        [SpaceAttribute]
        public List<InventoryCellController> PriceCell;
        [SpaceAttribute]
        public List<TraderInfoController> PriceInfoController;
        [SpaceAttribute]
        public TraderInfoController ProductInfoController;
        [SpaceAttribute]
        public CustomText TradeLimitLabel;
        public Button TradeButton;
        [SpaceAttribute]
        public List<GameObject> PriceObject;

        // PORTED_RVA: 0x51451e8
        public TradeContainer()
        {
            PriceCell = new List<InventoryCellController>();
            PriceInfoController = new List<TraderInfoController>();
            PriceObject = new List<GameObject>();
        }
    }
}
