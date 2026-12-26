// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview;
using Assets.Core.Game.Dialogs.Wardrobe;
using Assets.Core.Models.Characters;
using Assets.Core.UI.Common.RawImageModel;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class SkinPreviewDialog : ModalDialogController
    {
        public GameObject ArrowsGo;

        [SerializeField]
        private CharacterSkinPreviewerContainer _characterSkinPreviewerContainer;

        [SerializeField]
        private RawImageModelContainer _characterRenderer;

        private SkinPreviewDialogController _skinPreviewController;

        // PORTED_RVA: 0x4f19aa4
        protected override bool IsInstantShow => DialogAnimation == null;

        // PORTED_RVA: 0x4f19b04
        protected override void OnInit()
        {
            base.OnInit();
            _skinPreviewController = new SkinPreviewDialogController(_manager, SceneController, _characterSkinPreviewerContainer);
        }

        // PORTED_RVA: 0x4f19bb0
        public void Setup(CharacterModel character, string skinId)
        {
            var skin = character.Skins.GetSkin(skinId);
            if (_characterSkinPreviewerContainer.CurrentSkinName != null)
            {
                _characterSkinPreviewerContainer.CurrentSkinName.SetText(
                    LocalizationManager.GetTermTranslation(skin.ViewDescription.NameTerm));
            }

            _skinPreviewController.SetSkin(skin);
            if (!ArrowsGo.activeSelf)
            {
                ArrowsGo.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4f19d68
        protected override void OnShow()
        {
            base.OnShow();
            CachedTransform.SetAsLastSibling();
            _characterSkinPreviewerContainer.Root.SetSafeActive(true);
            _characterRenderer.StartRender(false);
        }

        // PORTED_RVA: 0x4f19dc8
        protected override void OnHide()
        {
            IsFastClose = DialogAnimation == null;
            _characterRenderer.InterruptRender();
            _characterSkinPreviewerContainer.Root.SetSafeActive(false);
            ArrowsGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4f19e7c
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f19e84
        public override void Dispose()
        {
            _skinPreviewController?.Dispose();
            _characterSkinPreviewerContainer = null;
            _skinPreviewController = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4f19ed8
        protected override IAwaiter<(bool, object)> GetResult()
        {
            var result = new Awaiter<(bool, object)>();
            result.Complete((true, null));
            return result;
        }

        // PORTED_RVA: 0x4f19f6c
        public SkinPreviewDialog()
        {
        }
    }
}
