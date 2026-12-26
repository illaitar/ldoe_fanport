// PORTED_CLASS: Assets.Core.Any.Math.Math3D
using UnityEngine;

namespace Assets.Core.Any.Math
{
    public static class Math3D
    {
        // PORTED_RVA: 0x534299c
        public static bool LineRectIntersection(out Vector3 intersection, Vector3 linePoint1, Vector3 linePoint2, Vector3[] rect, float offset)
        {
            return InnerLineLineIntersection(out intersection, rect[1], rect[2], linePoint1, linePoint2, offset)
                || InnerLineLineIntersection(out intersection, rect[2], rect[3], linePoint1, linePoint2, offset)
                || InnerLineLineIntersection(out intersection, rect[3], rect[0], linePoint1, linePoint2, offset)
                || InnerLineLineIntersection(out intersection, rect[0], rect[1], linePoint1, linePoint2, offset);
        }

        // PORTED_RVA: 0x5342b28
        private static bool InnerLineLineIntersection(out Vector3 intersection, Vector3 line1Point1, Vector3 line1Point2, Vector3 line2Point1, Vector3 line2Point2, float offset)
        {
            Vector3 lineVec1 = line1Point2 - line1Point1;
            Vector3 lineDir1 = lineVec1.normalized;
            Vector3 lineVec2 = line2Point2 - line2Point1;
            Vector3 lineDir2 = lineVec2.normalized;
            Vector3 lineVec3 = line2Point1 - line1Point1;
            Vector3 crossVec1and2 = Vector3.Cross(lineDir1, lineDir2);
            Vector3 crossVec3and2 = Vector3.Cross(lineVec3, lineDir2);
            float planarFactor = Vector3.Dot(lineVec3, crossVec1and2);

            if (Mathf.Abs(planarFactor) < 0.0001f && crossVec1and2.sqrMagnitude > 0.0001f)
            {
                float s = Vector3.Dot(crossVec3and2, crossVec1and2) / crossVec1and2.sqrMagnitude;
                intersection = line1Point1 + lineDir1 * s;
                Vector3 toIntersectionDir2 = (intersection - line2Point1).normalized;
                Vector3 toIntersection1 = intersection - line1Point1;
                Vector3 toIntersection2 = intersection - line2Point1;
                bool onLine1 = Vector3.Dot(lineVec1, toIntersection1) > 0f && toIntersection1.sqrMagnitude <= lineVec1.sqrMagnitude;
                bool onLine2 = toIntersection2.sqrMagnitude + offset <= lineVec2.sqrMagnitude && toIntersectionDir2 == lineDir2;
                return onLine1 && onLine2;
            }

            intersection = Vector3.zero;
            return false;
        }

        // PORTED_RVA: 0x5342fc0
        public static bool LineLineIntersection(out Vector3 intersection, Vector3 line1Point1, Vector3 line1Point2, Vector3 line2Point1, Vector3 line2Point2)
        {
            Vector3 lineDir1 = (line1Point2 - line1Point1).normalized;
            Vector3 lineDir2 = (line2Point2 - line2Point1).normalized;
            Vector3 lineVec3 = line2Point1 - line1Point1;
            Vector3 crossVec1and2 = Vector3.Cross(lineDir1, lineDir2);
            Vector3 crossVec3and2 = Vector3.Cross(lineVec3, lineDir2);
            float planarFactor = Vector3.Dot(lineVec3, crossVec1and2);

            if (Mathf.Abs(planarFactor) < 0.0001f && crossVec1and2.sqrMagnitude > 0.0001f)
            {
                float s = Vector3.Dot(crossVec3and2, crossVec1and2) / crossVec1and2.sqrMagnitude;
                intersection = line1Point1 + lineDir1 * s;
                return true;
            }

            intersection = Vector3.zero;
            return false;
        }
    }
}
