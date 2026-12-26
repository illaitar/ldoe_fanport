// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopCurrencyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Assets.Core.UI.Common.ResourceView.ResourceProviders;
using Common.ReactCore;
using Extensions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopCurrencyController : IController
    {
        private const int CapStateCount = 2;
        private readonly GameManager _manager;
        private readonly string _currencyId;
        private readonly VisualElement _clickArea;
        private readonly Label _count;
        private readonly VisualElement _capStateHost;
        private readonly IResourceProviderController _resource;
        private readonly LimitedResource _limitedResource;
        private readonly LimitedResourceViewFormatter _formatter = new LimitedResourceViewFormatter();

        // PORTED_RVA: 0x4d62474
        public EndGameShopCurrencyController(GameManager manager, string currencyId, VisualElement clickArea, Label count, VisualElement capStateHost = null)
        {
            _manager = manager;
            _currencyId = currencyId;
            _clickArea = clickArea;
            _count = count;
            _capStateHost = capStateHost;
            _resource = manager.Player.Resources.Get<IResource>(currencyId).AsResourceProvider();
            _limitedResource = _resource.GetInnerResource<LimitedResource>();
        }

        // PORTED_RVA: 0x4d626d4
        public void Activate()
        {
            _resource.AmountChanged += OnAmountChanged;
            _resource.Activate();
            if (_clickArea != null)
            {
                _clickArea.RegisterCallback<PointerDownEvent>(OnPointerDown);
                _clickArea.RegisterCallback<PointerUpEvent>(OnPointerUp);
                _clickArea.RegisterCallback<PointerLeaveEvent>(OnPointerLeave);
            }
            Draw();
        }

        // PORTED_RVA: 0x4d62a88
        public void Deactivate()
        {
            _resource.AmountChanged -= OnAmountChanged;
            _resource.Deactivate();
            if (_clickArea != null)
            {
                _clickArea.UnregisterCallback<PointerDownEvent>(OnPointerDown);
                _clickArea.UnregisterCallback<PointerUpEvent>(OnPointerUp);
                _clickArea.UnregisterCallback<PointerLeaveEvent>(OnPointerLeave);
            }
        }

        // PORTED_RVA: 0x4d62d5c
        private void OnAmountChanged(IResourceProviderController resource, double oldValue, double newValue)
        {
            Draw();
        }

        // PORTED_RVA: 0x4d629a0
        private void Draw()
        {
            UiToolkitViewUtils.SetText(_count, _formatter.GetAmount(_resource));
            if (_capStateHost != null)
            {
                int state = _limitedResource != null && _limitedResource.GetAmount() >= _limitedResource.Maximum ? 1 : 0;
                UiToolkitViewUtils.SetStateClass(_capStateHost, EndGameShopViewNames.CurrencyCapClassPrefix, state, CapStateCount);
            }
        }

        // PORTED_RVA: 0x4d62d60
        private void OnPointerDown(PointerDownEvent evt)
        {
            _manager.AnalyticsManager.CustomTrack(true, true, "endgame_shop", "endgame_shop_currency_click", string.Empty);
            _manager.ModelView.TooltipModelView.ShowResourceTooltip(_currencyId, Vector3.zero, Vector3.zero);
        }

        // PORTED_RVA: 0x4d62ec4
        private void OnPointerUp(PointerUpEvent evt)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4d62ef0
        private void OnPointerLeave(PointerLeaveEvent evt)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
