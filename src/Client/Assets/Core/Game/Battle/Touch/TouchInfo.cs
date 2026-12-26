// PORTED_CLASS: Assets.Core.Game.Battle.Touch.TouchInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Touch
{
    public class TouchInfo
    {
        private readonly int _fingerId;
        private readonly bool _isMouseSwipe;
        private bool _cachedOverUIState;
        private TouchPhase _phase;

        // PORTED_RVA: 0x4a71ee0
        public bool StartedOverUI
        {
            get => _cachedOverUIState;
        }

        // PORTED_RVA: 0x4a71ee8
        public Vector2 StartPosition { get; private set; }

        // PORTED_RVA: 0x4a71ef8
        public Vector2 LastPosition { get; private set; }

        // PORTED_RVA: 0x4a71f08
        public bool IsSwipe { get; private set; }

        // PORTED_RVA: 0x4a702bc
        public TouchInfo(int fingerId, Vector2 startPosition, bool isMouseSwipe)
        {
            _fingerId = fingerId;
            _isMouseSwipe = isMouseSwipe;
            _cachedOverUIState = CheckOverUI(fingerId);
            StartPosition = startPosition;
            LastPosition = startPosition;
            IsSwipe = false;
        }

        // PORTED_RVA: 0x4a7031c
        public void Reset(Vector2 startPosition)
        {
            StartPosition = startPosition;
            LastPosition = startPosition;
            IsSwipe = false;
            _cachedOverUIState = CheckOverUI(_fingerId);
        }

        // PORTED_RVA: 0x4a704b0
        public bool IsOverUI()
        {
            if (_isMouseSwipe)
            {
                return CheckOverUI(_fingerId);
            }
            return _cachedOverUIState && _phase != TouchPhase.Ended && _phase != TouchPhase.Canceled;
        }

        // PORTED_RVA: 0x4a71f18
        private bool CheckOverUI(int fingerId)
        {
            if (_isMouseSwipe && Input.touchCount == 0)
            {
                return EventSystem.current.IsPointerOverGameObject();
            }
            if (EventSystem.current != null)
            {
                return EventSystem.current.IsPointerOverGameObject(fingerId);
            }
            return false;
        }

        // PORTED_RVA: 0x4a70348
        public void SetLastPosition(Vector2 position)
        {
            LastPosition = position;
        }

        // PORTED_RVA: 0x4a70350
        public void SetSwipe()
        {
            IsSwipe = true;
        }

        // PORTED_RVA: 0x4a7202c
        public void SetPhase(TouchPhase phase)
        {
            _phase = phase;
        }
    }
}
