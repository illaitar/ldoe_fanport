// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TransportSkinPreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.ChopperMods;
using Assets.Core.Models.Transport;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class TransportSkinPreviewDialog : ModalDialogController
    {
        [Space]
        public GameObject ArrowsGo;

        [Space]
        public CustomText Caption;
        public ModelPreviewController ModelPreview;

        // PORTED_RVA: 0x4f1c024
        public void Setup(string paintId, string caption)
        {
            Caption.text = LocalizationManager.GetTermTranslation(caption);
            var pattern = _manager.Player.Transport.TransportPatterns.GetPattern(paintId);
            var transport = _manager.Player.Transport.Get<TransportModel>(pattern.TransportId);
            ModelPreview.Init(_manager, transport);
            ModelPreview.SetPaint(paintId, false);
            ModelPreview.SetPreviewScale(paintId);
            if (!ArrowsGo.activeSelf)
            {
                ArrowsGo.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4f1c1a8
        protected override void OnShow()
        {
            base.OnShow();
            CachedTransform.SetAsLastSibling();
        }

        // PORTED_RVA: 0x4f1c1d8
        protected override void OnHide()
        {
            ArrowsGo.SetSafeActive(false);
            ModelPreview.Dispose();
        }

        // PORTED_RVA: 0x4f1c218
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f1c220
        public override void Dispose()
        {
            ModelPreview.Dispose();
            base.Dispose();
        }

        // PORTED_RVA: 0x4f1c250
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f1c2e4
        public TransportSkinPreviewDialog()
        {
        }
    }
}
