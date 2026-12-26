// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.SyncStallSkinPreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Addressable;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Views;
using Assets.Core.Manager;
using Assets.Core.Sync.Controllers.Ui.Skins;
using Assets.Core.Sync.GlobalMap.Dialogs;
using I2.Loc;
using Models.Model.StallDescription;
using Models.Model.StallSkins;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview
{
    public class SyncStallSkinPreviewDialog : SyncModalDialogController
    {
        [Space]
        [SerializeField]
        private SyncStallSkinView _stallSkinView;

        private IStallSkinDescription _skin;
        private StallSkinViewController _skinViewController;

        // PORTED_RVA: 0x4f301c0
        public void Setup(IStallSkinDescription skin)
        {
            _skin = skin;
        }

        // PORTED_RVA: 0x4f301c8
        protected override void CreateControllers()
        {
            var stalls = _manager.SyncGameManager.UserEntityContext.References.Get<IStallDescription>("stalls");
            var stallDescription = stalls["0"];
            var shader = _manager.LoadManager.GetLoader(LoaderType.Other).Get<Shader>("shader_CharacterUI");
            var keywords = new string[0];

            _skinViewController = new StallSkinViewController(
                stallDescription.DefaultSkin,
                _manager.References.SyncStallSkinsViewDescription,
                "prefab_wasteland_market_tray_09",
                _manager.LoadManager,
                _stallSkinView.SkinParent,
                null,
                shader,
                keywords);
        }

        // PORTED_RVA: 0x4f30574
        protected override void Activate()
        {
            _stallSkinView.SetActive(true);
            _skinViewController.SetScale(0.3f);
            _skinViewController.UpdateSkin(_skin);
            _skinViewController.Activate();

            var skinView = _manager.References.SyncStallSkinsViewDescription[_skin.Id];
            _stallSkinView.SetHeader(LocalizationManager.GetTermTranslation(skinView.Name));
            _stallSkinView.UpdateRotation();
            _stallSkinView.Rotator.SetDefaultRotation();

            if (_stallSkinView.ModelRenderer != null)
            {
                _stallSkinView.ModelRenderer.StartRender(false);
            }
        }

        // PORTED_RVA: 0x4f30860
        protected override void Deactivate()
        {
            if (_stallSkinView.ModelRenderer != null)
            {
                _stallSkinView.ModelRenderer.InterruptRender();
            }

            _skinViewController.Deactivate();
            _stallSkinView.SetActive(false);
        }

        // PORTED_RVA: 0x4f30930
        public SyncStallSkinPreviewDialog()
        {
        }
    }
}
