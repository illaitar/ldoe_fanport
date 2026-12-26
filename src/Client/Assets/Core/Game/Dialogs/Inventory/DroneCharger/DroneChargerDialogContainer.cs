// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DroneCharger.DroneChargerDialogContainer
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.DroneCharger
{
    public class DroneChargerDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public PutDroneButtonController PutDroneButtonController;
        public SkipChargeButtonController SkipChargeButtonController;
        public ChargeDroneCellController ChargeDroneCellController;
        public ChargeDroneAnimationsController ChargeDroneAnimationsController;

        // PORTED_RVA: 0x50f08e0
        public DroneChargerDialogContainer()
        {
        }
    }
}
