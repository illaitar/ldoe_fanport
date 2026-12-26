// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.FurniturePreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Dialogs.Wardrobe;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.UI.Common.RawImageModel;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class FurniturePreviewDialog : ModalDialogController
    {
        [Space]
        [SerializeField]
        private GameObject _arrowsGo;

        [Space]
        [SerializeField]
        private FurniturePreviewerContainer _furniturePreviewerContainer;

        [SerializeField]
        private RawImageModelContainer _furnitureRenderer;

        private FurniturePreviewerController _furniturePreviewer;

        // PORTED_RVA: 0x4f104cc
        protected override void OnInit()
        {
            base.OnInit();
            _furniturePreviewer = new FurniturePreviewerController(_manager, _furniturePreviewerContainer);
        }

        // PORTED_RVA: 0x4f10550
        public void Setup(string stackId)
        {
            FurniturePreviewViewDescription preview = _manager.References.InventoryStackViews[stackId].Preview;
            _furniturePreviewerContainer.HeaderText.SetText(LocalizationManager.GetTermTranslation(preview.PreviewName, true));
            _furniturePreviewer.Init(preview);
            _arrowsGo.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4f1066c
        protected override void OnShow()
        {
            base.OnShow();
            CachedTransform.SetAsLastSibling();
            _furniturePreviewerContainer.Root.SetSafeActive(true);
            _furnitureRenderer.StartRender(true);
        }

        // PORTED_RVA: 0x4f106cc
        protected override void OnHide()
        {
            _furnitureRenderer.InterruptRender();
            _furniturePreviewerContainer.Root.SetSafeActive(false);
            _arrowsGo.SetSafeActive(false);
            _furniturePreviewer.Dispose();
        }

        // PORTED_RVA: 0x4f10730
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f10738
        public override void Dispose()
        {
            _furniturePreviewer.Dispose();
            base.Dispose();
        }

        // PORTED_RVA: 0x4f10764
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }
    }
}
