// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.SightedWeaponEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Equipment
{
    public class SightedWeaponEquipmentController : global::Assets.Core.Game.Battle.Equipment.EquipmentController
    {
        public global::UnityEngine.GameObject LaserLineGo;

        // PORTED_RVA: 0x4aacaf8
        private void Start()
        {
            TurnOffLaser();
        }

        // PORTED_RVA: 0x4aacb18
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Game.Battle.Character.CharacterContainer container, bool isUi = false)
        {
            base.Init(manager, stack, characterController, container, isUi);
            TurnOnLaser();
        }

        // PORTED_RVA: 0x4aacb38
        public void TurnOnLaser()
        {
            LaserLineGo.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4aacb08
        public void TurnOffLaser()
        {
            LaserLineGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4aacb48
        public override void Dispose()
        {
            base.Dispose();
            TurnOffLaser();
        }

        // PORTED_RVA: 0x4aacb68
        public SightedWeaponEquipmentController()
        {
        }
    }
}
