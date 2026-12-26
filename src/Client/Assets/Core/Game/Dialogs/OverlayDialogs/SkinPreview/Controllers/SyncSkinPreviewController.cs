// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Controllers.SyncSkinPreviewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SkinProviders;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Views;
using Assets.Core.Manager;
using Assets.Core.Models.Sync.Skins;
using Assets.Core.Sync.Views;
using Assets.Core.Sync.Views.Battle.Entities;
using Assets.Core.Sync.Views.Wardrobe;
using I2.Loc;
using LdoeClient.Controllers;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Inventories;
using LdoeClient.Models.Skins;
using Models.Model.Skin;
using Models.Model.SkinGroup;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Controllers
{
    public class SyncSkinPreviewController : Controller
    {
        private readonly GameManager _manager;
        private readonly IMainSceneController _sceneController;
        private readonly ISkinGroupDescription _skinGroup;
        private readonly ISkinDescription _skin;
        private readonly SyncSkinView _view;
        private readonly ISchemeProvider _schemeProvider;
        private readonly CustomSkinProvider _skinProvider;
        private readonly SkinnedEquipBodyPartProvider _inventoryProvider;
        private readonly IGenerationDataProvider _provider;
        private UIPlayerCharacterView _characterView;
        private CharacterGenerationData _cachedView;

        // PORTED_RVA: 0x4f2f7a8
        public SyncSkinPreviewController(GameManager manager, ISkinGroupDescription skinGroup, ISkinDescription skin, SyncSkinView view)
        {
            _manager = manager;
            _skinGroup = skinGroup;
            _skin = skin;
            _view = view;
            _sceneController = manager.GameSceneManager.CurrentScene.SceneController;

            var syncModels = manager.SyncGameManager.Models;
            var isNaked = new RefWrapper<bool>
            {
                Value = GetNaked()
            };

            IAppearanceModel appearance;
            ISelectedSkinsModel selectedSkins;
            IInventoryModel equip;
            if (!syncModels.BattleModel.InBattle)
            {
                var userModel = syncModels.UserModel;
                appearance = userModel.AppearanceModel;
                selectedSkins = userModel.SelectedSkinsModel;
                equip = userModel.Inventories.GetInventory("equip");
            }
            else
            {
                var player = syncModels.EntitiesModel.PlayerContainer.Server<IPlayerEntityModel>();
                appearance = player.AppearanceModel;
                selectedSkins = player.SelectedSkinsModel;
                equip = player.Inventories.GetInventory("equip");
            }

            _schemeProvider = new AppearanceSchemeProvider(appearance);
            _skinProvider = new CustomSkinProvider(appearance, selectedSkins, _schemeProvider);
            _inventoryProvider = new SkinnedEquipBodyPartProvider(isNaked, equip, manager.References, _schemeProvider);
            _provider = new SyncGenerationDataProvider(_schemeProvider, _skinProvider, _inventoryProvider, manager.References);
        }

        // PORTED_RVA: 0x4f3596c
        private void UpdatePreview()
        {
            _characterView = InstantiateCharacter();
            SetSkin(_characterView);
            RotateCharacter();
        }

        // PORTED_RVA: 0x4f359ac
        private UIPlayerCharacterView InstantiateCharacter()
        {
            return new SyncPlayerCharacterGenerator(_manager).GenerateUI(_schemeProvider.Scheme.Id, _view.CharacterParent);
        }

        // PORTED_RVA: 0x4f35b10
        private void SetSkin(UIPlayerCharacterView characterView)
        {
            var skinView = _manager.References.SyncCharacterSkinGroupViewDescriptions[_skinGroup.Id].GetSkin(_skin.Id);
            _skinProvider.SetSkin(_skinGroup, _skin);
            _inventoryProvider.SetSkin(_skinGroup, _skin);
            _cachedView = _provider.Build();
            _cachedView.SetCacheVariant(5);
            _view.SetHeader(LocalizationManager.GetTermTranslation(skinView.Name));
            _sceneController.CharacterGeneration.GenerateBody(characterView.SkinMeshRendererComponent.MeshRenderer, _cachedView, true);
        }

        // PORTED_RVA: 0x4f35878
        private bool GetNaked()
        {
            return _manager.References.SyncCharacterSkinGroupViewDescriptions[_skinGroup.Id].PreviewStyle == PreviewStyle.Naked;
        }

        // PORTED_RVA: 0x4f35e94
        private void RotateCharacter()
        {
            var groupsData = new SyncGroupsViewData(_manager.References.Dialogs["sync_wardrobe_dialog"].Params);
            _view.SetRotation(groupsData[_skinGroup.Id].CharacterRotation);
        }

        // PORTED_RVA: 0x4f35ff4
        public override void Activate()
        {
            _view.SetActive(true);
            UpdatePreview();
            if (_view.ModelRenderer != null)
            {
                _view.ModelRenderer.StartRender(false);
            }
        }

        // PORTED_RVA: 0x4f360b0
        public override void Deactivate()
        {
            if (_view.ModelRenderer != null)
            {
                _view.ModelRenderer.InterruptRender();
            }

            if (_characterView != null)
            {
                _characterView.Dispose();
                _characterView = null;
            }

            if (_cachedView.Clothes != null)
            {
                _sceneController.CharacterGeneration.ReleaseBody(_cachedView, false);
            }

            _cachedView = default;
            _view.SetActive(false);
        }
    }
}
