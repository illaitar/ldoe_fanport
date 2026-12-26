// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Dialogs;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public class UiToolkitDialogController : DialogController, IUiToolkitWindow, IWindowVisualStateController
    {
        [SerializeField]
        private string _dialogId;
        [SerializeField]
        private VisualTreeAsset _visualTreeAsset;
        [SerializeField]
        private StyleSheet[] _styleSheets;
        [SerializeField]
        private string _closeButtonName = "close-button";
        private VisualElement _view;
        private Button _closeButton;
        private bool _isVisualSuspended;

        // PORTED_RVA: 0x4d502c4
        public override string DialogId => _dialogId;

        // PORTED_RVA: 0x4d502cc
        public VisualElement RootView => _view;

        // PORTED_RVA: 0x4d502d4
        protected override void OnInit()
        {
            _view = CreateUiToolkitView();
            BindCloseButton();
            OnUiToolkitViewCreated(_view);
        }

        // PORTED_RVA: 0x4d50450
        protected override void OnShow()
        {
            _isVisualSuspended = false;
            TryMountView(true);
        }

        // PORTED_RVA: 0x4d5050c
        protected override void OnHide()
        {
            _isVisualSuspended = false;
            DetachView();
            OnUiToolkitHiding();
        }

        // PORTED_RVA: 0x4d50558
        public void SuspendVisual()
        {
            if (IsShow && !_isVisualSuspended)
            {
                _isVisualSuspended = true;
                DetachView();
            }
        }

        // PORTED_RVA: 0x4d50588
        public void ResumeVisual()
        {
            if (IsShow && _isVisualSuspended)
            {
                _isVisualSuspended = false;
                TryMountView(false);
            }
        }

        // PORTED_RVA: 0x4d5045c
        private bool TryMountView(bool notifyShown)
        {
            if (DialogDescription.UiTechnology != WindowUiTechnology.UiToolkit)
            {
                return false;
            }

            if (_view == null)
            {
                return false;
            }

            if (_view.parent == null)
            {
                if (!DialogsController.TryAcquireUiToolkitRoot(DialogDescription, out _, out VisualElement root))
                {
                    return false;
                }

                root.Add(_view);
            }

            if (notifyShown)
            {
                OnUiToolkitShown();
            }

            return true;
        }

        // PORTED_RVA: 0x4d505a8
        protected override GameObject GetRoot()
        {
            return gameObject;
        }

        // PORTED_RVA: 0x4d505b0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4d505b8
        protected override void OnDispose()
        {
            if (_closeButton != null)
            {
                _closeButton.clicked -= CloseDialog;
            }

            if (_view != null)
            {
                _view.RemoveFromHierarchy();
            }

            OnUiToolkitDisposed();
        }

        // PORTED_RVA: 0x4d50660
        protected virtual VisualElement CreateUiToolkitView()
        {
            VisualElement root = new VisualElement();
            if (_visualTreeAsset != null)
            {
                _visualTreeAsset.CloneTree(root);
            }

            if (_styleSheets != null)
            {
                for (int i = 0; i < _styleSheets.Length; i++)
                {
                    if (_styleSheets[i] != null)
                    {
                        root.styleSheets.Add(_styleSheets[i]);
                    }
                }
            }

            return root;
        }

        // PORTED_RVA: 0x4d50784
        protected virtual void OnUiToolkitViewCreated(VisualElement view)
        {
        }

        // PORTED_RVA: 0x4d50788
        protected virtual void OnUiToolkitShown()
        {
        }

        // PORTED_RVA: 0x4d5078c
        protected virtual void OnUiToolkitHiding()
        {
        }

        // PORTED_RVA: 0x4d50790
        protected virtual void OnUiToolkitDisposed()
        {
        }

        // PORTED_RVA: 0x4d50340
        private void BindCloseButton()
        {
            if (_closeButton != null)
            {
                _closeButton.clicked -= CloseDialog;
                _closeButton = null;
            }

            if (_view != null && !string.IsNullOrEmpty(_closeButtonName))
            {
                _closeButton = _view.Q<Button>(_closeButtonName);
                if (_closeButton != null)
                {
                    _closeButton.clicked += CloseDialog;
                }
            }
        }

        // PORTED_RVA: 0x4d50544
        private void DetachView()
        {
            if (_view != null && _view.parent != null)
            {
                _view.parent.Remove(_view);
            }
        }

        // PORTED_RVA: 0x4d50794
        public UiToolkitDialogController()
        {
        }
    }
}
