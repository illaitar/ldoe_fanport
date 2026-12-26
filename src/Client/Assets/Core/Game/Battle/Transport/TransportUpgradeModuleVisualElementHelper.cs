// PORTED_CLASS: Assets.Core.Game.Battle.Transport.TransportUpgradeModuleVisualElementHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public static class TransportUpgradeModuleVisualElementHelper
    {
        // PORTED_RVA: 0x4a57e8c
        public static async global::System.Threading.Tasks.Task InstallAllCharacters(global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.Characters.CharacterModel> models, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Any.IPlaceholderOwner placeholderOwner)
        {
            foreach (global::Assets.Core.Models.Characters.CharacterModel model in models)
            {
                if (!placeholderOwner.TryGetPlaceholder(model.PlaceholderName, out global::UnityEngine.Transform placeholder))
                {
                    throw new global::System.InvalidOperationException("Impossible to install character to placeholder. There is no placeholder with name {}.");
                }

                await InstallCharacter(model, battleController, placeholder);
            }
        }

        // PORTED_RVA: 0x4a57f98
        public static async global::System.Threading.Tasks.Task InstallCharacter(global::Assets.Core.Models.Characters.CharacterModel model, global::Assets.Core.Game.Battle.BattleController battleController, global::UnityEngine.Transform placeholder)
        {
            (bool found, global::Assets.Core.Game.Battle.Character.CharacterController controller) = await battleController.LocationCharactersController.TryGetCharacterControllerAsync(model);
            if (!found)
            {
                return;
            }

            if (controller.StartPositionIsSet)
            {
                InitUpgradeModuleCharacterTransform(controller, placeholder);
                return;
            }

            model.SetPosition(placeholder.position, false, true);
            model.SetRotation(global::UnityEngine.Vector3.zero, true);
            model.Stats["base_angle"].SetAmount(placeholder.eulerAngles.y);
            controller.StartPositionSet += OnStartPositionSet;

            // PORTED_RVA: 0x4a581c8
            void OnStartPositionSet(global::Assets.Core.Game.Battle.Character.CharacterController external)
            {
                if (controller != external)
                {
                    return;
                }

                controller.StartPositionSet -= OnStartPositionSet;
                InitUpgradeModuleCharacterTransform(controller, placeholder);
            }
        }

        // PORTED_RVA: 0x4a580a4
        private static void InitUpgradeModuleCharacterTransform(global::Assets.Core.Game.Battle.Character.CharacterController controller, global::UnityEngine.Transform placeholder)
        {
            controller.Model.SetPosition(placeholder.localPosition, false, true);
            controller.CharacterContainer.Transfrom.SetParent(placeholder, false);
            controller.transform.SetLocalPositionAndRotation(global::UnityEngine.Vector3.zero, global::UnityEngine.Quaternion.identity);
        }

        // PORTED_RVA: 0x4a53340
        public static void InstallAllUpgradeModuleVisualElement(global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> cells, global::Assets.Core.Any.IPlaceholderOwner placeholderOwner, global::Assets.Core.Manager.LoadManager manager, bool useAlternativePrefab)
        {
            foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell in cells)
            {
                if (cell.Stack != null && cell.Stack.GetDescription() is global::Assets.Core.Models.InventoryModels.InventoryStack.IVisualizablePlaceholderAssignableInventoryStackDescription descr)
                {
                    string prefabName = useAlternativePrefab ? descr.AlternativePrefabName : descr.PrefabName;
                    InstallUpgradeModuleVisualElement(descr.PlaceholderName, prefabName, placeholderOwner, manager);
                }
            }
        }

        // PORTED_RVA: 0x4a55d3c
        public static void InstallUpgradeModuleVisualElement(string placeholderName, string prefabName, global::Assets.Core.Any.IPlaceholderOwner placeholderOwner, global::Assets.Core.Manager.LoadManager manager)
        {
            if (string.IsNullOrEmpty(prefabName))
            {
                return;
            }

            if (placeholderOwner.TryGetGameObject(prefabName, out global::UnityEngine.GameObject existing))
            {
                existing.transform.SetLocalPositionAndRotation(global::UnityEngine.Vector3.zero, global::UnityEngine.Quaternion.identity);
                existing.SetActive(true);
                return;
            }

            if (!string.IsNullOrEmpty(placeholderName))
            {
                global::UnityEngine.GameObject prefab = manager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).Get<global::UnityEngine.GameObject>(prefabName);
                placeholderOwner.Instantiate(placeholderName, prefabName, prefab);
            }
        }
    }
}
