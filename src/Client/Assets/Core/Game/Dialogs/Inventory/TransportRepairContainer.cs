// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TransportRepairContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TransportRepairContainer : MonoBehaviour
    {
        public GameObject Root;
        public Image TransportImage;
        [Space]
        public List<RefillRewardCellController> RepairItemController;
        public Transform CellsRootTransform;
        [Space]
        public CustomText HealthAmountText;
        public Image CurrentHpBar;
        public Image RepairedHpBar;
        [Space]
        public StackDropController DropController;
        [Space]
        public StateElementBase TransportTypeState;
        public StateElementBase TipState;

        // PORTED_RVA: 0x5085cf0
        public TransportRepairContainer()
        {
        }
    }
}
