// PORTED_CLASS: Assets.Core.Game.UI.InfinityScrollView.Script.InfinityBaseItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Manager;
using Extensions;
using OneP.InfinityScrollView;
using UnityEngine;

namespace Assets.Core.Game.UI.InfinityScrollView.Script
{
    public abstract class InfinityBaseItem : ControllerBase
    {
        protected GameManager Manager;
        protected IInfinityScrollView InfinityScrollView;
        private GameObject _go;
        private RectTransform _rectTransform;

        // PORTED_RVA: 0x48088d8
        // PORTED_RVA: 0x48088e0
        public int Index { get; private set; } = int.MinValue;

        // PORTED_RVA: 0x48088e8
        public GameObject Go
        {
            get
            {
                if (_go == null)
                {
                    _go = gameObject;
                }

                return _go;
            }
        }

        // PORTED_RVA: 0x4808a80
        public RectTransform RectTransform
        {
            get
            {
                if (_rectTransform == null)
                {
                    _rectTransform = (RectTransform)transform;
                }

                return _rectTransform;
            }
        }

        // PORTED_RVA: 0x4808974
        public void FitWidth()
        {
            RectTransform.SetSize(new Vector2(InfinityScrollView.GetScrollWidth(), RectTransform.rect.height));
        }

        public abstract void Init(IInfinityScrollView infinity, GameManager manager, ICollection collection);

        // PORTED_RVA: 0x4808b50
        public IInfinityScrollView GetInfinityScrollView()
        {
            return InfinityScrollView;
        }

        // PORTED_RVA: 0x4808b58
        public virtual void Reload(int index)
        {
            Index = index;
        }

        // PORTED_RVA: 0x4808b60
        public virtual void SelfReload()
        {
        }

        // PORTED_RVA: 0x4808b64
        public void SetActive(bool value)
        {
            if (Go.activeSelf != value)
            {
                Go.SetActive(value);
            }
        }

        // PORTED_RVA: 0x4808b80
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4808b84
        protected InfinityBaseItem()
        {
        }
    }
}
