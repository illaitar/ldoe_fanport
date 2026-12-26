// PORTED_CLASS: Assets.Core.Game.Battle.Location.Cats.KittenMovementState
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Cats
{
    public class KittenMovementState
    {
        private readonly int _pointCount;
        private readonly HashSet<int> _occupiedPoints = new HashSet<int>();
        private bool _someoneIsMoving;

        // PORTED_RVA: 0x4b7e748
        private bool IsPointOccupied(int pointIndex)
        {
            return _occupiedPoints.Contains(pointIndex);
        }

        // PORTED_RVA: 0x4b7e7a0
        public KittenMovementState(int pointCount)
        {
            _pointCount = pointCount;
        }

        // PORTED_RVA: 0x4b7e834
        public int TryOccupyFreePoint(int currentPointIndex)
        {
            int startIndex = Random.Range(0, _pointCount);
            for (int i = 0; i < _pointCount; i++)
            {
                int index = (startIndex + i) % _pointCount;
                if (index != currentPointIndex && !IsPointOccupied(index))
                {
                    _occupiedPoints.Add(index);
                    return index;
                }
            }

            return -1;
        }

        // PORTED_RVA: 0x4b7e8fc
        public void ReleasePoint(int pointIndex)
        {
            _occupiedPoints.Remove(pointIndex);
        }

        // PORTED_RVA: 0x4b7e954
        public bool TryStartMoving()
        {
            if (_someoneIsMoving)
            {
                return false;
            }

            _someoneIsMoving = true;
            return true;
        }

        // PORTED_RVA: 0x4b7e970
        public void StopMoving()
        {
            _someoneIsMoving = false;
        }
    }
}
