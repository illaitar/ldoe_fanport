// PORTED_CLASS: Assets.Core.Game.Dialogs.VirtualListLayout
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;

namespace Assets.Core.Game.Dialogs
{
    public sealed class VirtualListLayout
    {
        private readonly List<float> _offsets = new List<float>();

        // PORTED_RVA: 0x4d517a0
        // PORTED_RVA: 0x4d517a8
        public float LeadingInset { get; private set; }

        // PORTED_RVA: 0x4d51d88
        public int Count => _offsets.Count > 1 ? _offsets.Count - 1 : 0;

        // PORTED_RVA: 0x4d51e00
        public float TotalExtent => _offsets.Count > 0 ? _offsets[_offsets.Count - 1] : LeadingInset;

        // PORTED_RVA: 0x4d52174
        public void Rebuild(float leadingInset, IReadOnlyList<float> extents)
        {
            BeginRebuild(leadingInset);
            if (extents == null)
            {
                return;
            }

            float current = LeadingInset;
            for (int i = 0; i < extents.Count; i++)
            {
                current += Math.Max(0f, extents[i]);
                _offsets.Add(current);
            }
        }

        // PORTED_RVA: 0x4d52174
        public void Rebuild(float leadingInset, int count, float extent)
        {
            BeginRebuild(leadingInset);
            float clamped = Math.Max(0f, extent);
            float current = LeadingInset;
            for (int i = 0; i < count; i++)
            {
                current += clamped;
                _offsets.Add(current);
            }
        }

        // PORTED_RVA: 0x4d52288
        public float GetOffset(int index)
        {
            return _offsets[index];
        }

        // PORTED_RVA: 0x4d5230c
        public float GetExtent(int index)
        {
            return _offsets[index + 1] - _offsets[index];
        }

        // PORTED_RVA: 0x4d523ac
        public bool TryGetRange(float offset, float extent, int overscan, out int first, out int last)
        {
            int count = Count;
            if (count <= 0 || extent <= 0f)
            {
                first = 0;
                last = -1;
                return false;
            }

            int start = FindCovering(offset);
            int end = FindLastStartingBefore(offset + extent);
            first = Math.Max(0, start - overscan);
            last = Math.Min(count - 1, end + overscan);
            return first <= last;
        }

        // PORTED_RVA: 0x4d52074
        private void BeginRebuild(float leadingInset)
        {
            LeadingInset = float.IsNaN(leadingInset) || float.IsInfinity(leadingInset) ? 0f : Math.Max(0f, leadingInset);
            _offsets.Clear();
            _offsets.Add(LeadingInset);
        }

        // PORTED_RVA: 0x4d524f8
        private int FindCovering(float position)
        {
            int low = 0;
            int high = Count - 1;
            int result = Count - 1;
            while (low <= high)
            {
                int mid = low + ((high - low) >> 1);
                if (_offsets[mid + 1] > position)
                {
                    result = mid;
                    high = mid - 1;
                }
                else
                {
                    low = mid + 1;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4d525d8
        private int FindLastStartingBefore(float position)
        {
            int low = 0;
            int high = Count - 1;
            int result = 0;
            while (low <= high)
            {
                int mid = low + ((high - low) >> 1);
                if (_offsets[mid] < position)
                {
                    result = mid;
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4d526b8
        public VirtualListLayout()
        {
        }
    }
}
