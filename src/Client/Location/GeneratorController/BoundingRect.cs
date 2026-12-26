// PORTED_CLASS: Location.GeneratorController.BoundingRect
using System.Collections.Generic;
using UnityEngine;

namespace Location.GeneratorController
{
    public readonly struct BoundingRect
    {
        private readonly Vector2 _position;
        private readonly Vector2 _extents;
        private readonly Quaternion _inversedRotation;

        // PORTED_RVA: 0x558e30c
        public BoundingRect(Vector3 position, Vector2 size, Quaternion rotation)
        {
            _position = new Vector2(position.x, position.z);
            _extents = size * 0.5f;
            _inversedRotation = Quaternion.Inverse(rotation);
        }

        // PORTED_RVA: 0x558e358
        public static bool IsInRectangles(List<BoundingRect> rects, Vector2 point)
        {
            for (int i = 0; i < rects.Count; i++)
            {
                if (rects[i].IsInside(point))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x558e46c
        private bool IsInside(Vector2 point)
        {
            Vector3 local = _inversedRotation * new Vector3(point.x - _position.x, 0f, point.y - _position.y);
            return Mathf.Abs(local.x) <= _extents.x && Mathf.Abs(local.z) <= _extents.y;
        }
    }
}
