// PORTED_CLASS: Assets.Core.Game.Dialogs.Base.DialogLoadControllerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any.Addressable;
using Assets.Core.Extensions;
using Common.ReactCore;
using Common.ReactCoreExtensions.Awaiters;
using Common.ReactCoreExtensions.Controllers;
using Framework.Legacy.Core.Awaiter;
using Common.ReactCoreExtensions.Awaiters.Property;
using Models.Extensions;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Base
{
    public abstract class DialogLoadControllerBase : IController
    {
        private readonly IDialogModel _model;
        private readonly WindowLayerContext _layerContext;
        private readonly BundleLoader _loader;
        private readonly UiToolkitWindowCache _windowCache;
        private readonly AwaitComponent _waiter = new AwaitComponent();
        private readonly ControllersCollection _controllers = new ControllersCollection();
        private UiToolkitWindowContainer _view;
        private Button _closeButton;
        private bool _isActive;

        // PORTED_RVA: 0x4dc7660
        protected DialogLoadControllerBase(
            IDialogModel model,
            WindowLayerContext layerContext,
            BundleLoader loader,
            UiToolkitWindowCache windowCache)
        {
            _model = model;
            _layerContext = layerContext;
            _loader = loader;
            _windowCache = windowCache;
        }

        // PORTED_RVA: 0x4dc77cc
        public virtual async void Activate()
        {
            _isActive = true;
            if (!_windowCache.TryTake(_model.DialogDescription.Id, out _view))
            {
                IAwaiter<VisualTreeAsset> treeAwaiter = _loader.GetAsync<VisualTreeAsset>(_model.DialogDescription.UxmlAddress);
                StyleSheet[] styleSheets = await LoadStyleSheets(_model.DialogDescription.UssAddresses);
                VisualTreeAsset visualTreeAsset = await treeAwaiter;
                if (!_isActive)
                {
                    ReleaseAssets();
                    return;
                }

                _view = CreateView(visualTreeAsset, styleSheets);
            }

            BindCloseButton();
            MountView();
            _model.IsLoaded.Value = true;
            _controllers.Create(CreateControllers(_view));
            _controllers.Activate();
            await _waiter.WaitForFalse(_model.IsHidden);
            _controllers.Deactivate();
            _controllers.Clear();
        }

        // PORTED_RVA: 0x4dc788c
        public virtual void Deactivate()
        {
            _isActive = false;
            if (_view == null)
            {
                return;
            }

            _controllers.Deactivate();
            _controllers.Clear();
            _waiter.Dispose();
            UnbindCloseButton();
            _view.RemoveFromHierarchy();
            KeepOrReleaseView();
            _view = null;
        }

        // PORTED_RVA: 0x4dcbe6c
        private IEnumerable<IController> CreateControllers(UiToolkitWindowContainer view)
        {
            yield return CreateDialogController((DialogModel)_model, view);
        }

        // PORTED_RVA: 0x4dc7e68
        protected virtual IController CreateDialogController(DialogModel model, UiToolkitWindowContainer view)
        {
            throw new Exception(string.Format("Controller for model {0}, view {1} not registered", model.GetType(), view.GetType()));
        }

        // PORTED_RVA: 0x4dcbf3c
        private async IAwaiter<StyleSheet[]> LoadStyleSheets(IReadOnlyList<string> addresses)
        {
            return await addresses.Select(GetStyleSheet).ToArray().WhenAll();
        }

        // PORTED_RVA: 0x4dcc020
        private IAwaiter<StyleSheet> GetStyleSheet(string address)
        {
            if (_loader.TryGetLoaded(address, out StyleSheet styleSheet))
            {
                return CompletedAwaiter.Of(styleSheet);
            }

            return _loader.GetAsync<StyleSheet>(address);
        }

        // PORTED_RVA: 0x4dcc0e0
        private UiToolkitWindowContainer CreateView(VisualTreeAsset visualTreeAsset, StyleSheet[] styleSheets)
        {
            UiToolkitWindowContainer container = visualTreeAsset.CloneTree().Q<UiToolkitWindowContainer>();
            container.RemoveFromHierarchy();
            container.Build(visualTreeAsset, styleSheets);
            StretchToLayer(container);
            return container;
        }

        // PORTED_RVA: 0x4dcbd7c
        private void KeepOrReleaseView()
        {
            if (_windowCache.IsCached(_model.DialogDescription.Id))
            {
                _windowCache.Put(_model.DialogDescription.Id, _view);
                return;
            }

            _loader.ReleaseAsset(_model.DialogDescription.UxmlAddress, true);
        }

        // PORTED_RVA: 0x4dcc4c4
        private void ReleaseAssets()
        {
            _loader.ReleaseAsset(_model.DialogDescription.UxmlAddress);
        }

        // PORTED_RVA: 0x4dcc1b0
        private static void StretchToLayer(VisualElement view)
        {
            view.style.position = Position.Absolute;
            view.style.left = 0f;
            view.style.right = 0f;
            view.style.top = 0f;
            view.style.bottom = 0f;
        }

        // PORTED_RVA: 0x4dcc588
        private void BindCloseButton()
        {
            string closeButtonName = _model.DialogDescription.CloseButtonName;
            if (string.IsNullOrEmpty(closeButtonName))
            {
                return;
            }

            _closeButton = _view.Q<Button>(closeButtonName);
            _closeButton.clicked += _model.Close;
        }

        // PORTED_RVA: 0x4dcbc6c
        private void UnbindCloseButton()
        {
            if (_closeButton == null)
            {
                return;
            }

            _closeButton.clicked -= _model.Close;
            _closeButton = null;
        }

        // PORTED_RVA: 0x4dcc760
        private void MountView()
        {
            if (_layerContext.TryAcquireUiToolkitRoot(_model.DialogDescription.UiLayer, out _, out VisualElement root))
            {
                root.Add(_view);
            }
        }
    }
}
