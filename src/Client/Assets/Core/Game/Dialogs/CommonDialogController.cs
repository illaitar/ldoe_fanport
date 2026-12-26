// PORTED_CLASS: Assets.Core.Game.Dialogs.CommonDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public abstract class CommonDialogController : DialogController, ICancelHandler, IEventSystemHandler
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Button _closeButton;

        protected abstract void CreateControllers();
        protected abstract void Activate();
        protected abstract void Deactivate();

        // PORTED_RVA: 0x4d230e0
        private void OnCloseClick()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4d2314c
        protected override void OnInit()
        {
            _closeButton.onClick.AddListener(OnCloseClick);
            CreateControllers();
        }

        // PORTED_RVA: 0x4d231f0
        protected override void OnShow()
        {
            _root.SetActive(true);
            Activate();
        }

        // PORTED_RVA: 0x4d23228
        protected override void OnHide()
        {
            _root.SetActive(false);
            Deactivate();
        }

        // PORTED_RVA: 0x4d23260
        protected override void OnNativeReturn()
        {
            if (_closeButton.gameObject.activeSelf)
            {
                CloseDialog();
            }
        }

        // PORTED_RVA: 0x4d232a0
        protected override void OnDispose()
        {
            Deactivate();
            _closeButton.onClick.RemoveListener(OnCloseClick);
        }

        // PORTED_RVA: 0x4d23344
        void ICancelHandler.OnCancel(BaseEventData eventData)
        {
            if (_closeButton.gameObject.activeSelf)
            {
                CloseDialog();
            }
        }

        // PORTED_RVA: 0x4d23384
        protected override GameObject GetRoot()
        {
            return _root;
        }

        // PORTED_RVA: 0x4d2338c
        protected CommonDialogController()
        {
        }
    }
}
