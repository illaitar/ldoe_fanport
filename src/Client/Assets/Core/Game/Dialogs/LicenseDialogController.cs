// PORTED_CLASS: Assets.Core.Game.Dialogs.LicenseDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class LicenseDialogController : ModalDialogController
    {
        public Action OnConfirm;
        [Space]
        public Button GoToButton;
        public ScrollRect Scroll;
        [Space]
        public CustomText Text;
        private string _licenseURL;

        // PORTED_RVA: 0x4d2c034
        protected override void OnInit()
        {
            IDictionary<string, object> node = _manager.BaseRawData.GetNode("license").GetNode(Platform.CurrentName);
            Text.text = LocalizationManager.GetTermTranslation(node.GetString("text", string.Empty));
            _licenseURL = node.GetString("url", string.Empty);
            GoToButton.onClick.AddListener(OnGoToClick);
        }

        // PORTED_RVA: 0x4d2c234
        private void OnGoToClick()
        {
            Application.OpenURL(_licenseURL);
        }

        // PORTED_RVA: 0x4d2c290
        protected override void OnConfirmButtonClick()
        {
            OnConfirm?.Invoke();
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x4d2c2c4
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x4d2c2c8
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4d2c2cc
        public override void Dispose()
        {
            OnConfirm = null;
            GoToButton.onClick.RemoveListener(OnGoToClick);
            base.Dispose();
        }

        // PORTED_RVA: 0x4d2c378
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d2c40c
        public LicenseDialogController()
        {
        }
    }
}
