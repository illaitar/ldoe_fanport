// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.BowEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Equipment
{
    public class BowEquipmentController : global::Assets.Core.Game.Battle.Equipment.EquipmentController
    {
        protected global::Assets.Core.Game.Battle.Equipment.BowContainer _bowContainer;
        private global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack _stack;

        // PORTED_RVA: 0x4aa572c
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Game.Battle.Character.CharacterContainer container, bool isUi = false)
        {
            base.Init(manager, stack, characterController, container, isUi);
            _bowContainer = (global::Assets.Core.Game.Battle.Equipment.BowContainer)WeaponContainer;
            _bowContainer.FollowObject.ResetFollow(true);
            GetQuiverTransform(container);
            _bowContainer.MaxArrows.SetSafeActive(true);
            _bowContainer.HalfArrows.SetSafeActive(true);
            _bowContainer.MinArrows.SetSafeActive(true);
            _stack = (global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack)stack;
            _stack.DurabilityChanged += OnDurabilityChanged;
            OnDurabilityChanged(_stack, _stack.Durability, _stack.Durability);
        }

        // PORTED_RVA: 0x4aa5c2c
        protected virtual void GetQuiverTransform(global::Assets.Core.Game.Battle.Character.CharacterContainer container)
        {
            _bowContainer.FollowObject.Target = container.AnimatorController.BackTransform;
        }

        // PORTED_RVA: 0x4aa5c60
        public override void SetToLocationDecorationView()
        {
            _bowContainer = (global::Assets.Core.Game.Battle.Equipment.BowContainer)WeaponContainer;
            _bowContainer.QuiverTransform.localRotation = global::UnityEngine.Quaternion.Euler(_bowContainer.QuiverRotation);
            _bowContainer.QuiverTransform.localPosition = _bowContainer.QuiverOffset;
        }

        // PORTED_RVA: 0x4aa5af4
        private void OnDurabilityChanged(global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack stack, int olddurability, int newdurability)
        {
            int maxDurability = stack.GetMaximumDurability();
            if (newdurability <= (maxDurability * 2) / 3)
            {
                _bowContainer.MaxArrows.SetActive(false);
            }
            if (newdurability <= maxDurability / 3)
            {
                _bowContainer.HalfArrows.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4aa5d9c
        public override global::Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.ISwitchScreenWeaponDecorator GetSwitchScreenWeaponDecorator()
        {
            return new global::Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenWeaponDecorators.BowWeaponDecorator();
        }

        // PORTED_RVA: 0x4aa5df0
        public override void Dispose()
        {
            base.Dispose();
            if (_stack != null)
            {
                _bowContainer.FollowObject.ResetFollow(true);
                _stack.DurabilityChanged -= OnDurabilityChanged;
            }
        }

        // PORTED_RVA: 0x4aa6014
        public BowEquipmentController()
        {
        }
    }
}
