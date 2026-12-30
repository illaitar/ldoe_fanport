// PORTED_CLASS: Assets.Core.Game.Battle.Touch.TouchController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Touch
{
    public class TouchController
    {
        private static readonly List<UnityEngine.Touch> _emulatedTouches;
        private static TouchState _toucheState;
        private static readonly int _mouseFingerId;
        private readonly TouchInfo _defaultTouch;
        private readonly Dictionary<int, TouchInfo> _touchInfos;
        private readonly InputTouchesKeeper _inputTouchesKeeper;
        private readonly float _swipeMinimalDistance;
        private readonly bool _distanceFromHeight;

        // PORTED_RVA: 0x4a6dbe8
        public static event Action<TouchControllerPinch> OnPinchProceed;

        // PORTED_RVA: 0x4a6ddc8
        public static event Action<TouchControllerPinch> OnPinchStart;

        // PORTED_RVA: 0x4a6dfb0
        public static event Action<TouchControllerPinch> OnPinchEnd;

        // PORTED_RVA: 0x4a6e198
        public static event Action<TouchControllerGesture> OnSwipeStart;

        // PORTED_RVA: 0x4a6e380
        public static event Action<TouchControllerGesture> OnSwipe;

        // PORTED_RVA: 0x4a6e568
        public static event Action<TouchControllerGesture> OnSwipeEnd;

        // PORTED_RVA: 0x4a6e750
        public static event Action<TouchControllerGesture> OnSimpleTap;

        // PORTED_RVA: 0x4a6e938
        public static TouchController Instance { get; }

        // PORTED_RVA: 0x4a6e990
        public static void Reset()
        {
            OnPinchProceed = _ => { };
            OnPinchStart = _ => { };
            OnPinchEnd = _ => { };
            OnSwipeStart = _ => { };
            OnSwipe = _ => { };
            OnSwipeEnd = _ => { };
            OnSimpleTap = _ => { };
        }

        // PORTED_RVA: 0x4a6ee9c
        public void Update()
        {
            _toucheState = UpdateTouchState(_toucheState);
            foreach (var touch in _toucheState.AllTouches)
            {
                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        SetStartPosition(touch.fingerId, touch.position);
                        break;
                    case TouchPhase.Moved:
                        if (IsSwipe(touch))
                        {
                            SwipeCallback(touch);
                        }
                        else if (GetDeltaFromStart(touch).magnitude > _swipeMinimalDistance)
                        {
                            SetSwipe(touch);
                            SwipeStartCallback(touch);
                        }
                        break;
                    case TouchPhase.Stationary:
                        if (IsSwipe(touch))
                        {
                            SwipeCallback(touch);
                        }
                        break;
                    case TouchPhase.Ended:
                        if (IsSwipe(touch))
                        {
                            SwipeEndCallback(touch);
                        }
                        else
                        {
                            SimpleTapCallback(touch);
                        }
                        break;
                }
                SetLastPosition(touch);
                SetPhase(touch.fingerId, touch.phase);
            }

            if ((!_toucheState.MouseTouched && _toucheState.AllTouches.Count == 2) ||
                (_toucheState.MouseTouched && _toucheState.AllTouches.Count == 3))
            {
                if (_toucheState.PinchEnded)
                {
                    var pinch = new TouchControllerPinch(
                        _toucheState.AllTouches[0].fingerId,
                        _toucheState.AllTouches[1].fingerId,
                        _toucheState.AllTouches[0].position,
                        _toucheState.AllTouches[1].position);
                    _toucheState.SetNewPinch(pinch);
                    CallPinchStart(_toucheState.Pinch);
                }
                else
                {
                    if (_toucheState.AllTouches.Count == 3 &&
                        _toucheState.AllTouches[0].position == _toucheState.AllTouches[1].position)
                    {
                        _toucheState.UpdatePinch(_toucheState.AllTouches[0].position, _toucheState.AllTouches[2].position);
                    }
                    else
                    {
                        _toucheState.UpdatePinch(_toucheState.AllTouches[0].position, _toucheState.AllTouches[1].position);
                    }
                    CallPinchProceed(_toucheState.Pinch);
                }
            }
            else if (!_toucheState.PinchEnded)
            {
                _toucheState.EndPinch();
                CallPinchEnd(_toucheState.Pinch);
            }
        }

        // PORTED_RVA: 0x4a70204
        private ValueTuple<TouchInfo, bool> GetTouchInfo(int touchId)
        {
            bool notFound = !_touchInfos.TryGetValue(touchId, out var info);
            return (notFound ? _defaultTouch : info, notFound);
        }

        // PORTED_RVA: 0x4a6f9cc
        private void SetStartPosition(int fingerId, Vector2 position)
        {
            if (GetTouchInfo(fingerId).Item2)
            {
                _touchInfos.Add(fingerId, new TouchInfo(fingerId, position, _mouseFingerId == fingerId));
            }
            else
            {
                GetTouchInfo(fingerId).Item1.Reset(position);
            }
        }

        // PORTED_RVA: 0x4a6fea4
        private void SetPhase(int fingerId, TouchPhase phase)
        {
            GetTouchInfo(fingerId).Item1.SetPhase(phase);
        }

        // PORTED_RVA: 0x4a6fe54
        private void SetLastPosition(UnityEngine.Touch touch)
        {
            GetTouchInfo(touch.fingerId).Item1.SetLastPosition(touch.position);
        }

        // PORTED_RVA: 0x4a6fb9c
        private void SetSwipe(UnityEngine.Touch touch)
        {
            GetTouchInfo(touch.fingerId).Item1.SetSwipe();
        }

        // PORTED_RVA: 0x4a6fb00
        private bool IsSwipe(UnityEngine.Touch touch)
        {
            return GetTouchInfo(touch.fingerId).Item1.IsSwipe;
        }

        // PORTED_RVA: 0x4a7035c
        private bool IsAnySwipeOverUI()
        {
            foreach (var info in _touchInfos.Values)
            {
                if (info.IsOverUI())
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4a704e4
        private bool IsOverUI(int fingerId)
        {
            return GetTouchInfo(fingerId).Item1.IsOverUI();
        }

        // PORTED_RVA: 0x4a6fb34
        private Vector2 GetDeltaFromStart(UnityEngine.Touch touch)
        {
            return VectorNormalized(touch.position - GetTouchInfo(touch.fingerId).Item1.StartPosition);
        }

        // PORTED_RVA: 0x4a7053c
        public static bool IsFingerOverUIElement(int fingerId)
        {
            return Instance.IsOverUI(fingerId);
        }

        // PORTED_RVA: 0x4a705d4
        public static bool IsAnyFingerOverUIElement()
        {
            return Instance.IsAnySwipeOverUI();
        }

        // PORTED_RVA: 0x4a6fbd4
        private void SwipeStartCallback(UnityEngine.Touch touch)
        {
            CallSwipeStart(GenerateGesture(touch));
        }

        // PORTED_RVA: 0x4a6fc74
        private void SwipeCallback(UnityEngine.Touch touch)
        {
            CallSwipe(GenerateGesture(touch));
        }

        // PORTED_RVA: 0x4a6fd14
        private void SwipeEndCallback(UnityEngine.Touch touch)
        {
            CallSwipeEnd(GenerateGesture(touch));
        }

        // PORTED_RVA: 0x4a6fdb4
        private void SimpleTapCallback(UnityEngine.Touch touch)
        {
            CallSimpleTap(GenerateGesture(touch));
        }

        // PORTED_RVA: 0x4a70664
        private TouchControllerGesture GenerateGesture(UnityEngine.Touch touch)
        {
            var touchInfo = GetTouchInfo(touch.fingerId).Item1;
            var swipeVector = touch.position - touchInfo.LastPosition;
            return new TouchControllerGesture(touch.fingerId, touchInfo.StartPosition, touch.position, swipeVector, touchInfo);
        }

        // PORTED_RVA: 0x4a704fc
        private Vector2 VectorNormalized(Vector2 vectorInPixels)
        {
            float size = _distanceFromHeight ? Screen.height : Screen.width;
            return vectorInPixels / size;
        }

        // PORTED_RVA: 0x4a6f7ec
        private TouchState UpdateTouchState(TouchState touchState)
        {
            touchState.ClearTouches();
            touchState.SetMouseTouch(false);
            touchState.AllTouches.AddRange(_inputTouchesKeeper.GetTouchList());
            touchState.AllTouches.AddRange(_emulatedTouches);
            var mouseTouch = GetMouseTouch();
            if (mouseTouch.HasValue)
            {
                touchState.SetMouseTouch(true);
                touchState.AllTouches.Add(mouseTouch.Value);
            }
            return touchState;
        }

        // PORTED_RVA: 0x4a70c00
        public static void SetEmulatedTouch(UnityEngine.Touch touch)
        {
            if (HasEmulatedTouch())
            {
                _emulatedTouches[0] = touch;
            }
            else
            {
                RemoveEmulatedTouch();
                _emulatedTouches.Add(touch);
            }
        }

        // PORTED_RVA: 0x4a70d7c
        private static bool HasEmulatedTouch()
        {
            return _emulatedTouches.Count > 0;
        }

        // PORTED_RVA: 0x4a70df4
        public static void RemoveEmulatedTouch()
        {
            _emulatedTouches.Clear();
        }

        // PORTED_RVA: 0x4a70a1c
        private Nullable<UnityEngine.Touch> GetMouseTouch()
        {
            if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
            {
                return null;
            }
            if (Input.GetMouseButtonDown(0))
            {
                UnityEngine.Touch touch = default;
                touch.fingerId = _mouseFingerId;
                touch.position = Input.mousePosition;
                touch.phase = TouchPhase.Began;
                return touch;
            }
            if (Input.GetMouseButtonUp(0))
            {
                UnityEngine.Touch touch = default;
                touch.fingerId = _mouseFingerId;
                touch.position = Input.mousePosition;
                touch.phase = TouchPhase.Ended;
                return touch;
            }
            if (Input.GetMouseButton(0))
            {
                UnityEngine.Touch touch = default;
                touch.fingerId = _mouseFingerId;
                touch.position = Input.mousePosition;
                touch.phase = TouchPhase.Moved;
                return touch;
            }
            return null;
        }

        // PORTED_RVA: 0x4a70e6c
        public static void SimpleTap(int fingerId, Vector2 position)
        {
            var touchInfo = new TouchInfo(fingerId, position, false);
            touchInfo.SetPhase(TouchPhase.Ended);
            Instance._touchInfos.TryGetValue(fingerId, out var prev);
            Instance._touchInfos[fingerId] = touchInfo;
            try
            {
                CallSimpleTap(new TouchControllerGesture(fingerId, position, position, Vector2.zero, touchInfo));
            }
            finally
            {
                if (prev != null)
                {
                    Instance._touchInfos[fingerId] = prev;
                }
                else
                {
                    Instance._touchInfos.Remove(fingerId);
                }
            }
        }

        // PORTED_RVA: 0x4a710f0
        public static void SimpleTap(int fingerId, Vector2 startPosition, Vector2 position, Vector2 swipeVector)
        {
            CallSimpleTap(new TouchControllerGesture(fingerId, startPosition, position, swipeVector, Instance._defaultTouch));
        }

        // PORTED_RVA: 0x4a71200
        public static void Swipe(int fingerId, Vector2 startPosition, Vector2 position, Vector2 swipeVector)
        {
            CallSwipe(new TouchControllerGesture(fingerId, startPosition, position, swipeVector, Instance._defaultTouch));
        }

        // PORTED_RVA: 0x4a71310
        public static void SwipeEnd(int fingerId, Vector2 startPosition, Vector2 position, Vector2 swipeVector)
        {
            CallSwipeEnd(new TouchControllerGesture(fingerId, startPosition, position, swipeVector, Instance._defaultTouch));
        }

        // PORTED_RVA: 0x4a71420
        public static void SwipeStart(int fingerId, Vector2 startPosition, Vector2 position, Vector2 swipeVector)
        {
            var gesture = new TouchControllerGesture(fingerId, startPosition, position, swipeVector, Instance._defaultTouch);
            Instance.SetStartPosition(fingerId, startPosition);
            CallSwipeStart(gesture);
        }

        // PORTED_RVA: 0x4a7157c
        public static void TurnOffWindowsMouse()
        {
            Instance._touchInfos[_mouseFingerId] = new TouchInfo(int.MinValue, Vector2.zero, false);
        }

        // PORTED_RVA: 0x4a716b4
        public static void TurnOnWindowsMouse()
        {
            Instance._touchInfos.Remove(_mouseFingerId);
        }

        // PORTED_RVA: 0x4a71768
        public static void ClearSwipeInfos()
        {
            Instance._touchInfos.Clear();
        }

        // PORTED_RVA: 0x4a70188
        private static void CallPinchEnd(TouchControllerPinch pinch)
        {
            OnPinchEnd?.Invoke(pinch);
        }

        // PORTED_RVA: 0x4a70100
        private static void CallPinchProceed(TouchControllerPinch pinch)
        {
            OnPinchProceed?.Invoke(pinch);
        }

        // PORTED_RVA: 0x4a70034
        private static void CallPinchStart(TouchControllerPinch pinch)
        {
            OnPinchStart?.Invoke(pinch);
        }

        // PORTED_RVA: 0x4a7072c
        private static void CallSwipeStart(TouchControllerGesture gesture)
        {
            OnSwipeStart?.Invoke(gesture);
        }

        // PORTED_RVA: 0x4a707b8
        private static void CallSwipe(TouchControllerGesture gesture)
        {
            OnSwipe?.Invoke(gesture);
        }

        // PORTED_RVA: 0x4a70844
        private static void CallSwipeEnd(TouchControllerGesture gesture)
        {
            OnSwipeEnd?.Invoke(gesture);
        }

        // PORTED_RVA: 0x4a708d0
        private static void CallSimpleTap(TouchControllerGesture gesture)
        {
            OnSimpleTap?.Invoke(gesture);
        }

        // PORTED_RVA: 0x4a71818
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OnPinchProceed = null;
            OnPinchStart = null;
            OnPinchEnd = null;
            OnSwipeStart = null;
            OnSwipe = null;
            OnSwipeEnd = null;
            OnSimpleTap = null;
            _emulatedTouches.Clear();
            _toucheState = new TouchState(new List<UnityEngine.Touch>(), false);
        }

        // PORTED_RVA: 0x4a71a8c
        public TouchController()
        {
            _defaultTouch = new TouchInfo(0, Vector2.zero, false);
            _touchInfos = new Dictionary<int, TouchInfo>();
            _inputTouchesKeeper = new InputTouchesKeeper();
            _swipeMinimalDistance = Application.isMobilePlatform ? 0.025f : 0.01f;
            _distanceFromHeight = true;
        }

        // PORTED_RVA: 0x4a71be4
        static TouchController()
        {
            Instance = new TouchController();
            _emulatedTouches = new List<UnityEngine.Touch>();
            _toucheState = new TouchState(new List<UnityEngine.Touch>(), false);
            _mouseFingerId = int.MaxValue;
        }
    }
}
