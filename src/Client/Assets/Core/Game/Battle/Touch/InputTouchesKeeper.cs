// PORTED_CLASS: Assets.Core.Game.Battle.Touch.InputTouchesKeeper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Touch
{
    public class InputTouchesKeeper
    {
        private readonly Dictionary<int, UnityEngine.Touch> _touches;
        private readonly List<UnityEngine.Touch> _interactableTouches;

        // PORTED_RVA: 0x4a6cb74
        public List<UnityEngine.Touch> GetTouchList(BaseInput input = default)
        {
            _interactableTouches.Clear();
            int touchCount = input != null ? input.touchCount : Input.touchCount;
            for (int i = 0; i < touchCount; i++)
            {
                UnityEngine.Touch touch = input != null ? input.GetTouch(i) : Input.GetTouch(i);
                _interactableTouches.Add(touch);
                if (_touches.Count > 0)
                {
                    _touches.Remove(touch.fingerId);
                }
            }
            if (_touches.Count > 0)
            {
                foreach (var oldTouch in _touches.Values)
                {
                    if (oldTouch.phase != TouchPhase.Ended)
                    {
                        UnityEngine.Touch endedTouch = default;
                        endedTouch.fingerId = oldTouch.fingerId;
                        endedTouch.position = oldTouch.position;
                        endedTouch.deltaPosition = oldTouch.deltaPosition;
                        endedTouch.type = oldTouch.type;
                        endedTouch.phase = TouchPhase.Ended;
                        _interactableTouches.Insert(0, endedTouch);
                    }
                }
            }
            _touches.Clear();
            for (int i = 0; i < _interactableTouches.Count; i++)
            {
                var touch = _interactableTouches[i];
                _touches[touch.fingerId] = touch;
            }
            return _interactableTouches;
        }

        // PORTED_RVA: 0x4a6b820
        public InputTouchesKeeper()
        {
            _touches = new Dictionary<int, UnityEngine.Touch>(10);
            _interactableTouches = new List<UnityEngine.Touch>();
        }
    }
}
