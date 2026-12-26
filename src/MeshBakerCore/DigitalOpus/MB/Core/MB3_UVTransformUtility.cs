#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_UVTransformUtility
    {
        // PORTED_RVA: 0x8d1934c
        public static DRect CombineTransforms(ref DRect r1, ref DRect r2)
        {
            return new DRect(r1.x * r2.width + r2.x, r1.y * r2.height + r2.y, r1.width * r2.width, r1.height * r2.height);
        }

        // PORTED_RVA: 0x8d19378
        public static Rect CombineTransforms(ref Rect r1, ref Rect r2)
        {
            return new Rect(r1.x * r2.width + r2.x, r1.y * r2.height + r2.y, r1.width * r2.width, r1.height * r2.height);
        }

        // PORTED_RVA: 0x8d193f0
        public static DRect InverseTransform(ref DRect t)
        {
            return new DRect(-t.x / t.width, -t.y / t.height, 1.0 / t.width, 1.0 / t.height);
        }

        // PORTED_RVA: 0x8d19418
        public static DRect GetShiftTransformToFitBinA(ref DRect A, ref DRect B)
        {
            DVector2 centerA = A.center;
            DVector2 centerB = B.center;
            DVector2 diff = DVector2.Subtract(centerA, centerB);
            double shiftX = Convert.ToInt32(diff.x);
            double shiftY = Convert.ToInt32(diff.y);
            return new DRect(shiftX, shiftY, 1.0, 1.0);
        }

        // PORTED_RVA: 0x8d1951c
        public static DRect GetEncapsulatingRectShifted(ref DRect uvRect1, ref DRect willBeIn)
        {
            DVector2 center1 = uvRect1.center;
            DVector2 center2 = willBeIn.center;
            DVector2 diff = DVector2.Subtract(center1, center2);
            double shiftX = Convert.ToInt32(diff.x);
            double shiftY = Convert.ToInt32(diff.y);
            DRect shifted = new DRect(willBeIn);
            shifted.x += shiftX;
            shifted.y += shiftY;

            double minX = uvRect1.x;
            double minY = uvRect1.y;
            double maxX = uvRect1.x;
            double maxY = uvRect1.y;

            if (shifted.x < minX) minX = shifted.x;
            if (uvRect1.x < minX) minX = uvRect1.x;
            if (shifted.y < minY) minY = shifted.y;
            if (uvRect1.y < minY) minY = uvRect1.y;

            if (shifted.x + shifted.width > maxX) maxX = shifted.x + shifted.width;
            if (uvRect1.x + uvRect1.width > maxX) maxX = uvRect1.x + uvRect1.width;
            if (shifted.y + shifted.height > maxY) maxY = shifted.y + shifted.height;
            if (uvRect1.y + uvRect1.height > maxY) maxY = uvRect1.y + uvRect1.height;

            return new DRect(minX, minY, maxX - minX, maxY - minY);
        }

        // PORTED_RVA: 0x8d19684
        public static bool RectContainsShifted(ref Rect bucket, ref Rect tryFit)
        {
            Rect r = bucket;
            Rect f = tryFit;
            float shiftX = Convert.ToInt32((r.x + r.width * 0.5f) - (f.x + f.width * 0.5f));
            float shiftY = Convert.ToInt32((r.y + r.height * 0.5f) - (f.y + f.height * 0.5f));
            Rect shifted = new Rect(tryFit.x + shiftX, tryFit.y + shiftY, tryFit.width, tryFit.height);
            return RectContains(ref bucket, ref shifted);
        }

        // PORTED_RVA: 0x8d1988c
        public static bool LineSegmentContainsShifted(float bucketOffset, float bucketLength, float tryFitOffset, float tryFitLength)
        {
            float shift = Convert.ToInt32((bucketOffset + bucketLength * 0.5f) - (tryFitOffset + tryFitLength * 0.5f));
            float shiftedStart = tryFitOffset + shift;
            float minB = bucketOffset - 0.01f;
            float maxB = bucketOffset + bucketLength + 0.01f;
            if (shiftedStart >= minB && shiftedStart <= maxB)
            {
                float shiftedEnd = shiftedStart + tryFitLength;
                if (shiftedEnd >= minB && shiftedEnd <= maxB)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8d197b0
        public static bool RectContains(ref Rect bigRect, ref Rect smallToTestIfFits)
        {
            float minX = bigRect.x - 0.01f;
            float maxX = bigRect.x + bigRect.width + 0.01f;
            float minY = bigRect.y - 0.01f;
            float maxY = bigRect.y + bigRect.height + 0.01f;

            float sx = smallToTestIfFits.x;
            float sx2 = sx + smallToTestIfFits.width;
            float sy = smallToTestIfFits.y;
            float sy2 = sy + smallToTestIfFits.height;

            return sx >= minX && sx <= maxX && sx2 >= minX && sx2 <= maxX
                && sy >= minY && sy <= maxY && sy2 >= minY && sy2 <= maxY;
        }

        // PORTED_RVA: 0x8d1996c
        public MB3_UVTransformUtility()
        {
        }
    }
}
