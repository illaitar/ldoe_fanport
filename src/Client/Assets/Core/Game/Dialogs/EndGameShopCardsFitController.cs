// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopCardsFitController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Common.ReactCore;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopCardsFitController : IController
    {
        private readonly NewEndGameShopDialogContainer _view;

        // PORTED_RVA: 0x4d61820
        public EndGameShopCardsFitController(NewEndGameShopDialogContainer view)
        {
            _view = view;
        }

        // PORTED_RVA: 0x4d61850
        public void Activate()
        {
            if (_view.Body == null || _view.Scroll == null)
            {
                return;
            }
            _view.Body.RegisterCallback<GeometryChangedEvent>(OnBodyGeometryChanged);
            Fit();
        }

        // PORTED_RVA: 0x4d61e0c
        public void Deactivate()
        {
            if (_view.Body != null)
            {
                _view.Body.UnregisterCallback<GeometryChangedEvent>(OnBodyGeometryChanged);
            }
        }

        // PORTED_RVA: 0x4d61ed0
        private void OnBodyGeometryChanged(GeometryChangedEvent evt)
        {
            Fit();
        }

        // PORTED_RVA: 0x4d61a8c
        private void Fit()
        {
            Rect layout = _view.Body.layout;
            if (float.IsNaN(layout.height) || layout.height <= 0f)
            {
                return;
            }
            float scale = Mathf.Min(1f, layout.height / EndGameShopViewNames.CardsAreaHeight);
            VisualElement scroll = _view.Scroll;
            if (scroll != null)
            {
                scroll.style.scale = new Scale(new Vector3(scale, scale, 1f));
                scroll.style.top = (layout.height - EndGameShopViewNames.CardsAreaHeight * scale) * 0.5f;
                float rightOffset = _view.Root != null && _view.Root.ClassListContains(EndGameShopViewNames.LongScreenClass)
                    ? EndGameShopViewNames.CardsAreaRightLongScreen
                    : EndGameShopViewNames.CardsAreaRight;
                scroll.style.width = (layout.width - rightOffset) / scale;
            }
        }
    }
}
