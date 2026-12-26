// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.SyncSkinPreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Controllers;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Views;
using Assets.Core.Sync.GlobalMap.Dialogs;
using Models.Model.Skin;
using Models.Model.SkinGroup;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview
{
    public class SyncSkinPreviewDialog : SyncModalDialogController
    {
        [Space]
        [SerializeField]
        private SyncSkinView _skinView;

        private ISkinGroupDescription _skinGroup;
        private ISkinDescription _skin;
        private SyncSkinPreviewController _skinPreviewController;

        // PORTED_RVA: 0x4f2f6f0
        public void Setup(ISkinGroupDescription skinGroupDescription, ISkinDescription skinDescription)
        {
            _skinGroup = skinGroupDescription;
            _skin = skinDescription;
        }

        // PORTED_RVA: 0x4f2f720
        protected override void CreateControllers()
        {
            _skinPreviewController = new SyncSkinPreviewController(_manager, _skinGroup, _skin, _skinView);
        }

        // PORTED_RVA: 0x4f30180
        protected override void Activate()
        {
            _skinPreviewController.Activate();
        }

        // PORTED_RVA: 0x4f3019c
        protected override void Deactivate()
        {
            _skinPreviewController.Deactivate();
        }

        // PORTED_RVA: 0x4f301b8
        public SyncSkinPreviewDialog()
        {
        }
    }
}
