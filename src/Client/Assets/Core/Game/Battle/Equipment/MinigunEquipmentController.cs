// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.MinigunEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class MinigunEquipmentController : global::Assets.Core.Game.Battle.Equipment.EquipmentController
    {
        private global::Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack _overheatStack;
        private global::Assets.Core.Game.Battle.Equipment.OverheatFxController _overheatFxController;
        private global::Assets.Core.Game.Battle.Equipment.RotorRotationFxController _rotorRotationFxController;
        private global::Assets.Core.Game.Battle.Equipment.MinigunContainer _minigunContainer;

        // PORTED_RVA: 0x4aab998
        public void UpdateRotation()
        {
            _overheatStack.UpdateCurrentRotation(Manager.TsNow);
        }

        // PORTED_RVA: 0x4aab9dc
        protected override void OnUpdate()
        {
            base.OnUpdate();
            if (_overheatStack != null)
            {
                UpdateRotation();
                UpdateHeatEmission();
            }
        }

        // PORTED_RVA: 0x4aaba50
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Game.Battle.Character.CharacterContainer container, bool isUi = false)
        {
            if (_inited)
            {
                return;
            }

            base.Init(manager, stack, characterController, container, isUi);
            _overheatStack = (global::Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack)Stack;
            _minigunContainer = (global::Assets.Core.Game.Battle.Equipment.MinigunContainer)WeaponContainer;
            _rotorRotationFxController = _minigunContainer.RotorRotationFxController;
            _overheatFxController = _minigunContainer.OverheatFxController;
            _overheatStack.HeatingStateChanged += HeatingStateChanged;
            _overheatStack.RotorRotationStarted += RotorRotationStarted;
            if (_overheatStack.OverheatDescription.UseRotor)
            {
                _rotorRotationFxController.Init(_overheatStack);
            }
            _overheatFxController.Init(_overheatStack);
            CallInited();
        }

        // PORTED_RVA: 0x4aabf30
        private void RotorRotationStarted()
        {
            if (_isUi || _overheatStack.Rotation > 0.3 || CharacterController.Model.CurrentDpadSpeed > 0.01f)
            {
                return;
            }

            global::Assets.Core.Models.Weapon.Views.WeaponView weaponView =
                Manager.References.WeaponViews[CharacterController.Model.Weapon.Id];
            CharacterController.PlaySound(weaponView.GetHitEmptySounds(_overheatStack, 2));
        }

        // PORTED_RVA: 0x4aac044
        private void HeatingStateChanged(bool overheatState)
        {
            if (!overheatState || _isUi)
            {
                return;
            }

            global::Assets.Core.Models.Weapon.Views.WeaponView weaponView =
                Manager.References.WeaponViews[CharacterController.Model.Weapon.Id];
            CharacterController.PlaySound(weaponView.GetHitEmptySounds(_overheatStack, 1));
        }

        // PORTED_RVA: 0x4aaba0c
        private void UpdateHeatEmission()
        {
            _overheatStack.UpdateCurrentTemperature(Manager.TsNow);
        }

        // PORTED_RVA: 0x4aac11c
        public override void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            if (_overheatStack != null)
            {
                _overheatStack.HeatingStateChanged -= HeatingStateChanged;
                _overheatStack.RotorRotationStarted -= RotorRotationStarted;
                if (_overheatStack.OverheatDescription.UseRotor)
                {
                    _rotorRotationFxController.Dispose();
                }
            }
            if (_overheatFxController != null)
            {
                _overheatFxController.Dispose();
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4aac298
        public MinigunEquipmentController()
        {
        }
    }
}
