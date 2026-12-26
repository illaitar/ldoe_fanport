// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.BunkerInfoController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog
{
    public class BunkerInfoController : ControllerBase
    {
        [SerializeField]
        private GameObject _toolTipRoot;
        [SerializeField]
        private Button _toolTipButton;
        [SerializeField]
        private GameObject _backGroundGO;
        [SerializeField]
        private Button _backGroundButton;
        [SerializeField]
        private CustomText _description;
        private string _term;

        // PORTED_RVA: 0x52f2608
        public void Init(string term)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _term = term;
            _backGroundGO.SetSafeActive(false);
            Attach();
        }

        // PORTED_RVA: 0x52f2744
        private void OnToolTipButtonClicked()
        {
            _toolTipRoot.SetSafeActive(true);
            _backGroundGO.SetSafeActive(true);
            _description.text = LocalizationManager.GetTermTranslation(_term, true);
        }

        // PORTED_RVA: 0x52f27fc
        private void OnBackGroundButtonClicked()
        {
            _toolTipRoot.SetSafeActive(false);
            _backGroundGO.SetSafeActive(false);
        }

        // PORTED_RVA: 0x52f265c
        private void Attach()
        {
            _toolTipButton.onClick.AddListener(OnToolTipButtonClicked);
            _backGroundButton.onClick.AddListener(OnBackGroundButtonClicked);
        }

        // PORTED_RVA: 0x52f2828
        private void Detach()
        {
            _toolTipButton.onClick.RemoveListener(OnToolTipButtonClicked);
            _backGroundButton.onClick.RemoveListener(OnBackGroundButtonClicked);
        }

        // PORTED_RVA: 0x52f2910
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            Detach();
        }

        // PORTED_RVA: 0x52f2938
        public BunkerInfoController()
        {
        }
    }
}
