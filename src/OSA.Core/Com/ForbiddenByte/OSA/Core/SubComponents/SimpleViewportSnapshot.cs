// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.SimpleViewportSnapshot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    public class SimpleViewportSnapshot
    {
        private IOSA _OSA;
        private int _FirstVisVHIndex = -1;
        private double _FirstVisVHInset;
        private Vector2? _Velocity;

        // PORTED_RVA: 0x9032904
        public SimpleViewportSnapshot(IOSA osa, bool velocity = true)
        {
            _OSA = osa;
            var vh = osa.GetBaseItemViewsHolder(1);
            if (vh == null)
            {
                vh = osa.GetBaseItemViewsHolder(0);
                if (vh == null)
                    return;
            }
            _FirstVisVHIndex = vh.ItemIndex;
            _FirstVisVHInset = osa.GetItemRealInsetFromParentStart(vh.root);
            if (velocity)
                _Velocity = osa.Velocity;
        }

        // PORTED_RVA: 0x9032b84
        public bool Restore()
        {
            if (_FirstVisVHIndex == -1)
                return false;

            RestorePos();
            for (int i = 0; i < 10; i++)
            {
                var vh = _OSA.GetBaseItemViewsHolderIfVisible(_FirstVisVHIndex);
                if (vh == null || Math.Abs(_OSA.GetItemRealInsetFromParentStart(vh.root) - _FirstVisVHInset) > 1d)
                    RestorePos();
            }

            if (_Velocity != null)
                _OSA.Velocity = _Velocity.Value;

            return true;
        }

        // PORTED_RVA: 0x9032df4
        private void RestorePos()
        {
            _OSA.ScrollTo(_FirstVisVHIndex, (float)(_FirstVisVHInset / _OSA.BaseParameters.Content.rect.size.y), 0f);
        }
    }
}
