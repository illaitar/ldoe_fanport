// PORTED_CLASS: Assets.Core.Any.Tween.ScaleAnimation
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Any.Tween
{
    public class ScaleAnimation : TweenVector3Animation
    {
        [Space]
        [Tooltip("This is used to address an issue where changes to the scale of a RectTransform aren't immediately reflected in the parent's layout. A depth of 1 means only the parent's layout will be rebuilt, a depth of 2 - the parent and its parent, and so on. This ensures the UI layouts are updated immediately after a scale change.")]
        [SerializeField]
        private int RebuildDepth;

        private IEnumerable<RectTransform> _rebuildingRects;

        // PORTED_RVA: 0x5336a04
        private void Start()
        {
            _rebuildingRects = GetParentsForLayoutRebuilding(RebuildDepth);
        }

        // PORTED_RVA: 0x5336a28
        private IEnumerable<RectTransform> GetParentsForLayoutRebuilding(int rebuildDepth)
        {
            Transform current = transform;
            List<RectTransform> list = new List<RectTransform>(rebuildDepth);
            for (int i = 0; i < rebuildDepth; i++)
            {
                list.Add(current as RectTransform);
                if (!current.parent)
                {
                    break;
                }
                current = current.parent;
            }
            return list;
        }

        // PORTED_RVA: 0x5336bcc
        protected override void OnProcessImmediately()
        {
            _transform.localScale = _to;
        }

        // PORTED_RVA: 0x5336bf0
        protected override void OnProcessUpdate()
        {
            _transform.localScale = Evaluate();
            if (_rebuildingRects != null)
            {
                RebuildRectTransformLayouts();
            }
        }

        // PORTED_RVA: 0x5336c3c
        private void RebuildRectTransformLayouts()
        {
            foreach (RectTransform rect in _rebuildingRects)
            {
                if (rect)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                }
            }
        }

        // PORTED_RVA: 0x5336f44
        protected override void Reset()
        {
            base.Reset();
            if (_transform != null)
            {
                _transform.localScale = From;
            }
        }

        // PORTED_RVA: 0x5336ff8
        public ScaleAnimation()
        {
        }
    }
}
