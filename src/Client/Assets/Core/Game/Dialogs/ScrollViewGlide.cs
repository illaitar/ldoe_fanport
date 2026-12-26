// PORTED_CLASS: Assets.Core.Game.Dialogs.ScrollViewGlide
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class ScrollViewGlide
    {
        public const long DurationMs = 300L;
        private const float StartEpsilon = 0.5f;
        private readonly ScrollView _scrollView;
        private readonly VirtualListAxis _axis;
        private IVisualElementScheduledItem _tick;
        private float _from;
        private float _to;
        private float _elapsedMs;

        public IScrollViewGlideHandler Handler { get; set; }
        public bool IsRunning { get; private set; }

        // PORTED_RVA: 0x4d4b720
        public float Target => _to;

        // PORTED_RVA: 0x4d4b5a8
        public ScrollViewGlide(ScrollView scrollView, VirtualListAxis axis)
        {
            _scrollView = scrollView;
            _axis = axis;
            _scrollView.RegisterCallback<PointerDownEvent>(OnPointerDown);
            _scrollView.RegisterCallback<WheelEvent>(OnWheel);
        }

        // PORTED_RVA: 0x4d4b728
        public static float Ease(float progress)
        {
            return progress * progress * (3f - 2f * progress);
        }

        // PORTED_RVA: 0x4d4b740
        public bool TryStart(float target)
        {
            float offset = GetOffset();
            if (float.IsNaN(target) || float.IsInfinity(target) || float.IsNaN(offset) || float.IsInfinity(offset) || Mathf.Abs(offset - target) <= 0.5f)
            {
                return false;
            }

            ScrollViewInertia.Stop(_scrollView);
            _from = offset;
            _to = target;
            _elapsedMs = 0f;
            IsRunning = true;
            if (_tick == null)
            {
                _tick = _scrollView.schedule.Execute(OnTick).Every(0L);
            }
            _tick.Resume();
            return true;
        }

        // PORTED_RVA: 0x4d4bb08
        public void Stop()
        {
            if (IsRunning)
            {
                IsRunning = false;
                _tick?.Pause();
            }
        }

        // PORTED_RVA: 0x4d4bbc0
        private void OnTick(TimerState state)
        {
            if (!IsRunning)
            {
                _tick?.Pause();
                return;
            }

            _elapsedMs += state.deltaTime;
            float num = Mathf.Clamp01(_elapsedMs / 300f);
            SetOffset(Mathf.LerpUnclamped(_from, _to, Ease(num)));
            if (num >= 1f)
            {
                Stop();
                Handler?.OnGlideCompleted();
            }
        }

        // PORTED_RVA: 0x4d4bdcc
        private void OnPointerDown(PointerDownEvent evt)
        {
            CancelByPlayer();
        }

        // PORTED_RVA: 0x4d4be8c
        private void OnWheel(WheelEvent evt)
        {
            CancelByPlayer();
        }

        // PORTED_RVA: 0x4d4bdd0
        private void CancelByPlayer()
        {
            if (IsRunning)
            {
                Stop();
                Handler?.OnGlideCanceled();
            }
        }

        // PORTED_RVA: 0x4d4b9bc
        private float GetOffset()
        {
            Vector2 scrollOffset = _scrollView.scrollOffset;
            return _axis == VirtualListAxis.Horizontal ? scrollOffset.x : scrollOffset.y;
        }

        // PORTED_RVA: 0x4d4bd80
        private void SetOffset(float value)
        {
            Vector2 scrollOffset = _scrollView.scrollOffset;
            _scrollView.scrollOffset = _axis == VirtualListAxis.Horizontal ? new Vector2(value, scrollOffset.y) : new Vector2(scrollOffset.x, value);
        }
    }
}
