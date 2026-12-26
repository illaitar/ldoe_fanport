// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenCharacterPlacerController
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public class SwitchScreenCharacterPlacerController
    {
        private CharacterModel _character;
        private GameManager _manager;
        private SingleSyncSwithScreenDescription _description;
        private SingleSyncSwithScreenContainer _container;
        private GameObject _singlePlayerGo;
        private CharacterSwitchScreenContainer _singleCharacterContainer;
        private WeaponContainer _weaponContainer;
        private CharacterGenerationData _viewNew;

        // PORTED_RVA: 0x481ff38
        public WeaponContainer WeaponContainer => _weaponContainer;

        // PORTED_RVA: 0x481ff40
        public CharacterSwitchScreenContainer SingleCharacterContainer => _singleCharacterContainer;

        // PORTED_RVA: 0x481c5d0
        public void Init(GameManager manager, CharacterModel character, SingleSyncSwithScreenDescription description, SingleSyncSwithScreenContainer container)
        {
            _manager = manager;
            _character = character;
            _description = description;
            _container = container;
        }

        // PORTED_RVA: 0x481d684
        public void Dispose()
        {
            if (_singleCharacterContainer != null)
            {
                _singleCharacterContainer.AnimatorListner.Animate -= OnAnimate;
            }
            if (_weaponContainer != null)
            {
                SwitchScreenWeaponHelper.DestroyGeneratedMeshes(new WeaponGenerationView[] { _weaponContainer.WeaponGenerationView });
            }
            Object.Destroy(_singlePlayerGo);
        }

        // PORTED_RVA: 0x481c630
        public void PlaceCharacter(Material defaultMaterial)
        {
            CharacterGender gender = _character.Gender;
            string prefabId = gender == CharacterGender.Male
                ? _description.SingleManPrefabAddressables
                : _description.SingleWomanPrefabAddressables;
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>(prefabId);
            _container.CharacterGenerationController.ReleaseBody(_viewNew, true);
            _singlePlayerGo = Object.Instantiate(prefab, _container.SingleCharacterRoot, false);
            _singlePlayerGo.ChangeLayers(_container.gameObject.layer);
            _singleCharacterContainer = _singlePlayerGo.GetComponent<CharacterSwitchScreenContainer>();
            List<SkinnedMeshRenderer> renderers = new List<SkinnedMeshRenderer>
            {
                _singleCharacterContainer.SkinnedMeshRenderer
            };
            CharacterModelView characterView = new CharacterModelView(_manager.Player.Context, _character);
            _viewNew = new CharacterGenerationData(_manager, characterView, false, false, true);
            _container.CharacterGenerationController.GenerateBody(renderers, _viewNew, true, true, true);
            if (!_character.WeaponCell.IsEmpty())
            {
                _weaponContainer = UpdateWeapon(_singleCharacterContainer, (WeaponInventoryStack)_character.WeaponStack, _container.transform, gender, defaultMaterial);
                UpdatePose(_singleCharacterContainer.Animator, _weaponContainer, gender);
            }
            else
            {
                UpdatePose(_singleCharacterContainer.Animator, null, gender);
            }
            _singleCharacterContainer.AnimatorListner.Animate += OnAnimate;
        }

        // PORTED_RVA: 0x4820dd0
        private void OnAnimate(int layerIndex)
        {
            UpdatePose(_singleCharacterContainer.Animator, _weaponContainer, _character.Gender);
        }

        // PORTED_RVA: 0x482068c
        private WeaponContainer UpdateWeapon(CharacterSwitchScreenContainer characterContainer, WeaponInventoryStack inventoryStack, Transform parentTransform, CharacterGender gender, Material defaultMaterial)
        {
            EquipmentController prefab = SwitchScreenWeaponHelper.GetWeaponPlacerPrefab(_manager.LoadManager, _manager.References, inventoryStack.Id);
            if (prefab == null)
            {
                return null;
            }
            EquipmentController equipmentController = Object.Instantiate(prefab);
            string weaponViewId = _manager.References.Items.Get<WeaponItemDescription>(inventoryStack.Id).WeaponId;
            string materialPath = _manager.References.WeaponViews[weaponViewId].UiMaterialAddressablePath;
            WeaponGenerationData data = new WeaponGenerationData(_manager.Player.Character, inventoryStack, materialPath);
            string genderKey = gender == CharacterGender.Male ? "0" : "1";
            Vector3 placeOffset = _description.GetPlaceOffset(data.WeaponId, genderKey);
            Vector3 rotationOffset = _description.GetRotationOffset(data.WeaponId, genderKey);
            Transform handRoot = equipmentController.WeaponContainer.WeaponHanding == WeaponContainer.EWeaponHanding.Right
                ? characterContainer.RightHandWeaponRootTransform
                : characterContainer.LeftHandWeaponRootTransform;
            equipmentController.CachedTransform.SetParent(handRoot, false);
            equipmentController.CachedTransform.localPosition = placeOffset;
            equipmentController.CachedTransform.localRotation = Quaternion.Euler(rotationOffset);
            SA_Extensions_GameObject.SetLayerRecursively(equipmentController.CachedGo, handRoot.gameObject.layer);
            equipmentController.GetSwitchScreenWeaponDecorator().Decorate(equipmentController, characterContainer);
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.WeaponParts);
            Material material = string.IsNullOrEmpty(data.MaterialId) ? defaultMaterial : loader.Get<Material>(data.MaterialId);
            equipmentController.WeaponContainer.SetMaterial(material);
            WeaponGenerationWeaponAsset weaponAsset = SwitchScreenWeaponHelper.GetWeaponAsset(_manager.LoadManager, data.WeaponId);
            List<WeaponGenerationView> views = new List<WeaponGenerationView>
            {
                equipmentController.WeaponContainer.WeaponGenerationView
            };
            SwitchScreenWeaponHelper.CombineMesh(views, data, weaponAsset, parentTransform);
            return equipmentController.WeaponContainer;
        }

        // PORTED_RVA: 0x4820c60
        private void UpdatePose(Animator animator, WeaponContainer weaponContainer, CharacterGender gender)
        {
            WeaponContainer.WeaponAttackAnimation attackAnimation = weaponContainer
                ? weaponContainer.AttackAnimation
                : WeaponContainer.WeaponAttackAnimation.Fists;
            animator.SetTrigger(SwitchScreenWeaponHelper.GetWeaponAnimationTrigger(attackAnimation));
        }

        // PORTED_RVA: 0x481d17c
        public void SetPropertyBlock(MaterialPropertyBlock propertyBlock)
        {
            if (_singleCharacterContainer != null)
            {
                _singleCharacterContainer.SkinnedMeshRenderer.SetPropertyBlock(propertyBlock);
            }
        }

        // PORTED_RVA: 0x481d9a4
        public SwitchScreenCharacterPlacerController()
        {
        }
    }
}
