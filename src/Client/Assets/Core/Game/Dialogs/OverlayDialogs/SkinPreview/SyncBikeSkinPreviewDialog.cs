// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.SyncBikeSkinPreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Sync.Controllers.Ui.BikeSkins;
using Assets.Core.Sync.GlobalMap.Dialogs;
using Assets.Core.Sync.Views.Ui.Skins;
using I2.Loc;
using Models.Model.Skin;
using Models.Model.SkinGroup;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview
{
    public class SyncBikeSkinPreviewDialog : SyncModalDialogController
    {
        [SerializeField]
        private SyncBikePreviewView _view;

        [SerializeField]
        private CustomText _headerLabel;

        private ISkinGroupDescription _skinGroup;
        private ISkinDescription _skin;
        private BikeSkinViewController _bikeSkinViewController;

        // PORTED_RVA: 0x4f2f244
        public void Setup(ISkinGroupDescription skinGroup, ISkinDescription skin)
        {
            _skinGroup = skinGroup;
            _skin = skin;
        }

        // PORTED_RVA: 0x4f2f274
        protected override void CreateControllers()
        {
            var groupView = _manager.References.SyncCharacterSkinGroupViewDescriptions[_skinGroup.Id];
            _bikeSkinViewController = new BikeSkinViewController(
                _manager.LoadManager,
                groupView,
                _manager.References.TransportViews,
                _view.PreviewParent,
                _view.StartRotation,
                _view.Rotator,
                _manager.ModelView.CameraModelView,
                _view.Scale,
                _view.ModelRenderer);
        }

        // PORTED_RVA: 0x4f2f438
        protected override void Activate()
        {
            _view.SetActive(true);
            _bikeSkinViewController.UpdateSkin(_skin.Id);
            _bikeSkinViewController.Activate();

            var groupView = _manager.References.SyncCharacterSkinGroupViewDescriptions[_skinGroup.Id];
            var skinView = groupView.GetSkin(_skin.Id);
            _headerLabel.SetText(LocalizationManager.GetTermTranslation(skinView.Name));
        }

        // PORTED_RVA: 0x4f2f6b0
        protected override void Deactivate()
        {
            _bikeSkinViewController.Deactivate();
            _view.SetActive(false);
        }

        // PORTED_RVA: 0x4f2f6e8
        public SyncBikeSkinPreviewDialog()
        {
        }
    }
}
