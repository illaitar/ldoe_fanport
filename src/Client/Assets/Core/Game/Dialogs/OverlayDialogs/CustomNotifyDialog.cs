// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.CustomNotifyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class CustomNotifyDialog : global::Assets.Core.Game.Dialogs.OverlayDialogs.OkNotifyDialog
    {
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText Caption;
        public global::TMPro.CustomText Description;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image Image;
        public global::UnityEngine.RectTransform ImageTransform;
        private global::Assets.Core.Models.Content.ContentView _view;

        // PORTED_RVA: 0x4f0e1a0
        public virtual void Setup(string viewId)
        {
            _view = _manager.References.ContentViews[viewId];
            InitContent();
            BackgroundButton.interactable = global::Extensions.RawNodeExtension.GetBool(_view.ParamsNode, "interactable_background", true);
        }

        // PORTED_RVA: 0x4f0e270
        private void InitContent()
        {
            Caption.text = global::I2.Loc.LocalizationManager.GetTermTranslation(_view.Name, true, 0, true, false, null, null, true);
            Description.text = global::I2.Loc.LocalizationManager.GetTermTranslation(_view.Description, true, 0, true, false, null, null, true);
            SetImage();
        }

        // PORTED_RVA: 0x4f0e364
        private void SetImage()
        {
            Image.sprite = _manager.LoadManager.GetSprite(_view.Sprite);
            if (global::Extensions.RawNodeExtension.GetBool(_view.ParamsNode, "change_image_size", true))
            {
                Image.SetNativeSize();
                ImageTransform.localScale = global::Extensions.RawNodeExtension.GetVector3(_view.ParamsNode, "image_scale", global::UnityEngine.Vector3.one);
            }
        }

        // PORTED_RVA: 0x4f0e4a0
        public void SetupDescription(params object[] args)
        {
            Description.text = string.Format(global::I2.Loc.LocalizationManager.GetTermTranslation(_view.Description, true, 0, true, false, null, null, true), args);
        }

        // PORTED_RVA: 0x4f0e554
        public CustomNotifyDialog()
        {
        }
    }
}
