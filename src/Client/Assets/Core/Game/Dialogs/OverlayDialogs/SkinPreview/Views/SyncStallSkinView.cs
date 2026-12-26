// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Views.SyncStallSkinView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Sync.Controllers.Decor.Sub.Stall;
using Assets.Core.Sync.Views;
using Assets.Core.UI.Common.RawImageModel;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Views
{
    public class SyncStallSkinView : SimpleView
    {
        [SerializeField]
        private Transform _skinParent;

        [SerializeField]
        private CustomText _headerLabel;

        [SerializeField]
        private Vector3 _stallRotation;

        [SerializeField]
        public StallPreviewRotatorController Rotator;

        [SerializeField]
        private RawImageModelContainer _modelRenderer;

        // PORTED_RVA: 0x4f30984
        public Transform SkinParent => _skinParent;

        // PORTED_RVA: 0x4f3098c
        public RawImageModelContainer ModelRenderer => _modelRenderer;

        // PORTED_RVA: 0x4f307e4
        public void SetHeader(string text)
        {
            _headerLabel.SetText(text);
        }

        // PORTED_RVA: 0x4f307fc
        public void UpdateRotation()
        {
            _skinParent.localRotation = Quaternion.Euler(_stallRotation);
        }

        // PORTED_RVA: 0x4f30994
        public SyncStallSkinView()
        {
        }
    }
}
