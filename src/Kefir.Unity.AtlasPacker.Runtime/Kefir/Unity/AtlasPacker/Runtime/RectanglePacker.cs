// PORTED_CLASS: Kefir.Unity.AtlasPacker.Runtime.RectanglePacker
using System;
using System.Collections.Generic;

namespace Kefir.Unity.AtlasPacker.Runtime
{
    public static class RectanglePacker
    {
        // PORTED_RVA: 0x8c51e64
        private static readonly List<PackingRectangle> EmptySpaces = new List<PackingRectangle>(16);
        private static PackingRectangle[] _packingRectangleTmp;
        private static PackingRectangle[] _packingRectangleTmpBest;
        private static readonly PackingHints[] DefaultHints = new PackingHints[]
        {
            PackingHints.TryByArea,
            PackingHints.TryByBiggerSide,
            PackingHints.TryByWidth,
            PackingHints.TryByHeight,
        };

        // PORTED_RVA: 0x8c4fbd0
        public static void Pack(Span<PackingRectangle> rectangles, out PackingRectangle bounds, uint? maxBoundsWidth = null, uint? maxBoundsHeight = null)
        {
            Pack(rectangles, out bounds, DefaultHints.AsSpan(), maxBoundsWidth, maxBoundsHeight);
        }

        // PORTED_RVA: 0x8c50db8
        public static void Pack(Span<PackingRectangle> rectangles, out PackingRectangle bounds, Span<PackingHints> hints, uint? maxBoundsWidth = null, uint? maxBoundsHeight = null)
        {
            if (maxBoundsWidth.HasValue && (maxBoundsWidth.Value < 64u || maxBoundsWidth.Value > 4096u))
            {
                throw new ArgumentOutOfRangeException("maxBoundsWidth", maxBoundsWidth, "maxBoundsWidth must be greater or equal than 64 and smaller or equal than 4096.");
            }

            if (maxBoundsHeight.HasValue && (maxBoundsHeight.Value < 64u || maxBoundsHeight.Value > 4096u))
            {
                throw new ArgumentOutOfRangeException("maxBoundsHeight", maxBoundsHeight, "maxBoundsHeight must be greater or equal than 64 and smaller or equal than 4096.");
            }

            bounds = default;
            if (rectangles.Length == 0)
            {
                return;
            }

            uint binWidth = maxBoundsWidth.GetValueOrDefault(4096u);
            uint binHeight = maxBoundsHeight.GetValueOrDefault(4096u);
            Span<PackingRectangle> best = rectangles;
            ArrayHelper.EnsureCapacity(ref _packingRectangleTmpBest, rectangles.Length);
            ArrayHelper.EnsureCapacity(ref _packingRectangleTmp, rectangles.Length);
            Span<PackingRectangle> current = new Span<PackingRectangle>(_packingRectangleTmpBest, 0, rectangles.Length);
            Span<PackingRectangle> tmpArray = new Span<PackingRectangle>(_packingRectangleTmp, 0, rectangles.Length);

            bool found = false;
            PackingRectangle bestBounds = default;
            for (int i = 0; i < hints.Length && !found; i++)
            {
                best.CopyTo(current);
                PackingHintExtensions.SortByPackingHint(current, hints[i]);
                found = TryFindBestBin(ref current, ref tmpArray, binWidth, binHeight, out bestBounds);
            }

            if (!found)
            {
                throw new Exception("Failed to find a solution.");
            }

            bounds = bestBounds;
            Span<PackingRectangle> prevBest = best;
            best = current;
            current = prevBest;
            if (best != rectangles)
            {
                best.CopyTo(rectangles);
            }

            Array.Clear(_packingRectangleTmpBest, 0, rectangles.Length);
            Array.Clear(_packingRectangleTmp, 0, rectangles.Length);
        }

        // PORTED_RVA: 0x8c512a0
        private static bool TryFindBestBin(ref Span<PackingRectangle> rectangles, ref Span<PackingRectangle> tmpArray, uint binWidth, uint binHeight, out PackingRectangle bounds)
        {
            bounds = default;
            if (TryPackAsOrdered(rectangles, tmpArray, binWidth, binHeight, out uint boundsWidth, out uint boundsHeight))
            {
                bounds.Width = boundsWidth;
                bounds.Height = boundsHeight;
                Span<PackingRectangle> swap = rectangles;
                rectangles = tmpArray;
                tmpArray = swap;

                if (boundsWidth > 64u && TryFindBestBin(ref rectangles, ref tmpArray, boundsWidth / 2u, boundsHeight, out PackingRectangle smallerBounds))
                {
                    bounds = smallerBounds;
                    return true;
                }

                if (boundsHeight > 64u && TryFindBestBin(ref rectangles, ref tmpArray, boundsWidth, boundsHeight / 2u, out smallerBounds))
                {
                    bounds = smallerBounds;
                    return true;
                }
            }

            return bounds.Width != 0u && bounds.Height != 0u;
        }

