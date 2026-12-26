// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SingleSyncSwitchScreenController
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Sync;
using Assets.Core.Models.Sync.Appearance;
using Assets.Core.Sync.Controllers.Battle.Entities.Components.Appearance;
using Assets.Core.Sync.Controllers.Weapons;
using Assets.Core.Sync.Views.Battle.Entities;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Ecs.Resource;
using LdoeClient.Controllers;
using LdoeClient.Models;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Inventories;
using Models.Unit;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public class SingleSyncSwitchScreenController : LoadingScreenController
    {
        [SerializeField]
        private SingleSyncSwithScreenContainer Container;
        [SerializeField]
        private string _weaponMaterialAddressablePath = "Assets/Content/Models/Equipment/Weapons/Mats/Weapons_UI.mat";
        private readonly SwitchScreenCharacterPlacerController _switchScreenCharacterPlacerController = new SwitchScreenCharacterPlacerController();
        private static readonly int ColorHash;
        private const float CharactersSize = 550f;
        private SingleSyncSwithScreenDescription _description;
        private GameObject _syncPlayerGo;
        private InventoryDialogAppearanceController _syncAppearanceController;
        private Coroutine _transitionCoroutine;
        private CharacterSwitchScreenContainer _syncCharacterContainer;
        private UIPlayerCharacterView _syncCharacterView;
        private GameObject _syncWeapon;
        private List<Renderer> _syncWeaponMeshRenderers = new List<Renderer>();
        private List<Renderer> _singleWeaponMeshRenderers = new List<Renderer>();
        private readonly BundleLoader _loader = new BundleLoader(string.Empty);
        private Material _weaponMaterial;
        private RenderTexture _charactersTexture;
        private Coroutine _renderCoroutine;

        // PORTED_RVA: 0x481ae7c
        public override float WaitSceneLoadTime => _description.AnimationTime + 0.5f + _description.WaitAnimationTime;

        // PORTED_RVA: 0x481aea0
        private bool ConnectedToSync => Manager.Player.Character.States["is_sync"].Activated;

        // PORTED_RVA: 0x481aff4
        private SwitchScreenView SwitchView => (SwitchScreenView)View;

        // PORTED_RVA: 0x481b050
        protected override async void OnShow()
        {
            base.OnShow();
            _weaponMaterial = _loader.Get<Material>(_weaponMaterialAddressablePath);
            _description = new SingleSyncSwithScreenDescription(Manager.References.ContentViews["single_sync_switch_screen"].ParamsNode);
            DrawSinglePlayerStats();
            DrawSyncPlayerStats();
            Container.CharacterGenerationController.Init(Manager, false);
            Container.WeaponGenerationController.Init(Manager);
            DrawSingleLocation();
            DrawSyncLocation();
            PlaceSingleCharacter();
            await PlaceSyncCharacter();
            StartTransitionAnimation();
            _renderCoroutine = StartCoroutine(RenderCharacters());
        }

        // PORTED_RVA: 0x481b0f8
        public override void Hide()
        {
            base.Hide();
            if (_transitionCoroutine != null)
            {
                StopCoroutine(_transitionCoroutine);
                _transitionCoroutine = null;
            }
            DisposeCharacters();
            StopRenderCharacters();
            _loader.ReleaseAll();
        }

        // PORTED_RVA: 0x481b160
        private void DisposeCharacters()
        {
            DisposeSyncCharacter();
            DisposeSingleCharacter();
            WeaponGenerationCacheUtility.ClearAll();
            Container.WeaponGenerationController.Dispose();
        }

        // PORTED_RVA: 0x481b51c
        private void DrawSinglePlayerStats()
        {
            IResource energyResource = Manager.SyncGameManager.Models.UserModel.Resources["energy"];
            SwitchView.SingleParams.Init(Manager.Player, energyResource);
        }

        // PORTED_RVA: 0x481b7d0
        private void DrawSyncPlayerStats()
        {
            ISyncModels models = Manager.SyncGameManager.Models;
            SwitchView.SyncParams.Init(models.PlayerScreenValue);
            IResource syncEnergyResource = models.UserModel.Resources["sync_energy"];
            SwitchView.SyncParams.ShowEnergy(syncEnergyResource);
        }

        // PORTED_RVA: 0x481bb10
        private void DrawSingleLocation()
        {
            SingleLocationStats stats = new SingleLocationStats(Manager);
            SwitchView.SingleLocation.SetStats(stats);
        }

        // PORTED_RVA: 0x481bc34
        private void DrawSyncLocation()
        {
            SyncLocationStats stats = new SyncLocationStats(Manager);
            SwitchView.SyncLocation.SetStats(stats);
        }

        // PORTED_RVA: 0x481c570
        private void PlaceSingleCharacter()
        {
            _switchScreenCharacterPlacerController.Init(Manager, Manager.Player.Character, _description, Container);
            _switchScreenCharacterPlacerController.PlaceCharacter(_weaponMaterial);
        }

        // PORTED_RVA: 0x481cb50
        private async IAwaiter<Unit> PlaceSyncCharacter()
        {
            IUserModel userModel = Manager.SyncGameManager.Models.UserModel;
            IAppearanceModel appearanceModel = userModel.AppearanceModel;
            SyncSkinSchemeViewDescription skinScheme = Manager.References.SyncSkinSchemeViewDescriptions[appearanceModel.SelectedSkinScheme.Id];
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>(skinScheme.UIPrefabAddressables);
            _syncPlayerGo = Instantiate(prefab, Container.SyncCharacterRoot, false);
            _syncPlayerGo.ChangeLayers(Container.gameObject.layer);
            _syncCharacterView = _syncPlayerGo.GetComponent<UIPlayerCharacterView>();
            _syncCharacterView.name = string.Empty;
            SyncCharacterViewDescription battleCharacterDesc = Manager.References.SyncCharacterViewDescriptions["battle_character"];
            _syncCharacterView.Init(Manager, battleCharacterDesc, skinScheme.Gender, 1f, true);
            _syncCharacterView.BodyComponent.HandItemsComponent.SetWeaponGeneration(Container.WeaponGenerationController);
            IInventoryModel equipInventory = userModel.GetInventory("equip");
            _syncAppearanceController = new InventoryDialogAppearanceController(
                equipInventory,
                appearanceModel,
                userModel.SelectedSkinsModel,
                Manager.References,
                _syncCharacterView.SkinMeshRendererComponent,
                Container.CharacterGenerationController);
            _syncAppearanceController.Activate();
            ISlotModel handSlot = equipInventory.GetSlot("hands");
            await UpdateSyncWeapon(handSlot);
            _syncCharacterView.BodyComponent.PlayWeaponPose();
            _syncCharacterContainer = _syncPlayerGo.GetComponent<CharacterSwitchScreenContainer>();
            return Unit.unit;
        }

        // PORTED_RVA: 0x481cc18
        private async IAwaiter<Unit> UpdateSyncWeapon(ISlotModel handSlot)
        {
            if (handSlot.IsEmpty())
            {
                return Unit.unit;
            }
            SyncInventoryItemViewDescription itemView = Manager.References.SyncInventoryItemViewDescriptions[handSlot.ItemDescription.Id];
            SyncHandItemController prefab = SwitchScreenWeaponHelper.GetSyncWeaponPlacerPrefab(Manager.LoadManager, Manager.References, itemView.Id);
            SyncHandItemController handItemController = Instantiate(prefab);
            _syncWeapon = handItemController.CachedGo;
            handItemController.Init(Manager.CacheManager);
            handItemController.name = string.Empty;
            _syncCharacterView.BodyComponent.StopAttack();
            await _syncCharacterView.BodyComponent.SetWeapon(handItemController, itemView.PoolKey, itemView.Modules, false, true);
            handItemController.UpdateLayers(Container.gameObject.layer);
            _syncWeaponMeshRenderers = handItemController.WeaponContainer.WeaponGenerationView.MeshRenderers;
            foreach (Renderer renderer in _syncWeaponMeshRenderers)
            {
                renderer.material = _weaponMaterial;
            }
            return Unit.unit;
        }

        // PORTED_RVA: 0x481cd00
        private void StartTransitionAnimation()
        {
            _transitionCoroutine = StartCoroutine(TransitionAnimation());
        }

        // PORTED_RVA: 0x481cd30
        private IEnumerator TransitionAnimation()
        {
            bool connectToSync = ConnectedToSync;
            MaterialPropertyBlock singleMaterialPropertyBlock = new MaterialPropertyBlock();
            MaterialPropertyBlock syncMaterialPropertyBlock = new MaterialPropertyBlock();
            GetCharacterPropertyBlockByTime(0f, connectToSync, ref singleMaterialPropertyBlock, ref syncMaterialPropertyBlock);
            SetCharacterPropertyBlock(singleMaterialPropertyBlock, syncMaterialPropertyBlock);
            yield return new WaitForSeconds(_description.WaitAnimationTime);
            float time = 0f;
            while (time < _description.AnimationTime)
            {
                yield return null;
                time += Time.deltaTime;
                GetCharacterPropertyBlockByTime(time, connectToSync, ref singleMaterialPropertyBlock, ref syncMaterialPropertyBlock);
                SetCharacterPropertyBlock(singleMaterialPropertyBlock, syncMaterialPropertyBlock);
                ChangeBlockerAlpha(time, connectToSync);
            }
        }

        // PORTED_RVA: 0x481cdc4
        private void GetCharacterPropertyBlockByTime(float time, bool connectToSync, ref MaterialPropertyBlock singleMaterialPropertyBlock, ref MaterialPropertyBlock syncMaterialPropertyBlock)
        {
            float t = Mathf.Clamp01(time / _description.AnimationTime);
            Color toColor = Color.Lerp(_description.AnimationColor, Color.white, t);
            Color fromColor = Color.Lerp(Color.white, _description.AnimationColor, t);
            if (connectToSync)
            {
                singleMaterialPropertyBlock.SetColor(ColorHash, fromColor);
                syncMaterialPropertyBlock.SetColor(ColorHash, toColor);
            }
            else
            {
                singleMaterialPropertyBlock.SetColor(ColorHash, toColor);
                syncMaterialPropertyBlock.SetColor(ColorHash, fromColor);
            }
        }

        // PORTED_RVA: 0x481cf40
        private void SetCharacterPropertyBlock(MaterialPropertyBlock singleMaterialPropertyBlock, MaterialPropertyBlock syncMaterialPropertyBlock)
        {
            _switchScreenCharacterPlacerController.SetPropertyBlock(singleMaterialPropertyBlock);
            _syncCharacterContainer.SkinnedMeshRenderer.SetPropertyBlock(syncMaterialPropertyBlock);
            foreach (Renderer renderer in _singleWeaponMeshRenderers)
            {
                renderer.SetPropertyBlock(singleMaterialPropertyBlock);
            }
            foreach (Renderer renderer in _syncWeaponMeshRenderers)
            {
                renderer.SetPropertyBlock(syncMaterialPropertyBlock);
            }
        }

        // PORTED_RVA: 0x481d21c
        private void ChangeBlockerAlpha(float time, bool connectToSync)
        {
            float maxAlpha = _description.AnimationBlockerAlpha;
            float t = Mathf.Clamp01(time / _description.AnimationTime);
            float fadeIn = Mathf.Lerp(0f, maxAlpha, t);
            float fadeOut = Mathf.Lerp(maxAlpha, 0f, t);
            SwitchView.SingleBlocker.style.opacity = connectToSync ? fadeIn : fadeOut;
            SwitchView.SyncBlocker.style.opacity = connectToSync ? fadeOut : fadeIn;
        }

        // PORTED_RVA: 0x481d544
        private IEnumerator RenderCharacters()
        {
            int size = Mathf.Max(1, (int)Math.Round(Screen.height / SwitchView.panel.visualTree.layout.height * CharactersSize));
            _charactersTexture = new RenderTexture(size, size, 24, RenderTextureFormat.Default);
            _charactersTexture.name = "SwitchScreen.Characters";
            Container.CharactersCamera.targetTexture = _charactersTexture;
            SwitchView.Characters.style.backgroundImage = Background.FromRenderTexture(_charactersTexture);
            Container.CharactersCamera.gameObject.SetActive(true);
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            Container.CharactersCamera.gameObject.SetActive(false);
            _renderCoroutine = null;
        }

        // PORTED_RVA: 0x481b194
        private void StopRenderCharacters()
        {
            if (_renderCoroutine != null)
            {
                StopCoroutine(_renderCoroutine);
                _renderCoroutine = null;
            }
            Container.CharactersCamera.gameObject.SetActive(false);
            Container.CharactersCamera.targetTexture = null;
            SwitchView.Characters.style.backgroundImage = StyleKeyword.None;
            if (_charactersTexture != null)
            {
                _charactersTexture.Release();
                UnityEngine.Object.Destroy(_charactersTexture);
                _charactersTexture = null;
            }
        }

        // PORTED_RVA: 0x481b384
        private void DisposeSyncCharacter()
        {
            if (_syncAppearanceController != null)
            {
                _syncAppearanceController.Deactivate();
                _syncAppearanceController.Dispose();
                _syncAppearanceController = null;
            }
            _syncCharacterView.Clear();
            Destroy(_syncPlayerGo);
            _syncPlayerGo = null;
            Destroy(_syncWeapon);
            _syncWeapon = null;
            _syncWeaponMeshRenderers.Clear();
        }

        // PORTED_RVA: 0x481b4a0
        private void DisposeSingleCharacter()
        {
            _switchScreenCharacterPlacerController.Dispose();
            _singleWeaponMeshRenderers.Clear();
        }

        // PORTED_RVA: 0x481d83c
        public SingleSyncSwitchScreenController()
        {
        }

        // PORTED_RVA: 0x481d9ac
        static SingleSyncSwitchScreenController()
        {
            ColorHash = Shader.PropertyToID("_Color");
        }
    }
}
