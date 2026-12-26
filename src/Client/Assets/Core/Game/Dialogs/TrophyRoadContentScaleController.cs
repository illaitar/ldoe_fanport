// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadContentScaleController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Common.ReactCore;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadContentScaleController : IController
    {
        private const float DesignHeight = 552f;
        private const float DesignWidth = 1234f;

        private readonly TrophyRoadDialogModel _model;
        private readonly VisualElement _band;
        private readonly VisualElement _viewport;
        private float _scale;
        private float _width;
        private float _height;

        // PORTED_RVA: 0x4da840c
        public TrophyRoadContentScaleController(TrophyRoadDialogModel model, VisualElement band, VisualElement viewport)
        {
            _scale = 1f;
            _width = float.NaN;
            _height = float.NaN;
            _model = model;
            _band = band;
            _viewport = viewport;
        }

        // PORTED_RVA: 0x4da8480
        public void Activate()
        {
            _band.RegisterCallback<GeometryChangedEvent>(OnBandGeometryChanged);
            Apply(_band.layout);
        }

        // PORTED_RVA: 0x4da899c
        public void Deactivate()
        {
            _band.UnregisterCallback<GeometryChangedEvent>(OnBandGeometryChanged);
        }

        // PORTED_RVA: 0x4da8a44
        private void OnBandGeometryChanged(GeometryChangedEvent geometryEvent)
        {
            Apply(geometryEvent.newRect);
        }

        // PORTED_RVA: 0x4da8540
        private void Apply(Rect band)
        {
            if (!float.IsFinite(band.width) || !float.IsFinite(band.height) || band.width <= 0f || band.height <= 0f)
            {
                return;
            }

            float scale = Mathf.Min(1f, band.height / DesignHeight, band.width / DesignWidth);
            float width = band.width / scale;
            float height = band.height / scale;

            if (Mathf.Approximately(scale, _scale) && Mathf.Approximately(width, _width) && Mathf.Approximately(height, _height))
            {
                return;
            }

            _scale = scale;
            _width = width;
            _height = height;

            _viewport.style.width = width;
            _viewport.style.height = height;
            _viewport.style.scale = new Scale(new Vector2(scale, scale));
            _model.ContentWidth.Value = width;
        }
    }
}
