// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.SporeDisolverEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class SporeDisolverEquipmentController : global::Assets.Core.Game.Battle.Equipment.EquipmentController
    {
        protected global::Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack _overheatStack;

        // PORTED_RVA: 0x4aab644
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Game.Battle.Character.CharacterContainer container, bool isUi = false)
        {
            base.Init(manager, stack, characterController, container, isUi);
            _overheatStack = (global::Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack)Stack;
            _overheatStack.RotorRotationStarted += RotorRotationStarted;
        }

        // PORTED_RVA: 0x4aacd1c
        protected override void OnUpdate()
        {
            base.OnUpdate();
            if (_overheatStack != null)
            {
                UpdateRotation();
            }
        }

        // PORTED_RVA: 0x4aacd44
        private void UpdateRotation()
        {
            _overheatStack.UpdateCurrentRotation(Manager.TsNow);
        }

        // PORTED_RVA: 0x4aacd88
        private void RotorRotationStarted()
        {
            if (_isUi || CharacterController.Model.CurrentDpadSpeed > 0.01f)
            {
                return;
            }

            global::Assets.Core.Models.Weapon.Views.WeaponView weaponView =
                Manager.References.WeaponViews[CharacterController.Model.Weapon.Id];
            CharacterController.PlaySound(weaponView.GetHitEmptySounds(_overheatStack, 0));
            CharacterController.PlaySound(weaponView.GetHitEmptySounds(_overheatStack, 2));
        }

        // PORTED_RVA: 0x4aab824
        public override void Dispose()
        {
            base.Dispose();
            if (_overheatStack != null)
            {
                _overheatStack.RotorRotationStarted -= RotorRotationStarted;
            }
        }

        // PORTED_RVA: 0x4aab8c0
        public SporeDisolverEquipmentController()
        {
        }
    }
}
