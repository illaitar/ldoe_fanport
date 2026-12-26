// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.ChestCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class ChestCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private readonly global::Assets.Core.Game.Battle.Character.CharacterChestContainer _chestContainer;

        // PORTED_RVA: 0x4bcf4c0
        public ChestCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _chestContainer = (global::Assets.Core.Game.Battle.Character.CharacterChestContainer)_controller.CharacterContainer;
        }

        // PORTED_RVA: 0x4bcf5cc
        protected override void OnActivate()
        {
            _controller.Model.Inventories.InventoryChanged += InventoriesOnInventoryChanged;
            UpdateLied();
        }

        // PORTED_RVA: 0x4bcf910
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bcf914
        private void InventoriesOnInventoryChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            UpdateLied();
        }

        // PORTED_RVA: 0x4bcf6d0
        private void UpdateLied()
        {
            bool isEmpty = _controller.Model.Inventories.IsEmpty();
            if (_chestContainer.ChestLidTransform != null)
            {
                _chestContainer.ChestLidTransform.localRotation = isEmpty
                    ? global::UnityEngine.Quaternion.Euler(_chestContainer.ChestLidOpenRotation)
                    : global::UnityEngine.Quaternion.identity;
            }

            if (_chestContainer.ClosedGo != null)
            {
                _chestContainer.ClosedGo.SetActive(!isEmpty);
            }

            if (_chestContainer.OpenedGo != null)
            {
                _chestContainer.OpenedGo.SetActive(isEmpty);
            }
        }

        // PORTED_RVA: 0x4bcf918
        protected override void OnDeactivate()
        {
            _controller.Model.Inventories.InventoryChanged -= InventoriesOnInventoryChanged;
        }
    }
}
