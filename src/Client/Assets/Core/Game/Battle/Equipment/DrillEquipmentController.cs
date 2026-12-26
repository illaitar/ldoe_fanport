// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.DrillEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class DrillEquipmentController : global::Assets.Core.Game.Battle.Equipment.EquipmentController
    {
        // PORTED_RVA: 0x4aa8118
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Game.Battle.Character.CharacterContainer container, bool isUi = false)
        {
            base.Init(manager, stack, characterController, container, isUi);
            ToolContainer.ToolObject.SetActive(true);
            if (ToolContainer.ToolWorkSfx != null)
            {
                ToolContainer.ToolWorkSfx.Activate(false, global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.zero, false);
            }
            if (WeaponContainer.WeaponAnimator != null)
            {
                WeaponContainer.WeaponAnimator.enabled = true;
            }
        }

        // PORTED_RVA: 0x4aa82a4
        public override void Prepare()
        {
            base.Prepare();
            ToolContainer.ToolObject.SetActive(false);
            if (ToolContainer.ToolWorkSfx != null)
            {
                ToolContainer.ToolWorkSfx.StopParticles();
            }
            if (WeaponContainer.WeaponAnimator != null)
            {
                WeaponContainer.WeaponAnimator.enabled = false;
            }
        }

        // PORTED_RVA: 0x4aa8454
        public override void Dispose()
        {
            base.Dispose();
            ToolContainer.ToolObject.SetActive(false);
            if (ToolContainer.ToolWorkSfx != null)
            {
                ToolContainer.ToolWorkSfx.StopParticles();
            }
            if (WeaponContainer.WeaponAnimator != null)
            {
                WeaponContainer.WeaponAnimator.enabled = false;
            }
        }

        // PORTED_RVA: 0x4aa855c
        public DrillEquipmentController()
        {
        }
    }
}
