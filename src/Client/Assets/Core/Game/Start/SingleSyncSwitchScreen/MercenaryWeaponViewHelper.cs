// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.MercenaryWeaponViewHelper
using System.Collections.Generic;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public static class MercenaryWeaponViewHelper
    {
        // PORTED_RVA: 0x4822f30
        public static WeaponInventoryStack CreateWeaponInventoryStack(GameManager manager, string weaponStackId, IDictionary<string, string> weaponSlots)
        {
            WeaponInventoryStack weaponStack = (WeaponInventoryStack)manager.References.GetInventoryStack(weaponStackId, 1);
            weaponStack.SetModules(weaponSlots);
            return weaponStack;
        }

        // PORTED_RVA: 0x4822ff8
        public static EquipmentController CreateWeapon(GameManager manager, WeaponInventoryStack weaponStack, CharacterSwitchScreenContainer characterContainer, NewMercenariesPreviewDescription preview)
        {
            EquipmentController equipmentController = CreateWeaponPlacer(manager, weaponStack.Id);
            if (equipmentController != null)
            {
                AttachWeaponUiToCharacter(manager, weaponStack, equipmentController, characterContainer);
            }
            if (equipmentController != null)
            {
                UpdateDualHandWeaponTransform(equipmentController, preview.DualWeaponPosition, preview.DualWeaponRotation);
            }
            return equipmentController;
        }

        // PORTED_RVA: 0x48230f4
        private static EquipmentController CreateWeaponPlacer(GameManager manager, string inventoryStackId)
        {
            EquipmentController prefab = SwitchScreenWeaponHelper.GetWeaponPlacerPrefab(manager.LoadManager, manager.References, inventoryStackId);
            if (prefab == null)
            {
                return null;
            }
            EquipmentController equipmentController = Object.Instantiate(prefab);
            equipmentController.CachedTransform.localPosition = Vector3.zero;
            equipmentController.CachedTransform.localRotation = Quaternion.Euler(Vector3.zero);
            return equipmentController;
        }

        // PORTED_RVA: 0x48232d8
        private static void AttachWeaponUiToCharacter(GameManager manager, WeaponInventoryStack inventoryStack, EquipmentController weaponPlacer, CharacterSwitchScreenContainer characterContainer)
        {
            WeaponGenerationData data = new WeaponGenerationData(manager.Player.Character, inventoryStack, string.Empty);
            Transform root = weaponPlacer.WeaponContainer.WeaponHanding == WeaponContainer.EWeaponHanding.Right
                ? characterContainer.RightHandWeaponRootTransform
                : characterContainer.LeftHandWeaponRootTransform;
            weaponPlacer.CachedTransform.SetParent(root, false);
            weaponPlacer.CachedTransform.localPosition = Vector3.zero;
            weaponPlacer.CachedTransform.localRotation = Quaternion.Euler(Vector3.zero);
            SA_Extensions_GameObject.SetLayerRecursively(weaponPlacer.CachedGo, root.gameObject.layer);
            weaponPlacer.GetSwitchScreenWeaponDecorator().Decorate(weaponPlacer, characterContainer);
            WeaponGenerationWeaponAsset weaponAsset = SwitchScreenWeaponHelper.GetWeaponAsset(manager.LoadManager, data.WeaponId);
            foreach (Renderer renderer in weaponPlacer.WeaponContainer.WeaponGenerationView.MeshRenderers)
            {
                renderer.material = characterContainer.WeaponUiMaterial;
            }
            List<WeaponGenerationView> views = new List<WeaponGenerationView>
            {
                weaponPlacer.WeaponContainer.WeaponGenerationView
            };
            SwitchScreenWeaponHelper.CombineMesh(views, data, weaponAsset, characterContainer.transform);
        }

        // PORTED_RVA: 0x48237f0
        private static void UpdateDualHandWeaponTransform(EquipmentController equipmentController, Vector3 dualWeaponPosition, Vector3 dualWeaponRotation)
        {
            if (equipmentController.WeaponContainer.WeaponDualTransform != null)
            {
                equipmentController.WeaponContainer.WeaponDualTransform.localPosition = dualWeaponPosition;
                equipmentController.WeaponContainer.WeaponDualTransform.localRotation = Quaternion.Euler(dualWeaponRotation);
            }
        }

        // PORTED_RVA: 0x482390c
        public static void UpdatePose(Animator animator, EquipmentController weaponPlacer)
        {
            WeaponContainer.WeaponAttackAnimation attackAnimation = weaponPlacer
                ? weaponPlacer.WeaponContainer.AttackAnimation
                : WeaponContainer.WeaponAttackAnimation.Fists;
            animator.SetTrigger(SwitchScreenWeaponHelper.GetWeaponAnimationTrigger(attackAnimation));
        }
    }
}
