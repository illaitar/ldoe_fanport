// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Views.SyncSkinView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Sync.Views;
using Assets.Core.UI.Common.RawImageModel;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Views
{
    public class SyncSkinView : SimpleView
    {
        [SerializeField]
        private Transform _characterParent;

        [SerializeField]
        private HeroRotation _heroRotation;

        [SerializeField]
        private CustomText _headerLabel;

        [SerializeField]
        private RawImageModelContainer _modelRenderer;

        // PORTED_RVA: 0x4f3096c
        public Transform CharacterParent => _characterParent;

        // PORTED_RVA: 0x4f30974
        public RawImageModelContainer ModelRenderer => _modelRenderer;

        // PORTED_RVA: 0x4f30938
        public void SetRotation(Vector3 targetRotation)
        {
            _heroRotation.TargetRotation = targetRotation;
        }

        // PORTED_RVA: 0x4f30954
        public void SetHeader(string text)
        {
            _headerLabel.SetText(text);
        }

        // PORTED_RVA: 0x4f3097c
        public SyncSkinView()
        {
        }
    }
}
