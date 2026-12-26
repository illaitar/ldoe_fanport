// PORTED_CLASS: Assets.Core.Game.UI.MiniChatFitController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Core.Sync.Views.Chat;
using UnityEngine;

namespace Assets.Core.Game.UI
{
    public class MiniChatFitController : IDisposable
    {
        private const float Margin = 16f;
        private const float MinWidth = 120f;
        private readonly RectTransform _panel;
        private readonly RectTransform _buttonsPanel;
        private readonly RectTransformChangeNotifier _buttonsNotifier;
        private readonly RectTransformChangeNotifier _panelNotifier;
        private bool _scheduled;

        // PORTED_RVA: 0x47fcef0
        public MiniChatFitController(MiniChatView view, RectTransform buttonsPanel)
        {
            _panel = view != null ? view.Panel : null;
            _buttonsPanel = buttonsPanel;
            if (_panel == null || _buttonsPanel == null)
            {
                return;
            }

            _buttonsNotifier = GetNotifier(_buttonsPanel);
            _panelNotifier = GetNotifier(_panel);
            _buttonsNotifier.Changed += Schedule;
            _panelNotifier.Changed += Schedule;
            Schedule();
        }

        // PORTED_RVA: 0x47fd0c8
        private static RectTransformChangeNotifier GetNotifier(RectTransform target)
        {
            RectTransformChangeNotifier notifier = target.GetComponent<RectTransformChangeNotifier>();
            if (notifier != null)
            {
                return notifier;
            }

            return target.gameObject.AddComponent<RectTransformChangeNotifier>();
        }

        // PORTED_RVA: 0x47fd230
        private void Schedule()
        {
            if (_scheduled)
            {
                return;
            }

            _scheduled = true;
            Canvas.preWillRenderCanvases += Apply;
        }

        // PORTED_RVA: 0x47fd2c4
        private void Apply()
        {
            Canvas.preWillRenderCanvases -= Apply;
            _scheduled = false;
            if (_panel == null || _buttonsPanel == null)
            {
                return;
            }

            RectTransform parent = (RectTransform)_panel.parent;
            Vector3 worldPoint = _buttonsPanel.TransformPoint(new Vector3(_buttonsPanel.rect.xMin, 0f, 0f));
            float buttonsLeftX = parent.InverseTransformPoint(worldPoint).x;
            float minRightX = parent.rect.xMin + _panel.offsetMin.x + MinWidth;
            float targetRightX = Mathf.Max(buttonsLeftX - Margin, minRightX);
            float targetOffsetMaxX = targetRightX - parent.rect.xMax;
            Vector2 offsetMax = _panel.offsetMax;
            if (Mathf.Abs(targetOffsetMaxX - offsetMax.x) < 0.5f)
            {
                return;
            }

            _panel.offsetMax = new Vector2(targetOffsetMaxX, offsetMax.y);
        }

        // PORTED_RVA: 0x47fd510
        public void Dispose()
        {
            if (_buttonsNotifier != null)
            {
                _buttonsNotifier.Changed -= Schedule;
            }

            if (_panelNotifier != null)
            {
                _panelNotifier.Changed -= Schedule;
            }

            if (_scheduled)
            {
                Canvas.preWillRenderCanvases -= Apply;
                _scheduled = false;
            }
        }
    }
}
