// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.SpiningEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class SpiningEquipmentController : global::Assets.Core.Game.Battle.Equipment.EquipmentController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Equipment.RotorRotationFxController _rotorRotationFxController;
        private global::Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack _overheatStack;

        // PORTED_RVA: 0x4aacb6c
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Game.Battle.Character.CharacterContainer container, bool isUi = false)
        {
            base.Init(manager, stack, characterController, container, isUi);
            _overheatStack = (global::Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack)Stack;
            _rotorRotationFxController.Init(_overheatStack);
        }

        // PORTED_RVA: 0x4aacc70
        protected override void OnUpdate()
        {
            base.OnUpdate();
            _overheatStack.UpdateCurrentRotation(Manager.TsNow);
        }

        // PORTED_RVA: 0x4aaccc8
        public override void Prepare()
        {
            base.Prepare();
            _rotorRotationFxController.Dispose();
        }

        // PORTED_RVA: 0x4aaccf0
        public override void Dispose()
        {
            base.Dispose();
            _rotorRotationFxController.Dispose();
        }

        // PORTED_RVA: 0x4aacd18
        public SpiningEquipmentController()
        {
        }
    }
}
