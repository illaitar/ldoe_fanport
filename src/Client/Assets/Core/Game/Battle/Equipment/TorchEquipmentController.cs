// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.TorchEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Equipment
{
    public class TorchEquipmentController : global::Assets.Core.Game.Battle.Equipment.EquipmentController
    {
        public global::UnityEngine.MeshRenderer TorchRenderer;
        private global::UnityEngine.MaterialPropertyBlock _propertyBlock;
        private global::Assets.Core.Game.Battle.Equipment.TorchWeaponContainer _torchContainer;

        // PORTED_RVA: 0x4aad324
        protected override void OnAwake()
        {
            base.OnAwake();
            _torchContainer = (global::Assets.Core.Game.Battle.Equipment.TorchWeaponContainer)WeaponContainer;
            _propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
        }

        // PORTED_RVA: 0x4aad41c
        private void Start()
        {
            if (!_inited)
            {
                TurnOffFire();
            }
        }

        // PORTED_RVA: 0x4aad5a4
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Game.Battle.Character.CharacterContainer container, bool isUi = false)
        {
            base.Init(manager, stack, characterController, container, isUi);
            TurnOnFire();
        }

        // PORTED_RVA: 0x4aad738
        protected override void OnInitCachedObject()
        {
            TurnOffFire();
        }

        // PORTED_RVA: 0x4aad5c0
        public void TurnOnFire()
        {
            foreach (global::UnityEngine.GameObject fireEffect in _torchContainer.FireEffects)
            {
                fireEffect.SetSafeActive(true);
            }
            _propertyBlock.SetFloat("_EmitValue", 1f);
            TorchRenderer.SetPropertyBlock(_propertyBlock);
        }

        // PORTED_RVA: 0x4aad42c
        public void TurnOffFire()
        {
            foreach (global::UnityEngine.GameObject fireEffect in _torchContainer.FireEffects)
            {
                fireEffect.SetSafeActive(false);
            }
            _propertyBlock.SetFloat("_EmitValue", 0f);
            TorchRenderer.SetPropertyBlock(_propertyBlock);
        }

        // PORTED_RVA: 0x4aad73c
        public override void Dispose()
        {
            TurnOffFire();
            base.Dispose();
        }

        // PORTED_RVA: 0x4aad758
        public TorchEquipmentController()
        {
        }
    }
}
