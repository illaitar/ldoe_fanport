// PORTED_CLASS: Assets.Core.Game.Dialogs.PatchNoteDialogContoller
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class PatchNoteDialogContoller : ModalDialogController
    {
        public Action OnConfirm;
        public Button GoToHomeButton;
        public CustomText Title;
        public CustomText Text;
        public Image Image;
        [SerializeField]
        private string _devBlogURL;

        // PORTED_RVA: 0x4d2e148
        protected override void OnInit()
        {
            GoToHomeButton.onClick.AddListener(OnDevBlogButtonClick);
        }

        // PORTED_RVA: 0x4d2e1d8
        protected override void OnShow()
        {
            bool param = GetParam("need_to_translate", true);
            string param2 = GetParam<string>("title");
            string param3 = GetParam<string>("description");
            string param4 = GetParam<string>("image");
            bool param5 = GetParam("is_shown_dev_blog_button", false);
            if (param)
            {
                Title.text = LocalizationManager.GetTermTranslation(param2);
                Text.text = LocalizationManager.GetTermTranslation(param3);
            }
            else
            {
                Title.text = param2;
                Text.text = param3;
            }
            SetImage(param4);
            GoToHomeButton.gameObject.SetActive(param5);
        }

        // PORTED_RVA: 0x4d2e42c
        private async void SetImage(string imageId)
        {
            if (!(imageId == string.Empty) && await _manager.LoadManager.CheckSpriteExist(imageId))
            {
                Sprite sprite = _manager.LoadManager.GetSprite(imageId);
                if (sprite != null)
                {
                    Image.sprite = sprite;
                }
            }
        }

        // PORTED_RVA: 0x4d2e4ec
        private void OnDevBlogButtonClick()
        {
            _manager.AnalyticsManager.BlogButton();
            Application.OpenURL(_devBlogURL);
        }

        // PORTED_RVA: 0x4d2e564
        protected override void OnConfirmButtonClick()
        {
            OnConfirm?.Invoke();
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x4d2e598
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x4d2e59c
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4d2e5a0
        public override void Dispose()
        {
            GoToHomeButton.onClick.RemoveListener(OnDevBlogButtonClick);
            OnConfirm = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4d2e648
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d2e6dc
        public PatchNoteDialogContoller()
        {
        }
    }
}
