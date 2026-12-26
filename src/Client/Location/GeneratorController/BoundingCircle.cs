// PORTED_CLASS: Location.GeneratorController.BoundingCircle
using System.Collections.Generic;
using UnityEngine;

namespace Location.GeneratorController
{
    public readonly struct BoundingCircle
    {
        private readonly Vector2 _position;
        private readonly float _sqrRadius;

        // PORTED_RVA: 0x544fe7c
        public BoundingCircle(Vector3 position, float radius)
        {
            _position = new Vector2(position.x, position.z);
            _sqrRadius = radius * radius;
        }

        // PORTED_RVA: 0x5450f40
        public static bool IsInCircles(List<BoundingCircle> circles, Vector2 point)
        {
            for (int i = 0; i < circles.Count; i++)
            {
                if (circles[i].IsInside(point))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x545103c
        private bool IsInside(Vector2 point)
        {
            return (_position - point).sqrMagnitude < _sqrRadius;
        }
    }
}
