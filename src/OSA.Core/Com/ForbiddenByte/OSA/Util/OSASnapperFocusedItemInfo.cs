// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.OSASnapperFocusedItemInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.Events;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.Util
{
    public class OSASnapperFocusedItemInfo : MonoBehaviour
    {
        [Serializable]
        public class FocusedItemChangedUnityEvent : UnityEvent<AbstractViewsHolder>
        {
            // PORTED_RVA: 0x9027f80
            public FocusedItemChangedUnityEvent()
            {
            }
        }

        [Serializable]
        public class FocusedItemIndexChangedUnityEvent : UnityEvent<int>
        {
            // PORTED_RVA: 0x9027fc8
            public FocusedItemIndexChangedUnityEvent()
            {
            }
        }

        [SerializeField]
        private Snapper8 _Snapper;
        public FocusedItemChangedUnityEvent FocusedItemChanged;
        public FocusedItemIndexChangedUnityEvent FocusedItemIndexChanged;
        private int _FocusedIndex = -1;
        private IOSA _OSA;

        public int FocusedIndex
        {
            // PORTED_RVA: 0x9027be0
            get => _FocusedIndex;
        }

        // PORTED_RVA: 0x9027be8
        private void Start()
        {
            _OSA = GetComponent(typeof(IOSA)) as IOSA;
            _OSA.ItemsRefreshed += OnItemsRefreshed;
        }

        // PORTED_RVA: 0x9027d5c
        private void Update()
        {
            float distance;
            var vh = _Snapper.GetMiddleVH(out distance);
            int index = vh == null ? -1 : vh.ItemIndex;
            if (_FocusedIndex != index)
                ChangeFocusedItem(vh);
        }

        // PORTED_RVA: 0x9027f58
        private void OnItemsRefreshed(int _, int __)
        {
            if (_FocusedIndex != -1)
                ChangeFocusedItem(null);
        }

        // PORTED_RVA: 0x9027eac
        private void ChangeFocusedItem(AbstractViewsHolder vh)
        {
            _FocusedIndex = vh == null ? -1 : vh.ItemIndex;
            if (FocusedItemChanged != null)
                FocusedItemChanged.Invoke(vh);
            if (FocusedItemIndexChanged != null)
                FocusedItemIndexChanged.Invoke(_FocusedIndex);
        }

        // PORTED_RVA: 0x9027f70
        public OSASnapperFocusedItemInfo()
        {
        }
    }
}
