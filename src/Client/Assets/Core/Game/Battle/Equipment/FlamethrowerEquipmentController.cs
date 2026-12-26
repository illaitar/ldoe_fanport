// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.FlamethrowerEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class FlamethrowerEquipmentController : global::Assets.Core.Game.Battle.Equipment.SporeDisolverEquipmentController
    {
        private global::Assets.Core.Game.Battle.Equipment.BowContainer _bowContainer;

        // PORTED_RVA: 0x4aab510
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Game.Battle.Character.CharacterContainer container, bool isUi = false)
        {
            base.Init(manager, stack, characterController, container, isUi);
            _bowContainer = (global::Assets.Core.Game.Battle.Equipment.BowContainer)WeaponContainer;
            _bowContainer.FollowObject.ResetFollow(true);
            _bowContainer.FollowObject.Target = container.AnimatorController.BackTransform;
        }

        // PORTED_RVA: 0x4aab790
        public override global::Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.ISwitchScreenWeaponDecorator GetSwitchScreenWeaponDecorator()
        {
            return new global::Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.FlamethrowerDecorator();
        }

        // PORTED_RVA: 0x4aab7e4
        public override void Dispose()
        {
            base.Dispose();
            if (_overheatStack != null)
            {
                _bowContainer.FollowObject.ResetFollow(true);
            }
        }

        // PORTED_RVA: 0x4aab8bc
        public FlamethrowerEquipmentController()
        {
        }
    }
}
