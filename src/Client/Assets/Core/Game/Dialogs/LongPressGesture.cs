// PORTED_CLASS: Assets.Core.Game.Dialogs.LongPressGesture
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public sealed class LongPressGesture
    {
        private Vector2 _startPosition;
        private float _sqrMoveThreshold;

        // PORTED_RVA: 0x4d3fc8c
        // PORTED_RVA: 0x4d3fc94
        public LongPressPhase Phase { get; private set; }

        // PORTED_RVA: 0x4d3fc9c
        public bool TryBegin(Vector2 position, float moveThreshold)
        {
            if (Phase != LongPressPhase.Idle)
            {
                return false;
            }

            _startPosition = position;
            Phase = LongPressPhase.Pending;
            _sqrMoveThreshold = moveThreshold * moveThreshold;
            return true;
        }

        // PORTED_RVA: 0x4d3fcc4
        public bool TryCancelByMove(Vector2 position)
        {
            if (Phase != LongPressPhase.Pending)
            {
                return false;
            }

            Vector2 delta = position - _startPosition;
            if (delta.sqrMagnitude <= _sqrMoveThreshold)
            {
                return false;
            }

            Phase = LongPressPhase.Idle;
            return true;
        }

        // PORTED_RVA: 0x4d3fd08
        public bool IsShiftBeyondThreshold(Vector2 shift)
        {
            return shift.sqrMagnitude > _sqrMoveThreshold;
        }

        // PORTED_RVA: 0x4d3fd24
        public bool TryActivate()
        {
            if (Phase != LongPressPhase.Pending)
            {
                return false;
            }

            Phase = LongPressPhase.Active;
            return true;
        }

        // PORTED_RVA: 0x4d3fd44
        public bool TryRelease()
        {
            bool wasActive = Phase == LongPressPhase.Active;
            Phase = LongPressPhase.Idle;
            return wasActive;
        }

        // PORTED_RVA: 0x4d3fd5c
        public LongPressGesture()
        {
        }
    }
}
