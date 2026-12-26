// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.PreviewHelper
using System;
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SkinProviders;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Characters.Skins.Descriptions.View;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Weapon.Views;
using Assets.Core.Sync;
using Client.Models.References;
using Client.UI.Common.Preview.RewardPreviewViewDescription;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Inventories;
using LdoeClient.Models.Skins;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public static class PreviewHelper
    {
        // PORTED_RVA: 0x48239dc
        public static IRewardPreviewDescription GetWeapon3dPreviewDescription(string stackId)
        {
            Dictionary<string, object> node = new Dictionary<string, object>
            {
                { "stack", stackId }
            };
            return new WeaponRewardPreviewViewDescription(node);
        }

        // PORTED_RVA: 0x4823ac0
        public static IRewardPreviewDescription Get3dPreviewDescription(References references, string stackId)
        {
            if (!references.InventoryStacks.TryGetValue(stackId, out InventoryStackDescription stackDescription))
            {
                return new EmptyRewardPreviewViewDescription(EmptyRaw<object>.Default);
            }
            if (stackDescription.Tags.Contains("furniture_preview"))
            {
                Dictionary<string, object> node = new Dictionary<string, object>
                {
                    { "stack", stackId }
                };
                InventoryStackView stackView = references.InventoryStackViews[stackId];
                if (!string.IsNullOrEmpty(stackView.Preview.Workbench))
                {
                    node.Add("workbench", stackView.Preview.Workbench);
                }
                else if (references.FurnitureViews.TryGetValue(stackId, out StructureView structureView) &&
                         references.BuilderFurnitures.TryGetValue(structureView.BaseStucture, out IFurnitureBuildingDescription furnitureDescription) &&
                         furnitureDescription is WorkbenchFurnitureBuildingDescription workbenchDescription)
                {
                    node.Add("workbench", workbenchDescription.WorkbenchId);
                }
                return new FurnitureRewardPreviewViewDescription(node);
            }
            if (stackDescription.Tags.Contains("dog_equipment_preview"))
            {
                Dictionary<string, object> node = new Dictionary<string, object>
                {
                    { "stack", stackId }
                };
                return new DogEquipmentRewardPreviewViewDescription(node);
            }
            if (stackDescription is ChildPetInventoryStackDescription)
            {
                Dictionary<string, object> node = new Dictionary<string, object>
                {
                    { "stack", stackId }
                };
                return new PuppyRewardPreviewViewDescription(node);
            }
            if (stackDescription is PetBoxInventoryStackDescription petBox)
            {
                Dictionary<string, object> node = new Dictionary<string, object>
                {
                    { "stack", petBox.Stack }
                };
                return new PuppyRewardPreviewViewDescription(node);
            }
            return new EmptyRewardPreviewViewDescription(EmptyRaw.Default);
        }

        // PORTED_RVA: 0x4824074
        public static async IAwaiter<ValueTuple<EquipmentController, Vector3, Quaternion, Transform>> GetWeaponPreview(GameManager manager, WeaponInventoryStack weaponStack, WeaponView referencesWeaponView, Transform previewRoot)
        {
            WeaponGenerationController weaponGeneration = manager.GameSceneManager.CurrentScene.SceneController.WeaponGeneration;
            EquipmentController controller = manager.CacheManager.Take<EquipmentController>(CacheType.Object, referencesWeaponView.PoolId);
            controller.InitCachedObject(GameManager.Instance);
            List<KeyValuePair<WeaponGenerationView, bool>> views = new List<KeyValuePair<WeaponGenerationView, bool>>
            {
                new KeyValuePair<WeaponGenerationView, bool>(controller.WeaponContainer.WeaponGenerationView, true)
            };
            Vector3 localPosition = controller.WeaponContainer.Transform.localPosition;
            Quaternion localRotation = controller.WeaponContainer.Transform.localRotation;
            Transform parent = controller.WeaponContainer.Transform.parent;
            WeaponGenerationData data = new WeaponGenerationData(weaponStack, referencesWeaponView.UiMaterialAddressablePath);
            await weaponGeneration.GenerateWeaponAsync(views, data, false);
            controller.WeaponContainer.Transform.SetParent(previewRoot, false);
            int layer = previewRoot.gameObject.layer;
            foreach (GameObject go in controller.WeaponContainer.ChangeLayerObjects)
            {
                go.layer = layer;
            }
            return new ValueTuple<EquipmentController, Vector3, Quaternion, Transform>(controller, localPosition, localRotation, parent);
        }

        // PORTED_RVA: 0x4824194
        public static ValueTuple<CharacterContainer, CharacterGenerationData, int, string> GetCharacterPreview(GameManager manager, IMainSceneController sceneController, Transform rootGameObject, CharacterSkin skin, bool isBackPackOnly = false)
        {
            bool isSync = manager.Player.Character.States["is_sync"].Activated;
            IGenerationDataProvider dataProvider = GetGenerationDataProvider(manager, sceneController, isSync);
            (CharacterContainer characterContainer, string prefabId) = GetCharacterUi(manager, dataProvider, rootGameObject);
            CharacterGenerationData skinData = GetSkinData(manager, characterContainer, skin, dataProvider, isBackPackOnly);
            return new ValueTuple<CharacterContainer, CharacterGenerationData, int, string>(characterContainer, skinData, dataProvider.Gender, prefabId);
        }

        // PORTED_RVA: 0x4824444
        private static IGenerationDataProvider GetGenerationDataProvider(GameManager manager, IMainSceneController sceneController, bool isSync)
        {
            if (!isSync)
            {
                return new SingleGenerationDataProvider(manager.Player.Character, manager.References);
            }
            IAppearanceModel appearance;
            ISelectedSkinsModel selectedSkins;
            IInventoryModel equip;
            if (sceneController is SyncController)
            {
                IPlayerEntityModel playerEntity = manager.SyncGameManager.Models.EntitiesModel.PlayerContainer.Server<IPlayerEntityModel>();
                appearance = playerEntity.AppearanceModel;
                selectedSkins = playerEntity.SelectedSkinsModel;
                equip = playerEntity.Inventories.GetInventory("equip");
            }
            else
            {
                var userModel = manager.SyncGameManager.Models.UserModel;
                appearance = userModel.AppearanceModel;
                selectedSkins = userModel.SelectedSkinsModel;
                equip = userModel.Inventories.GetInventory("equip");
            }
            AppearanceSchemeProvider schemeProvider = new AppearanceSchemeProvider(appearance);
            CharacterSkinProvider skinProvider = new CharacterSkinProvider(appearance, selectedSkins, schemeProvider);
            RefWrapper<bool> isNaked = new RefWrapper<bool>();
            EquipBodyPartProvider inventoryProvider = new EquipBodyPartProvider(isNaked, equip, manager.References);
            return new SyncGenerationDataProvider(schemeProvider, skinProvider, inventoryProvider, manager.References);
        }

        // PORTED_RVA: 0x4824bd0
        private static ValueTuple<CharacterContainer, string> GetCharacterUi(GameManager manager, IGenerationDataProvider dataProvider, Transform rootGameObject)
        {
            string prefabId = GetCharacterUiPrefabId(dataProvider);
            GameObject prefab = manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>(prefabId);
            GameObject go = UnityEngine.Object.Instantiate(prefab, rootGameObject, false);
            go.transform.localPosition = new Vector3(0.06f, 0f, 0f);
            go.transform.localScale = Vector3.one;
            go.ChangeLayers(rootGameObject.gameObject.layer);
            return new ValueTuple<CharacterContainer, string>(go.GetComponent<CharacterContainer>(), prefabId);
        }

        // PORTED_RVA: 0x4824db4
        private static CharacterGenerationData GetSkinData(GameManager manager, CharacterContainer characterContainer, CharacterSkin skin, IGenerationDataProvider dataProvider, bool isBackPackOnly)
        {
            ICharacterSkinViewDescription viewDescription = skin.ViewDescription;
            CharacterGenerationData data;
            if (viewDescription.SkinCategory == SkinCategories.BACKPACK)
            {
                data = GetBackpackGenerationData(dataProvider, viewDescription);
                if (isBackPackOnly)
                {
                    data = new CharacterGenerationData(data.Gender, -1, -1, -1, -1, -1, -1, -1, -1, -1, data.Clothes[5], true);
                }
                CreateCustomPreviewObject(manager, skin.ViewDescription, characterContainer.AnimatorController.CustomBackpackTransform);
            }
            else if (viewDescription.SkinCategory == SkinCategories.PANTS)
            {
                data = GetLegsGenerationData(dataProvider, viewDescription);
            }
            else
            {
                data = GetSuitGenerationData(dataProvider, viewDescription);
            }
            data.SetCacheVariant(13);
            return data;
        }

        // PORTED_RVA: 0x4825064
        public static IEnumerable<ValueTuple<LoaderType, string>> GetCharacterPreviewAssets(GameManager manager, IMainSceneController sceneController, CharacterSkin skin)
        {
            bool isSync = manager.Player.Character.States["is_sync"].Activated;
            IGenerationDataProvider dataProvider = GetGenerationDataProvider(manager, sceneController, isSync);
            yield return new ValueTuple<LoaderType, string>(LoaderType.Character, GetCharacterUiPrefabId(dataProvider));
            ICharacterSkinViewDescription viewDescription = skin.ViewDescription;
            if (viewDescription.SkinCategory == SkinCategories.BACKPACK && !viewDescription.CustomSkinPreviewSettings.IsEmpty)
            {
                yield return new ValueTuple<LoaderType, string>(LoaderType.Other, viewDescription.CustomSkinPreviewSettings.PrefabId);
            }
        }

        // PORTED_RVA: 0x4825148
        private static CharacterGenerationData GetBackpackGenerationData(IGenerationDataProvider data, ICharacterSkinViewDescription skinView)
        {
            int gender = data.Gender;
            int backpack = skinView.GetBodyPartPreview(gender, BodyPartTypes.BACKPACK, data.Backpack.PartIndex, true);
            return new CharacterGenerationData(
                gender,
                data.SkinColor,
                data.HaircutColor,
                data.Haircut,
                data.Beard,
                -1,
                -1,
                data.Chest.PartIndex,
                data.Legs.PartIndex,
                0,
                backpack,
                true);
        }

        // PORTED_RVA: 0x48255d8
        private static void CreateCustomPreviewObject(GameManager manager, ICharacterSkinViewDescription skinView, Transform parentTransform)
        {
            if (skinView.CustomSkinPreviewSettings.IsEmpty)
            {
                return;
            }
            string prefabId = skinView.CustomSkinPreviewSettings.PrefabId;
            BundleLoader loader = manager.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>(prefabId);
            GameObject instance = UnityEngine.Object.Instantiate(prefab, parentTransform);
            instance.ChangeLayers(parentTransform.gameObject.layer);
            loader.ReleaseAsset(prefabId, false);
            Transform transform = instance.transform;
            transform.localPosition += skinView.CustomSkinPreviewSettings.PositionOffset;
            instance.transform.localRotation = Quaternion.Euler(skinView.CustomSkinPreviewSettings.RotationOffset);
        }

        // PORTED_RVA: 0x4825ad4
        private static CharacterGenerationData GetLegsGenerationData(IGenerationDataProvider data, ICharacterSkinViewDescription skinView)
        {
            int gender = data.Gender;
            int chest = skinView.GetBodyPartPreview(gender, BodyPartTypes.CHEST, 0, true);
            int legs = skinView.GetBodyPartPreview(gender, BodyPartTypes.LEGS, 0, true);
            return new CharacterGenerationData(
                gender,
                data.SkinColor,
                data.HaircutColor,
                data.Haircut,
                data.Beard,
                -1,
                -1,
                chest,
                legs,
                0,
                -1,
                true);
        }

        // PORTED_RVA: 0x4825eac
        private static CharacterGenerationData GetSuitGenerationData(IGenerationDataProvider data, ICharacterSkinViewDescription skinView)
        {
            int gender = data.Gender;
            int legs = skinView.GetBodyPartPreview(gender, BodyPartTypes.LEGS, 0, true);
            int chest = skinView.GetBodyPartPreview(gender, BodyPartTypes.CHEST, 0, true);
            int head = skinView.GetBodyPartPreview(gender, BodyPartTypes.HEAD, -1, true);
            int mask = skinView.GetBodyPartPreview(gender, BodyPartTypes.MASK, -1, true);
            int boots = skinView.GetBodyPartPreview(gender, BodyPartTypes.BOOTS, 0, true);
            return new CharacterGenerationData(
                gender,
                data.SkinColor,
                data.HaircutColor,
                data.Haircut,
                data.Beard,
                head,
                mask,
                chest,
                legs,
                boots,
                -1,
                true);
        }

        // PORTED_RVA: 0x4826400
        private static string GetCharacterUiPrefabId(IGenerationDataProvider dataProvider)
        {
            return dataProvider.Gender == 0 ? "prefab_character_man_ui" : "prefab_character_woman_ui";
        }

        // PORTED_RVA: 0x679dea0
        public static T GetTransportPreview<T>(GameManager manager, TransportModel model, PaintPatternView patternView, Transform rootGameObject)
        {
            GameObject prefab = manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(patternView.PreviewPrefabAddressables);
            GameObject instance = UnityEngine.Object.Instantiate(prefab, rootGameObject, false);
            instance.SetLayerRecursive(rootGameObject.gameObject.layer);
            return instance.GetComponent<T>();
        }
    }
}
