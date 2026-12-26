// PORTED_CLASS: Assets.Core.Game.Battle.Touch.TouchControllerGesture
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Battle.Touch
{
    public struct TouchControllerGesture
    {
        // PORTED_RVA: 0x4a71d90
        public TouchInfo TouchInfo { get; }

        public readonly int FingerId;
        public readonly Vector2 StartPosition;
        public readonly Vector2 Position;
        public readonly Vector2 SwipeVector;

        // PORTED_RVA: 0x4a7095c
        public TouchControllerGesture(int fingerId, Vector2 startPosition, Vector2 position, Vector2 swipeVector, TouchInfo touchInfo)
        {
            TouchInfo = touchInfo;
            FingerId = fingerId;
            StartPosition = startPosition;
            Position = position;
            SwipeVector = swipeVector;
        }
    }
}