        // PORTED_RVA: 0x8c51428
        private static bool TryPackAsOrdered(Span<PackingRectangle> unpacked, Span<PackingRectangle> packed, uint binWidth, uint binHeight, out uint boundsWidth, out uint boundsHeight)
        {
            EmptySpaces.Clear();
            EmptySpaces.Add(new PackingRectangle(0u, 0u, binWidth, binHeight));
            boundsWidth = 0u;
            boundsHeight = 0u;
            for (int i = 0; i < unpacked.Length; i++)
            {
                ref PackingRectangle rect = ref unpacked[i];
                if (!TryFindBestSpace(in rect, EmptySpaces, out int index))
                {
                    return false;
                }

                PackingRectangle space = EmptySpaces[index];
                ref PackingRectangle dst = ref packed[i];
                dst = rect;
                dst.X = space.X;
                dst.Y = space.Y;

                uint w = Math.Max(boundsWidth, dst.Right) - 1u;
                w |= w >> 1;
                w |= w >> 2;
                w |= w >> 4;
                w |= w >> 8;
                w |= w >> 16;
                boundsWidth = w + 1u;

                uint h = Math.Max(boundsHeight, dst.Bottom) - 1u;
                h |= h >> 1;
                h |= h >> 2;
                h |= h >> 4;
                h |= h >> 8;
                h |= h >> 16;
                boundsHeight = h + 1u;

                uint diffWidth = space.Width - dst.Width;
                uint diffHeight = space.Height - dst.Height;
                if (diffWidth > 0u && diffHeight > 0u)
                {
                    EmptySpaces.RemoveAt(index);
                    if (diffWidth > diffHeight)
                    {
                        EmptySpaces.AddSorted(new PackingRectangle(dst.Right, space.Y, diffWidth, space.Height));
                        EmptySpaces.AddSorted(new PackingRectangle(space.X, dst.Bottom, dst.Width, diffHeight));
                    }
                    else
                    {
                        EmptySpaces.AddSorted(new PackingRectangle(space.X, dst.Bottom, space.Width, diffHeight));
                        EmptySpaces.AddSorted(new PackingRectangle(dst.Right, space.Y, diffWidth, dst.Height));
                    }
                }
                else if (diffWidth == 0u)
                {
                    space.Y += dst.Height;
                    space.Height = diffHeight;
                    EmptySpaces[index] = space;
                    EnsureSorted(EmptySpaces, index);
                }
                else if (diffHeight == 0u)
                {
                    space.X += dst.Width;
                    space.Width = diffWidth;
                    EmptySpaces[index] = space;
                    EnsureSorted(EmptySpaces, index);
                }
                else
                {
                    EmptySpaces.RemoveAt(index);
                }
            }

            return true;
        }

        // PORTED_RVA: 0x8c519b0
        private static bool TryFindBestSpace(in PackingRectangle rectangle, List<PackingRectangle> emptySpaces, out int index)
        {
            for (int i = 0; i < emptySpaces.Count; i++)
            {
                if (rectangle.Width <= emptySpaces[i].Width && rectangle.Height <= emptySpaces[i].Height)
                {
                    index = i;
                    return true;
                }
            }

            index = -1;
            return false;
        }

        // PORTED_RVA: 0x8c51aa4
        private static void AddSorted(this List<PackingRectangle> list, PackingRectangle rectangle)
        {
            rectangle.SortKey = Math.Max(rectangle.X, rectangle.Y);
            int min = 0;
            int max = list.Count - 1;
            while (min <= max)
            {
                int mid = (min + max) / 2;
                int cmp = rectangle.SortKey.CompareTo(list[mid].SortKey);
                if (cmp == 0)
                {
                    min = mid + 1;
                    break;
                }

                if (cmp < 0)
                {
                    max = mid - 1;
                }
                else
                {
                    min = mid + 1;
                }
            }

            list.Insert(min, rectangle);
        }

        // PORTED_RVA: 0x8c51c0c
        private static void EnsureSorted(List<PackingRectangle> list, int index)
        {
            uint sortKey = Math.Max(list[index].X, list[index].Y);
            if (sortKey == list[index].SortKey)
            {
                return;
            }

            int min = index;
            int max = list.Count - 1;
            PackingRectangle rect = list[index];
            while (min <= max)
            {
                int mid = (min + max) / 2;
                int cmp = sortKey.CompareTo(list[mid].SortKey);
                if (cmp == 0)
                {
                    min = mid - 1;
                    break;
                }

                if (cmp < 0)
                {
                    max = mid - 1;
                }
                else
                {
                    min = mid + 1;
                }
            }

            min = Math.Min(min, list.Count - 1);
            for (int i = index; i < min; i++)
            {
                list[i] = list[i + 1];
            }

            rect.SortKey = sortKey;
            list[min] = rect;
        }
    }
}
