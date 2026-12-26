// PORTED_CLASS: Kefir.Unity.AtlasPacker.Runtime.PackingHintExtensions
using System;
using System.Collections.Generic;

namespace Kefir.Unity.AtlasPacker.Runtime
{
    internal static class PackingHintExtensions
    {
        // PORTED_RVA: 0x8c508b4
        private static readonly Comparison<PackingRectangle> Comparison = Comparer<PackingRectangle>.Default.Compare;

        // PORTED_RVA: 0x8c504f4
        public static uint GetArea(in PackingRectangle rectangle)
        {
            return rectangle.Area;
        }

        // PORTED_RVA: 0x8c5050c
        public static uint GetPerimeter(in PackingRectangle rectangle)
        {
            return rectangle.Perimeter;
        }

        // PORTED_RVA: 0x8c5052c
        public static uint GetBiggerSide(in PackingRectangle rectangle)
        {
            return rectangle.BiggerSide;
        }

        // PORTED_RVA: 0x8c505b8
        public static uint GetWidth(in PackingRectangle rectangle)
        {
            return rectangle.Width;
        }

        // PORTED_RVA: 0x8c505c0
        public static uint GetHeight(in PackingRectangle rectangle)
        {
            return rectangle.Height;
        }

        // PORTED_RVA: 0x8c505c8
        public static uint GetPathologicalMultiplier(in PackingRectangle rectangle)
        {
            return rectangle.PathologicalMultiplier;
        }

        // PORTED_RVA: 0x8c50608
        public static void SortByPackingHint(Span<PackingRectangle> rectangles, PackingHints packingHint)
        {
            switch (packingHint)
            {
                case PackingHints.TryByArea:
                    for (int i = 0; i < rectangles.Length; i++)
                    {
                        rectangles[i].SortKey = GetArea(in rectangles[i]);
                    }
                    break;
                case PackingHints.TryByPerimeter:
                    for (int i = 0; i < rectangles.Length; i++)
                    {
                        rectangles[i].SortKey = GetPerimeter(in rectangles[i]);
                    }
                    break;
                case PackingHints.TryByBiggerSide:
                    for (int i = 0; i < rectangles.Length; i++)
                    {
                        rectangles[i].SortKey = GetBiggerSide(in rectangles[i]);
                    }
                    break;
                case PackingHints.TryByWidth:
                    for (int i = 0; i < rectangles.Length; i++)
                    {
                        rectangles[i].SortKey = GetWidth(in rectangles[i]);
                    }
                    break;
                case PackingHints.TryByHeight:
                    for (int i = 0; i < rectangles.Length; i++)
                    {
                        rectangles[i].SortKey = GetHeight(in rectangles[i]);
                    }
                    break;
                case PackingHints.TryByPathologicalMultiplier:
                    for (int i = 0; i < rectangles.Length; i++)
                    {
                        rectangles[i].SortKey = GetPathologicalMultiplier(in rectangles[i]);
                    }
                    break;
                default:
                    throw new ArgumentException("packingHint");
            }

            ArraySortHelper<PackingRectangle>.Sort(rectangles, Comparison);
        }
    }
}
