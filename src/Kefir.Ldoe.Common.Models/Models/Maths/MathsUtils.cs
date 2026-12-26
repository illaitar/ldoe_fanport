// PORTED_CLASS: Models.Maths.MathsUtils
using System;

namespace Models.Maths
{
    public static class MathsUtils
    {
        // PORTED_RVA: 0x8b2b0d4
        public static bool IsPointInsideWideLine(Vector2D point, WideLine wideLine)
        {
            Vector2D a = point - wideLine.Start;
            float num = Vector2D.Dot(a, wideLine.LengthVector);
            if (num >= 0f && num <= wideLine.LengthVector.SqrMagnitude)
            {
                float num2 = Vector2D.Dot(a, wideLine.WidthVector);
                if (num2 >= 0f)
                {
                    return num2 <= wideLine.WidthVector.SqrMagnitude;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8b2b200
        public static Vector2D ClampPoint(Vector2D point, float minX, float maxX, float minY, float maxY)
        {
            return new Vector2D(Math.Max(Math.Min(point.x, maxX), minX), Math.Max(Math.Min(point.y, maxY), minY));
        }

        // PORTED_RVA: 0x8b2b2c8
        public static bool FindClosestRayIntersectionOnSegment(Vector2D rayFrom, Vector2D rayTo, Vector2D segmentA, Vector2D segmentB, out Vector2D intersection)
        {
            Vector2D v = rayTo - rayFrom;
            Vector2D v2 = segmentB - segmentA;
            float num = Vector2D.Cross(v, v2);
            if (Math.Abs(num) == 0f)
            {
                intersection = Vector2D.Zero;
                return true;
            }
            Vector2D a = segmentA - rayFrom;
            float num2 = Vector2D.Cross(a, v) / num;
            if (num2 <= 0f)
            {
                intersection = segmentA;
            }
            else if (num2 >= 1f)
            {
                intersection = segmentB;
            }
            else
            {
                intersection = segmentA + v2 * num2;
            }
            return false;
        }

        // PORTED_RVA: 0x8b2b46c
        public static WideLine GetWideLine(Vector2D position, Vector2D direction, float length, float width)
        {
            Vector2D normalized = direction.Normalized;
            Vector2D widthVector = Vector2D.Rotation90Clockwise(normalized) * width;
            Vector2D lengthVector = normalized * length;
            Vector2D start = position - widthVector * 0.5f;
            return new WideLine(start, lengthVector, widthVector);
        }

        // PORTED_RVA: 0x8b2b630
        public static bool IsZero(this float value)
        {
            return Math.Abs(value) < 0.0001f;
        }
    }
}
