// PORTED_CLASS: Assets.Core.Game.Battle.Touch.TouchControllerPinch
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Battle.Touch
{
    public class TouchControllerPinch
    {
        public readonly int[] FingerIds;
        public readonly float StartMagnitude;
        public readonly Vector2[] CurrentPositions;

        // PORTED_RVA: 0x4a71d98
        public float PinchValue
        {
            get => ((CurrentPositions[0] - CurrentPositions[1]).magnitude + 1e-05f) / StartMagnitude;
        }

        // PORTED_RVA: 0x4a71e38
        public float CurrentMagnitude
        {
            get => (CurrentPositions[0] - CurrentPositions[1]).magnitude + 1e-05f;
        }

        // PORTED_RVA: 0x4a71ec4
        public float TotalMagnitudePinch
        {
            get => CurrentMagnitude - StartMagnitude;
        }

        // PORTED_RVA: 0x4a6fec4
        public TouchControllerPinch(int firstFingerId, int secondFingerId, Vector2 firstFingerStartPosition, Vector2 secondFingerStartPosition)
        {
            FingerIds = new int[] { firstFingerId, secondFingerId };
            StartMagnitude = (firstFingerStartPosition - secondFingerStartPosition).magnitude + 1e-05f;
            CurrentPositions = new Vector2[] { firstFingerStartPosition, secondFingerStartPosition };
        }
    }
}
