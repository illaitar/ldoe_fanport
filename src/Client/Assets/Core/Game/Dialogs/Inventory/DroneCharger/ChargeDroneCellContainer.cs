// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DroneCharger.ChargeDroneCellContainer
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.DroneCharger
{
    public class ChargeDroneCellContainer : MonoBehaviour
    {
        public StackDropController StackDropController;
        public InventoryCellController ChargeCell;
        public CanvasGroup DroneCanvasGroup;
        public float LockedDroneAlpha;
        public float UnlockedDroneAlpha;

        // PORTED_RVA: 0x50edf74
        public ChargeDroneCellContainer()
        {
        }
    }
}
