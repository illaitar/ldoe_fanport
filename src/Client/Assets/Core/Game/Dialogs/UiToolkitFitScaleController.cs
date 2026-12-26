// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitFitScaleController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Common.ReactCore;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class UiToolkitFitScaleController : IController
    {
        private readonly VisualElement _area;
        private readonly VisualElement _target;
        private readonly Vector2 _designSize;
        private readonly bool _fillArea;

        // PORTED_RVA: 0x4d50ce0
        public UiToolkitFitScaleController(VisualElement area, VisualElement target, Vector2 designSize, bool fillArea = false)
        {
            _area = area;
            _target = target;
            _designSize = designSize;
            _fillArea = fillArea;
        }

        // PORTED_RVA: 0x4d50d4c
        public void Activate()
        {
            if (_area != null && _target != null)
            {
                _area.RegisterCallback<GeometryChangedEvent>(OnAreaGeometryChanged);
                Fit();
            }
        }

        // PORTED_RVA: 0x4d51144
        public void Deactivate()
        {
            if (_area != null)
            {
                _area.UnregisterCallback<GeometryChangedEvent>(OnAreaGeometryChanged);
            }
        }

        // PORTED_RVA: 0x4d511f8
        private void OnAreaGeometryChanged(GeometryChangedEvent evt)
        {
            Fit();
        }

        // PORTED_RVA: 0x4d50e04
        private void Fit()
        {
            Rect rect = _area.contentRect;
            if (float.IsNaN(rect.width) || float.IsNaN(rect.height) || rect.width <= 0f || rect.height <= 0f || _designSize.x <= 0f || _designSize.y <= 0f)
            {
                return;
            }

            float scale = Mathf.Min(1f, rect.width / _designSize.x, rect.height / _designSize.y);
            _target.style.scale = new Scale(new Vector3(scale, scale, 1f));
            if (_fillArea)
            {
                _target.style.width = rect.width / scale;
                _target.style.height = rect.height / scale;
            }
        }
    }
}
