// PORTED_CLASS: Assets.Core.Game.Battle.Touch.TouchState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Touch
{
    public struct TouchState
    {
        // PORTED_RVA: 0x4a72034
        public bool PinchEnded { get; private set; }

        public TouchControllerPinch Pinch;

        // PORTED_RVA: 0x4a72044
        public List<UnityEngine.Touch> AllTouches { get; }

        // PORTED_RVA: 0x4a7204c
        public bool MouseTouched { get; private set; }

        // PORTED_RVA: 0x4a719a4
        public TouchState(List<UnityEngine.Touch> allTouches, bool mouseTouched)
        {
            PinchEnded = true;
            Pinch = new TouchControllerPinch(-1, -1, Vector2.zero, Vector2.zero);
            AllTouches = allTouches;
            MouseTouched = mouseTouched;
        }

        // PORTED_RVA: 0x4a70028
        public void SetNewPinch(TouchControllerPinch pinch)
        {
            PinchEnded = false;
            Pinch = pinch;
        }

        // PORTED_RVA: 0x4a700b0
        public void UpdatePinch(Vector2 firstFingerStartPosition, Vector2 secondFingerStartPosition)
        {
            Pinch.CurrentPositions[0] = firstFingerStartPosition;
            Pinch.CurrentPositions[1] = secondFingerStartPosition;
        }

        // PORTED_RVA: 0x4a7017c
        public void EndPinch()
        {
            PinchEnded = true;
        }

        // PORTED_RVA: 0x4a70a14
        public void SetMouseTouch(bool value)
        {
            MouseTouched = value;
        }

        // PORTED_RVA: 0x4a709c4
        public void ClearTouches()
        {
            AllTouches.Clear();
        }
    }
}
